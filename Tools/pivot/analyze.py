import os, re, sys
import numpy as np
from PIL import Image

ROOT = r"Assets\Resources\精灵\boss"

def read_meta(path):
    txt = open(path, encoding='utf-8').read()
    m = re.search(r'spritePivot:\s*\{x:\s*([\d.eE+-]+),\s*y:\s*([\d.eE+-]+)\}', txt)
    a = re.search(r'^\s*alignment:\s*(\d+)', txt, re.M)
    return (float(m.group(1)), float(m.group(2))) if m else (0.5, 0.5), int(a.group(1)) if a else 0

def stats(p, piv):
    im = Image.open(p).convert('RGBA')
    a = np.array(im)[:, :, 3]
    h, w = a.shape
    ys, xs = np.nonzero(a > 8)
    if len(xs) == 0:
        return None
    x0, x1, y0, y1 = xs.min(), xs.max(), ys.min(), ys.max()
    # bbox bottom in "from bottom" coordinates
    bbox = (x0, w - 1 - y1, x1, w - 1 - y0)
    # bottom band centroid (lowest 8% of the content, at least 6 px)
    band_h = max(6, int((y1 - y0 + 1) * 0.08))
    band = a[y1 - band_h + 1:y1 + 1, :] > 8
    bys, bxs = np.nonzero(band)
    band_cx = bxs.mean() if len(bxs) else float('nan')
    # centroid of whole content
    cx, cy_img = xs.mean(), ys.mean()
    cy = h - 1 - cy_img
    px, py = piv[0] * w, piv[1] * h
    return dict(w=w, h=h, bbox=bbox, bw=x1 - x0 + 1, bh=y1 - y0 + 1,
                padL=x0, padR=w - 1 - x1, padB=w - 1 - y1, padT=y0,
                cx=cx, cy=cy, band_cx=band_cx, px=px, py=py,
                fill=(x1 - x0 + 1) / w, fillv=(y1 - y0 + 1) / h)

if __name__ == '__main__':
    for rel in sys.argv[1:]:
        base = os.path.join(ROOT, rel)
        print('=' * 100)
        print(rel)
        for dirpath, dirnames, filenames in os.walk(base):
            pngs = sorted([f for f in filenames if f.lower().endswith('.png')])
            if not pngs:
                continue
            print('-' * 100)
            print(os.path.relpath(dirpath, base), len(pngs))
            print(f'{"file":10s} {"size":10s} {"padL":5s}{"padR":5s}{"padB":5s}{"padT":5s} '
                  f'{"pivotpx":16s} {"bboxBL":16s} {"piv-bboxBL":14s} {"bandcx":7s}')
            for f in pngs[:4]:
                p = os.path.join(dirpath, f)
                piv, al = read_meta(p + '.meta')
                s = stats(p, piv)
                if not s:
                    print(f, 'EMPTY'); continue
                bx, by, bx1, by1 = s['bbox']
                print(f'{f:10s} {s["w"]:4d}x{s["h"]:<4d} {s["padL"]:<5d}{s["padR"]:<5d}{s["padB"]:<5d}{s["padT"]:<5d} '
                      f'({s["px"]:6.1f},{s["py"]:6.1f})   ({bx:4d},{by:4d})      '
                      f'({s["px"]-bx:6.1f},{s["py"]-by:6.1f})  {s["band_cx"]:7.1f}  align={al}')

import os, re, sys
import numpy as np
from PIL import Image

ROOT = r"Assets\Resources\精灵\boss"

def read_meta(path):
    txt = open(path, encoding='utf-8').read()
    m = re.search(r'spritePivot:\s*\{x:\s*([\d.eE+-]+),\s*y:\s*([\d.eE+-]+)\}', txt)
    a = re.search(r'^\s*alignment:\s*(\d+)', txt, re.M)
    return ((float(m.group(1)), float(m.group(2))) if m else (0.5, 0.5)), (int(a.group(1)) if a else 0)

def solid_bbox(mask):
    ys, xs = np.nonzero(mask)
    if len(xs) == 0:
        return None
    return xs.min(), xs.max(), ys.min(), ys.max()

def frame_feet(p, thresh=200):
    im = Image.open(p).convert('RGBA')
    a = np.array(im)[:, :, 3]
    h, w = a.shape
    m = a > thresh
    bb = solid_bbox(m)
    if bb is None:
        return None
    x0, x1, y0, y1 = bb
    # bottom 10 px band of solid pixels
    band = m[max(0, y1 - 9):y1 + 1, :]
    bs, bxs = np.nonzero(band)
    if len(bxs) == 0:
        return None
    feet_x = float(bxs.mean())
    bottom_from_bottom = h - 1 - y1
    return dict(w=w, h=h, feet_x=feet_x, bottom=bottom_from_bottom,
                solid_x0=int(x0), solid_x1=int(x1), solid_w=int(x1 - x0 + 1),
                solid_h=int(y1 - y0 + 1))

def clip_stats(folder, thresh=200):
    pngs = sorted([f for f in os.listdir(folder) if f.lower().endswith('.png')],
                  key=lambda s: int(re.sub(r'\D', '', s) or 0))
    rows = []
    for f in pngs:
        p = os.path.join(folder, f)
        r = frame_feet(p, thresh)
        if r:
            r['file'] = f
            rows.append(r)
    return rows

if __name__ == '__main__':
    for rel in sys.argv[1:]:
        base = os.path.join(ROOT, rel)
        for dirpath, dirnames, filenames in os.walk(base):
            pngs = [f for f in filenames if f.lower().endswith('.png')]
            if not pngs:
                continue
            if not any(f.lower().endswith('.png.meta') for f in filenames):
                continue
            rows = clip_stats(dirpath)
            if not rows:
                continue
            piv, al = read_meta(os.path.join(dirpath, rows[0]['file'] + '.meta'))
            w, h = rows[0]['w'], rows[0]['h']
            px, py = piv[0] * w, piv[1] * h
            bottoms = np.array([r['bottom'] for r in rows])
            fxs = np.array([r['feet_x'] for r in rows])
            print('-' * 100)
            print(f'{os.path.relpath(dirpath, ROOT)}  ({len(rows)} frames)  {w}x{h}  align={al}')
            print(f'   current pivot px = ({px:7.2f},{py:7.2f})   norm=({piv[0]:.6f},{piv[1]:.6f})')
            print(f'   feet bottom (px above image bottom): min={bottoms.min()} med={np.median(bottoms):.1f} max={bottoms.max()}')
            print(f'   feet x: min={fxs.min():.1f} med={np.median(fxs):.1f} max={fxs.max():.1f}')
            print(f'   delta pivot - med(feet) = ({px - np.median(fxs):7.2f},{py - np.median(bottoms):7.2f})')

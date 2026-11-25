import os, re, sys
import numpy as np
from PIL import Image, ImageDraw

ROOT = r"Assets\Resources\精灵\boss"

def read_meta(path):
    txt = open(path, encoding='utf-8').read()
    m = re.search(r'spritePivot:\s*\{x:\s*([\d.eE+-]+),\s*y:\s*([\d.eE+-]+)\}', txt)
    a = re.search(r'^\s*alignment:\s*(\d+)', txt, re.M)
    return (float(m.group(1)), float(m.group(2))) if m else (0.5, 0.5), int(a.group(1)) if a else 0

def load(p, piv):
    im = Image.open(p).convert('RGBA')
    a = np.array(im)[:, :, 3]
    h, w = a.shape
    ys, xs = np.nonzero(a > 8)
    px, py = piv[0] * w, piv[1] * h
    if len(xs) == 0:
        return dict(w=w, h=h, empty=True, px=px, py=py)
    x0, x1, y0, y1 = xs.min(), xs.max(), ys.min(), ys.max()
    return dict(w=w, h=h, empty=False, px=px, py=py,
                bx0=int(x0), bx1=int(x1), by0=int(y0), by1=int(y1),
                bb_bottom=h - 1 - y1, bb_top=h - 1 - y0,
                bb_left=int(x0), bb_right=int(x1),
                bottom_gap=h - 1 - y1,
                piv_from_bottom=py - (h - 1 - y1),
                piv_from_left=px - x0)

if __name__ == '__main__':
    for rel in sys.argv[1:]:
        base = os.path.join(ROOT, rel)
        print('=' * 110)
        print(rel)
        for dirpath, dirnames, filenames in os.walk(base):
            pngs = sorted([f for f in filenames if f.lower().endswith('.png')])
            if not pngs:
                continue
            print('-' * 110)
            print(f'>> {os.path.relpath(dirpath, base)}  ({len(pngs)} frames)')
            print(f'{"file":10s} {"size":10s} {"bbox(x0,y_bot)":18s} {"pivot":16s} {"piv-bboxBL":14s} '
                  f'{"gapBelow":9s} {"pivAboveBBoxBot":15s}')
            for f in pngs[:3]:
                p = os.path.join(dirpath, f)
                piv, al = read_meta(p + '.meta')
                s = load(p, piv)
                if s['empty']:
                    print(f, 'EMPTY'); continue
                print(f'{f:10s} {s["w"]:4d}x{s["h"]:<5d} '
                      f'({s["bb_left"]:4d},{s["bb_bottom"]:4d})      '
                      f'({s["px"]:7.1f},{s["py"]:7.1f})  '
                      f'({s["px"]-s["bb_left"]:7.1f},{s["py"]-s["bb_bottom"]:7.1f})  '
                      f'{s["bottom_gap"]:<9d} {s["piv_from_bottom"]:7.1f}   align={al}')

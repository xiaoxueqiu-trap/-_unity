import os, re, sys
import numpy as np
from PIL import Image, ImageDraw

ROOT = r"Assets\Resources\精灵\boss"

def read_meta(path):
    txt = open(path, encoding='utf-8').read()
    m = re.search(r'spritePivot:\s*\{x:\s*([\d.eE+-]+),\s*y:\s*([\d.eE+-]+)\}', txt)
    return (float(m.group(1)), float(m.group(2))) if m else (0.5, 0.5)

def show(p, scale=2, grid=20):
    piv = read_meta(p + '.meta')
    im = Image.open(p).convert('RGBA')
    w, h = im.size
    W, H = w * scale, h * scale
    c = Image.new('RGBA', (W, H), (30, 30, 34, 255))
    c.alpha_composite(im.resize((W, H), Image.NEAREST))
    d = ImageDraw.Draw(c)
    # grid in image pixel coords
    for gx in range(0, W, grid * scale):
        d.line([(gx, 0), (gx, H)], fill=(60, 60, 70, 90))
    for gy in range(0, H, grid * scale):
        d.line([(0, gy), (W, gy)], fill=(60, 60, 70, 90))
    px, py = piv[0] * w, piv[1] * h
    cx = px * scale
    cy = (h - py) * scale
    d.line([(0, cy), (W, cy)], fill=(0, 255, 120, 140), width=1)
    d.line([(cx, 0), (cx, H)], fill=(0, 255, 120, 140), width=1)
    d.ellipse([cx - 5, cy - 5, cx + 5, cy + 5], outline=(255, 0, 0, 255), width=2)
    out = 'Tools/pivot/out/view_' + re.sub(r'[^0-9A-Za-z]+', '_', p.replace('\\', '/').split('boss/')[-1]) + '.png'
    c.convert('RGB').save(out)
    print(out, im.size, 'pivot px', round(px, 1), round(py, 1))

if __name__ == '__main__':
    for p in sys.argv[1:]:
        show(p)

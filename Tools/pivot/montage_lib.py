import os, re, sys
import numpy as np
from PIL import Image, ImageDraw

ROOT = r"Assets\Resources\精灵\boss"
FONT = r"C:\Windows\Fonts\msyh.ttc"
from PIL import ImageFont
try:
    font = ImageFont.truetype(FONT, 20)
except Exception:
    font = ImageFont.load_default()

def read_meta(path):
    txt = open(path, encoding='utf-8').read()
    m = re.search(r'spritePivot:\s*\{x:\s*([\d.eE+-]+),\s*y:\s*([\d.eE+-]+)\}', txt)
    return (float(m.group(1)), float(m.group(2))) if m else (0.5, 0.5), 0

def load_rgba(p):
    return Image.open(p).convert('RGBA')

def cell(img, piv, ghost=None, gpx=None, size=(760, 720), anchor=(380, 600), label=''):
    W, H = size
    c = Image.new('RGBA', size, (26, 26, 30, 255))
    d = ImageDraw.Draw(c)
    ax, ay = anchor
    # baseline grid
    for gx in range(0, W, 50):
        d.line([(gx, 0), (gx, H)], fill=(44, 44, 50, 255))
    for gy in range(0, H, 50):
        d.line([(0, gy), (W, gy)], fill=(44, 44, 50, 255))
    d.line([(0, ay), (W, ay)], fill=(90, 90, 110, 255))
    d.line([(ax, 0), (ax, H)], fill=(90, 90, 110, 255))
    if ghost is not None:
        gw, gh = ghost.size
        gx = int(round(ax - gpx[0]))
        gy = int(round(ay - (gh - gpx[1])))
        red = Image.new('RGBA', ghost.size, (255, 60, 60, 0))
        red.putalpha(ghost.split()[3].point(lambda v: int(v * 0.55)))
        c.alpha_composite(red, (gx, gy))
    w, h = img.size
    x = int(round(ax - piv[0]))
    y = int(round(ay - (h - piv[1])))
    c.alpha_composite(img, (x, y))
    # pivot cross
    r = 12
    d.line([(ax - r, ay), (ax + r, ay)], fill=(0, 255, 120, 255), width=2)
    d.line([(ax, ay - r), (ax, ay + r)], fill=(0, 255, 120, 255), width=2)
    d.ellipse([ax - 3, ay - 3, ax + 3, ay + 3], fill=(0, 255, 120, 255))
    d.text((8, 8), label, font=font, fill=(255, 255, 255, 255))
    return c

def main(char, idle_folder, clipdirs, frames=None, out='montage.png'):
    base = os.path.join(ROOT, char)
    idle_dir = os.path.join(base, idle_folder)
    idle0 = os.path.join(idle_dir, '0.png')
    ip, _ = read_meta(idle0 + '.meta')
    gi = load_rgba(idle0)
    labels = [('idle', idle0, ip)]
    for cd, fname in clipdirs:
        p = os.path.join(base, cd, fname)
        if not os.path.exists(p):
            print('missing', p); continue
        piv, _ = read_meta(p + '.meta')
        labels.append((f'{cd}/{fname}', p, piv))
    cols = 3
    rows = (len(labels) + cols - 1) // cols
    W, H = 760, 720
    outimg = Image.new('RGBA', (W * cols, H * rows), (26, 26, 30, 255))
    for i, (name, p, piv) in enumerate(labels):
        im = load_rgba(p)
        cc = cell(im, piv, gi, ip, label=name)
        outimg.alpha_composite(cc, ((i % cols) * W, (i // cols) * H))
    outimg.convert('RGB').save(out)

if __name__ == '__main__':
    pass

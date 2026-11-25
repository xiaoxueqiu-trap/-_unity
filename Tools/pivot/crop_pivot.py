import sys, re
import numpy as np
from PIL import Image, ImageDraw

p = sys.argv[1]
cx = float(sys.argv[2]); cy = float(sys.argv[3])
half = int(sys.argv[4]) if len(sys.argv) > 4 else 70
scale = int(sys.argv[5]) if len(sys.argv) > 5 else 4
im = Image.open(p).convert('RGBA')
w, h = im.size
# region in image coords
x0 = int(cx) - half; x1 = int(cx) + half
y0 = int(cy) - half; y1 = int(cy) + half
crop = im.crop((max(0, x0), max(0, y0), min(w, x1), min(h, y1)))
W, H = crop.size
big = Image.new('RGBA', (W * scale, H * scale), (255, 0, 255, 255))
big.alpha_composite(crop.resize((W * scale, H * scale), Image.NEAREST))
d = ImageDraw.Draw(big)
px = (cx - x0) * scale
py = (y1 - cy) * scale
d.line([(0, py), (W * scale, py)], fill=(0, 255, 120, 255))
d.line([(px, 0), (px, H * scale)], fill=(0, 255, 120, 255))
d.text((4, 4), f'pivot=({cx:.1f},{cy:.1f}) img={w}x{h} crop=({max(0,x0)},{max(0,y0)})', fill=(255, 255, 255, 255))
out = 'Tools/pivot/out/crop.png'
big.convert('RGB').save(out)
print(out)

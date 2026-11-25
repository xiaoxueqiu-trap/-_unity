import numpy as np, sys
from PIL import Image

p = sys.argv[1]
im = Image.open(p).convert('RGBA')
a = np.array(im)[:, :, 3]
h, w = a.shape
print(p, w, h)
for y in range(h - 1, h - 90, -1):
    row = a[y]
    n8 = int((row > 8).sum())
    n128 = int((row > 128).sum())
    n200 = int((row > 200).sum())
    n250 = int((row > 250).sum())
    if n8 == 0 and n128 == 0:
        continue
    xs = np.nonzero(row > 8)[0]
    xsr = np.nonzero(row > 200)[0]
    print(f'row y={y:3d} (from bottom {h-1-y:3d})  >8:{n8:4d} >128:{n128:4d} >200:{n200:4d} >250:{n250:4d}'
          f'  x_range>{200}: {(xsr.min(), xsr.max()) if len(xsr) else None}')

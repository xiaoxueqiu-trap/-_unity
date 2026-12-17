import os
import numpy as np
from PIL import Image

BASE = r'Assets\Resources\精灵\boss\咲夜'

def load(p):
    return Image.open(p).convert('RGBA')

def stats(im):
    a = np.array(im.getchannel('A'))
    m = a > 128
    ys, xs = np.where(m)
    ybot = int(ys.max())
    top = int(ys.min())
    band = m[max(0, ybot - 20):ybot + 1, :]
    yy, xx = np.where(band)
    feet_x = float(xx.mean())
    return im.size[0], im.size[1], top, ybot, feet_x

idle = os.path.join(BASE, 'idle', '0.png')
iw, ih, itop, ibot, ifeet = stats(load(idle))
# 现有 idle 轴心（像素，从左下角起）
pivot_x = 0.5450135 * iw
pivot_y = 0.2971907 * ih

print('idle %dx%d feet_x=%.2f bottom=%d pivot_px=(%.2f, %.2f)' % (iw, ih, ifeet, ibot, pivot_x, pivot_y))

anims = [('idle', ['0.png', '1.png', '2.png']),
         ('响指', ['0.png', '1.png', '2.png', '3.png', '4.png']),
         ('扔刀', ['%d.png' % i for i in range(8)]),
         ('时停', ['%d.png' % i for i in range(10)])]

results = {}
for name, frames in anims:
    f0 = os.path.join(BASE, name, frames[0])
    im = load(f0)
    w, h, top, bot, feet = stats(im)
    dx = feet - ifeet
    dy_top = bot - ibot           # 图像坐标（向下为正）
    px = pivot_x + dx
    py = pivot_y - dy_top         # Unity 从左下角向上
    results[name] = (w, h, px, py, dx, dy_top, feet, bot)
    print('%-4s %dx%d feet=%.2f bot=%d  dx=%+.2f dy_top=%+d  pivot_px=(%.2f,%.2f) frac=(%.6f,%.6f)'
          % (name, w, h, feet, bot, dx, dy_top, px, py, px / w, py / h))

# 叠加图：把各动画首帧按算出的轴心对到同一锚点，检查是否重合
ANCHOR = (300, 380)
canvas = Image.new('RGBA', (620, 520), (255, 255, 255, 255))
tints = [(255, 0, 0), (0, 160, 0), (0, 0, 255), (200, 0, 200)]
for i, (name, frames) in enumerate(anims):
    w, h, px, py, *_ = results[name]
    im = load(os.path.join(BASE, name, frames[0]))
    alpha = np.array(im.getchannel('A')).astype(np.float32) / 255.0
    rgb = np.array(im.convert('RGB')).astype(np.float32)
    t = np.array(tints[i], dtype=np.float32)
    mix = (rgb * 0.25 + t * 0.75).astype(np.uint8)
    layer = Image.fromarray(np.dstack([mix, (alpha * 140).astype(np.uint8)]), 'RGBA')
    # 精灵左下角 = 锚点 - 轴心
    left = int(round(ANCHOR[0] - px))
    top_y = int(round(ANCHOR[1] - (h - py)))
    canvas.alpha_composite(layer, (left, top_y))

canvas.convert('RGB').save(r'Tools\sakuya_pivot_check.png')
print('overlay saved -> Tools/sakuya_pivot_check.png')

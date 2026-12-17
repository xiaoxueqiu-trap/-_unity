import os, re
import numpy as np
from PIL import Image

BASE = r'Assets\Resources\精灵\boss\芙兰\贤者之石'
ELEMENTS = ['金', '木', '水', '火', '土']


def load_alpha(p):
    return np.array(Image.open(p).convert('RGBA').getchannel('A'), dtype=np.float32) / 255.0


def frames(folder):
    d = os.path.join(BASE, folder)
    fs = sorted([f for f in os.listdir(d) if f.endswith('.png')], key=lambda x: int(x[:-4]))
    return [os.path.join(d, f) for f in fs]


def stone_topleft(tpl, tgt):
    h1, w1 = tpl.shape
    h2, w2 = tgt.shape
    H, W = h1 + h2, w1 + w2
    A = np.zeros((H, W), np.float32); A[:h1, :w1] = tpl
    B = np.zeros((H, W), np.float32); B[:h2, :w2] = tgt
    corr = np.fft.irfft2(np.fft.rfft2(A) * np.conj(np.fft.rfft2(B)), s=(H, W))
    peak = np.unravel_index(np.argmax(corr), corr.shape)
    dy, dx = peak
    if dy > H // 2: dy -= H
    if dx > W // 2: dx -= W
    # peak k = -S  →  S = (-k)
    return -dx, -dy


def pivot_px(p):
    m = open(p + '.meta', encoding='utf-8', errors='replace').read()
    pv = re.search(r'spritePivot:\s*\{x:\s*([-\d.eE]+),\s*y:\s*([-\d.eE]+)\}', m)
    w, h = Image.open(p).size
    return float(pv.group(1)) * w, float(pv.group(2)) * h


for el in ELEMENTS:
    idle0 = os.path.join(BASE, el + 'idle', '0.png')
    a0 = load_alpha(idle0)
    hi, wi = a0.shape
    ys, xs = np.where(a0 > 0.78)
    x0, y0 = int(xs.min()), int(ys.min())
    tpl = a0[y0:ys.max() + 1, x0:xs.max() + 1]
    px1, py1 = pivot_px(idle0)
    print('%s idle %dx%d pivot=(%.2f,%.2f) stone_topleft=(%d,%d) tpl=%dx%d'
          % (el, wi, hi, px1, py1, x0, y0, tpl.shape[1], tpl.shape[0]))

    for kind in ['出现', '消失']:
        fs = frames(el + kind)
        fp = fs[-1] if kind == '出现' else fs[0]
        a = load_alpha(fp)
        ht, wt = a.shape
        sx, sy = stone_topleft(tpl, a)
        px = sx + (px1 - x0)
        py = (ht - sy) + (py1 - (hi - y0))
        print('   %-4s ref=%-8s %dx%d stone_topleft=(%d,%d) pivot_px=(%.2f,%.2f) frac=(%.6f, %.6f)'
              % (kind, os.path.basename(fp), wt, ht, sx, sy, px, py, px / wt, py / ht))

# 验证叠加
CW, CH = 560, 440
out = Image.new('RGB', (CW * len(ELEMENTS), CH), (255, 255, 255))
tints = [(220, 40, 40), (30, 170, 60), (40, 80, 220)]
for i, el in enumerate(ELEMENTS):
    idle0 = os.path.join(BASE, el + 'idle', '0.png')
    a0 = load_alpha(idle0)
    hi, wi = a0.shape
    ys, xs = np.where(a0 > 0.78)
    x0, y0 = int(xs.min()), int(ys.min())
    tpl = a0[y0:ys.max() + 1, x0:xs.max() + 1]
    px1, py1 = pivot_px(idle0)
    items = [(idle0, px1, py1)]
    for kind in ['出现', '消失']:
        fs = frames(el + kind)
        fp = fs[-1] if kind == '出现' else fs[0]
        a = load_alpha(fp)
        ht, wt = a.shape
        sx, sy = stone_topleft(tpl, a)
        items.append((fp, sx + (px1 - x0), (ht - sy) + (py1 - (hi - y0))))
    for k, (p, px, py) in enumerate(items):
        im = Image.open(p).convert('RGBA')
        w, h = im.size
        arr = np.array(im)
        alpha = arr[:, :, 3].astype(np.float32) / 255.0 * (0.5 if k else 0.9)
        rgb = np.zeros((h, w, 3), np.float32)
        rgb[:, :] = tints[k]
        layer = np.dstack([rgb, (alpha * 255).astype(np.uint8)]).astype(np.uint8)
        li = Image.fromarray(layer, 'RGBA')
        left = int(round(300 - px))
        top = int(round(330 - (h - py)))
        out.paste(li, (left + i * CW, top), li)
    for y in range(CH):
        out.putpixel((i * CW + 300, y), (0, 0, 0))

out.save(r'Tools\xianzhezhishi_pivot_check2.png')
print('saved Tools/xianzhezhishi_pivot_check2.png')

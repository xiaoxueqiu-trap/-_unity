import os
import numpy as np
from PIL import Image

BASE = r'Assets\Resources\精灵\boss\芙兰\贤者之石'
ELEMENTS = ['金', '木', '水', '火', '土']


def frames(folder):
    d = os.path.join(BASE, folder)
    fs = sorted([f for f in os.listdir(d) if f.endswith('.png')], key=lambda x: int(x[:-4]))
    return [os.path.join(d, f) for f in fs]


def load(p):
    return Image.open(p).convert('RGBA')


def mask(p, th=64):
    a = np.array(load(p).getchannel('A'), dtype=np.float32)
    return (a > th).astype(np.float32)


def best_shift(ref, target):
    """找把 target 内容对齐到 ref 的平移 (dx, dy)：target 内容 + (dx,dy) ≈ ref 内容（图像坐标，y 向下）"""
    h1, w1 = ref.shape
    h2, w2 = target.shape
    H, W = h1 + h2, w1 + w2
    A = np.zeros((H, W), np.float32); A[:h1, :w1] = ref
    B = np.zeros((H, W), np.float32); B[:h2, :w2] = target
    FA = np.fft.rfft2(A)
    FB = np.fft.rfft2(B)
    corr = np.fft.irfft2(FA * np.conj(FB), s=(H, W))
    peak = np.unravel_index(np.argmax(corr), corr.shape)
    dy, dx = peak
    if dy > H // 2: dy -= H
    if dx > W // 2: dx -= W
    return dx, dy


def pivot_px(p):
    import re
    m = open(p + '.meta', encoding='utf-8', errors='replace').read()
    pv = re.search(r'spritePivot:\s*\{x:\s*([-\d.eE]+),\s*y:\s*([-\d.eE]+)\}', m)
    w, h = load(p).size
    return float(pv.group(1)) * w, float(pv.group(2)) * h


results = {}
for el in ELEMENTS:
    idle0 = os.path.join(BASE, el + 'idle', '0.png')
    ref = mask(idle0)
    px_i, py_i = pivot_px(idle0)
    iw, ih = load(idle0).size
    print('%s idle0 %dx%d pivot=(%.2f, %.2f)' % (el, iw, ih, px_i, py_i))

    for kind, pick in [('出现', 'last'), ('消失', 'first')]:
        fs = frames(el + kind)
        fp = fs[-1] if pick == 'last' else fs[0]
        dx, dy = best_shift(ref, mask(fp))
        w, h = load(fp).size
        # 目标 pivot（图像坐标，y 向上）：与 idle 的 pivot 相差同一平移
        px = px_i + dx
        py = py_i - dy
        results[(el, kind)] = (w, h, px / w, py / h, dx, dy, len(fs))
        print('   %-4s ref=%-14s %dx%d shift=(%d,%d) pivot=(%.6f, %.6f) frames=%d'
              % (kind, os.path.basename(fp), w, h, dx, dy, px / w, py / h, len(fs)))

# 叠加验证图：每个元素一组（idle 红 / 出现 绿 / 消失 蓝），都按新 pivot 放到同一锚点
CW, CH = 520, 420
out = Image.new('RGB', (CW * len(ELEMENTS), CH), (255, 255, 255))
tints = [(230, 40, 40), (40, 180, 60), (40, 80, 220)]
for i, el in enumerate(ELEMENTS):
    idle0 = os.path.join(BASE, el + 'idle', '0.png')
    items = [(idle0, pivot_px(idle0))]
    for kind in ['出现', '消失']:
        fs = frames(el + kind)
        fp = fs[-1] if kind == '出现' else fs[0]
        w, h, fx, fy, dx, dy, n = results[(el, kind)]
        items.append((fp, (fx * w, fy * h)))
    for k, (p, (px, py)) in enumerate(items):
        im = load(p)
        w, h = im.size
        arr = np.array(im)
        alpha = arr[:, :, 3].astype(np.float32) / 255.0 * (0.55 if k else 1.0)
        rgb = np.zeros_like(arr[:, :, :3], dtype=np.float32)
        rgb[:, :] = tints[k]
        layer = np.dstack([rgb, (alpha * (150 if k else 230)).astype(np.uint8)]).astype(np.uint8)
        li = Image.fromarray(layer, 'RGBA')
        left = int(round(140 - px))
        top = int(round(360 - (h - py)))
        out.paste(li, (left + i * CW, top), li)
    for y in range(CH):
        out.putpixel((i * CW + 140, y), (0, 0, 0))

out.save(r'Tools\xianzhezhishi_pivot_check.png')
print('overlay saved')

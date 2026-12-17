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


def corr_shift(tpl, tgt):
    h1, w1 = tpl.shape
    h2, w2 = tgt.shape
    H, W = h1 + h2, w1 + w2
    A = np.zeros((H, W), np.float32); A[:h1, :w1] = tpl
    B = np.zeros((H, W), np.float32); B[:h2, :w2] = tgt
    corr = np.fft.irfft2(np.fft.rfft2(A) * np.conj(np.fft.rfft2(B)), s=(H, W))
    # 归一化：除以 tpl 的能量
    norm = corr / (tpl.sum() + 1e-6)
    peak = np.unravel_index(np.argmax(norm), norm.shape)
    dy, dx = peak
    if dy > H // 2: dy -= H
    if dx > W // 2: dx -= W
    return dx, dy, norm[peak]


def pivot_px(p):
    m = open(p + '.meta', encoding='utf-8', errors='replace').read()
    pv = re.search(r'spritePivot:\s*\{x:\s*([-\d.eE]+),\s*y:\s*([-\d.eE]+)\}', m)
    w, h = Image.open(p).size
    return float(pv.group(1)) * w, float(pv.group(2)) * h


# 用 idle0 的“实心石头”做模板（alpha>200 裁切），在目标帧里找石头
for el in ELEMENTS:
    idle0 = os.path.join(BASE, el + 'idle', '0.png')
    a0 = load_alpha(idle0)
    ys, xs = np.where(a0 > 0.78)
    y0, y1, x0, x1 = ys.min(), ys.max(), xs.min(), xs.max()
    tpl = a0[y0:y1 + 1, x0:x1 + 1]
    print('%s template %dx%d (idle crop x%d..%d y%d..%d) energy=%.1f' % (el, tpl.shape[1], tpl.shape[0], x0, x1, y0, y1, tpl.sum()))

    for kind in ['出现', '消失']:
        fs = frames(el + kind)
        fp = fs[-1] if kind == '出现' else fs[0]
        a = load_alpha(fp)
        dx, dy, score = corr_shift(tpl, a)
        # 模板左上角在目标图中的位置 = (dx, dy)（因为 tpl 放在 A 的 [0:h,0:w]）
        # 即 idle0 中 (x0,y0) 对应目标帧的 (dx, dy)
        px_i, py_i = pivot_px(idle0)
        # idle pivot 相对模板左上角
        relx = px_i - x0
        rely = py_i - y0          # 图像坐标 y 向下；pivot 从底部起
        w, h = Image.open(fp).size
        px = dx + relx
        py = (h - (dy + (a.shape[0] - 0)))  # 占位，稍后用正确公式
        # 正确公式：pivot 的“底部起”y = 图像高 - (模板左上角 y + (idle 高 - py_i))
        py = h - (dy + (a0.shape[0] - py_i))
        print('   %-4s ref=%-8s shift=(%d,%d) score=%.3f  pivot_px=(%.2f, %.2f) frac=(%.6f, %.6f)'
              % (kind, os.path.basename(fp), dx, dy, score, px, py, px / w, py / h))

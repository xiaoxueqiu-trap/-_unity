import os, re, json
import numpy as np
from PIL import Image

ROOT = r'Assets\Resources\精灵\boss\芙兰'

CHARS = {
    '芙兰':   dict(ref=('idle',), clips=[
        'idle','idle2',('不夜城','idle'),('不夜城','start'),'举剑撞','举剑被撞','举剑附魔','亡怒',
        '剑消失','召唤1','召唤2','召唤3','召唤黑洞','开枪','拔剑','持续火','挥刀','掉剑','插剑',
        '枪轨迹','火波浪','火爆炸','砍','蝙蝠群','血条翅膀','裂痕','转阶段','黑洞']),
    '蕾咪':   dict(ref=('idle',), clips=[
        'idle','idle2','召唤蝙蝠','开大','扔枪','撞击','枪','转换2形态']),
    '帕秋莉': dict(ref=('出场',), clips=['出场','召唤贤者石']),
    '红美玲': dict(ref=('普攻',), clips=['普攻','气','气功','踩']),
    '贤者之石': dict(ref=('水',), clips=['水','火']),
}

def read_meta(path):
    s = open(path, encoding='utf-8').read()
    a = re.search(r'^\s*alignment:\s*(\d+)', s, re.M)
    pv = re.search(r'spritePivot:\s*\{x:\s*([\d.eE+-]+),\s*y:\s*([\d.eE+-]+)\}', s)
    return (float(pv.group(1)), float(pv.group(2))) if pv else (0.5, 0.5)

def mask(p, thr=128):
    im = Image.open(p).convert('RGBA')
    a = np.asarray(im.split()[3], dtype=np.uint8)
    return (a > thr).astype(np.float32)[::-1, :], im.size

def best_offset(A, B, max_shift=260):
    H = max(A.shape[0], B.shape[0]) + 2 * max_shift
    W = max(A.shape[1], B.shape[1]) + 2 * max_shift
    PA = np.zeros((H, W), np.float32); PA[:A.shape[0], :A.shape[1]] = A
    PB = np.zeros((H, W), np.float32); PB[:B.shape[0], :B.shape[1]] = B
    FA = np.fft.rfft2(PA); FB = np.fft.rfft2(PB)
    cc = np.fft.irfft2(FA * np.conj(FB), s=(H, W))
    cc = np.fft.fftshift(cc)
    cy, cx = H // 2, W // 2
    win = cc[cy - max_shift:cy + max_shift + 1, cx - max_shift:cx + max_shift + 1]
    iy, ix = np.unravel_index(np.argmax(win), win.shape)
    score = float(win.max())
    dx = -(ix - max_shift); dy = -(iy - max_shift)
    inter = score
    union = A.sum() + B.sum() - inter
    return float(dx), float(dy), (100.0 * inter / union if union > 0 else 0.0)

def frames(folder):
    ps = [f for f in os.listdir(folder) if f.lower().endswith('.png')]
    return sorted(ps, key=lambda s: int(re.sub(r'\D', '', s) or 0))

out = {}
for char, cfg in CHARS.items():
    base = os.path.join(ROOT, char)
    if not os.path.isdir(base):
        print('MISSING char', char); continue
    refdir = os.path.join(base, *cfg['ref'])
    rf = frames(refdir)[0]
    rp = os.path.join(refdir, rf)
    rpiv = read_meta(rp + '.meta')
    A, (rw, rh) = mask(rp)
    rpx = (rpiv[0] * rw, rpiv[1] * rh)
    print('=' * 90)
    print(f'{char}  REF {rf} {rw}x{rh} pivot=({rpiv[0]:.4f},{rpiv[1]:.4f}) px=({rpx[0]:.1f},{rpx[1]:.1f})')
    out[char] = dict(ref=rf, ref_px=rpx, ref_size=(rw, rh), clips={})
    for c in cfg['clips']:
        cdir = os.path.join(base, *c) if isinstance(c, tuple) else os.path.join(base, c)
        if not os.path.isdir(cdir):
            print('  MISSING clip', c); continue
        fr = frames(cdir)
        ios = []
        for f in fr:
            p = os.path.join(cdir, f)
            B, sz = mask(p)
            dx, dy, iou = best_offset(A, B)
            ios.append((iou, dx, dy, sz, f))
        ios.sort(reverse=True)
        top = ios[:max(3, len(ios) // 2)]
        med_dx = float(np.median([t[1] for t in top]))
        med_dy = float(np.median([t[2] for t in top]))
        out[char]['clips'][str(c)] = dict(n=len(fr), med_dx=med_dx, med_dy=med_dy,
                                          iou_best=ios[0][0], iou_med=float(np.median([t[0] for t in ios])))
        print(f'  {str(c):16s} n={len(fr):3d} IoU best={ios[0][0]:5.1f}% med={np.median([t[0] for t in ios]):5.1f}%  med offset=({med_dx:7.1f},{med_dy:7.1f})')

json.dump(out, open(r'Tools\flan_pivot_dryrun.json', 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
print('saved Tools/flan_pivot_dryrun.json')

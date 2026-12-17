import os, re, sys, json, zipfile
import numpy as np
from PIL import Image

ROOT = r'Assets\Resources\精灵\boss\芙兰'

def frames(d):
    ps = [f for f in os.listdir(d) if f.lower().endswith('.png')]
    return sorted(ps, key=lambda s: int(re.sub(r'\D', '', s) or 0))

def read_meta(path):
    s = open(path, encoding='utf-8').read()
    a = re.search(r'^\s*alignment:\s*(\d+)', s, re.M)
    pv = re.search(r'spritePivot:\s*\{x:\s*([\d.eE+-]+),\s*y:\s*([\d.eE+-]+)\}', s)
    return (float(pv.group(1)), float(pv.group(2))) if pv else (0.5, 0.5), (int(a.group(1)) if a else 0)

def bl_mask(p, thr=128):
    im = Image.open(p).convert('RGBA')
    a = np.asarray(im.split()[3], dtype=np.uint8)
    return (a > thr).astype(np.float32)[::-1, :], im.size

def best_offset(A, B, max_shift=300):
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
    dx = -(int(ix) - max_shift); dy = -(int(iy) - max_shift)
    union = A.sum() + B.sum() - score
    iou = 100.0 * score / union if union > 0 else 0.0
    return float(dx), float(dy), float(iou)

GROUPS = [
    dict(name='芙兰', ref=('idle', '0.png'), clips=[
        ('idle',), ('idle2',), ('举剑撞',), ('举剑被撞',), ('举剑附魔',), ('亡怒',),
        ('剑消失',), ('召唤1',), ('召唤2',), ('召唤3',), ('召唤黑洞',),
        ('开枪',), ('拔剑',), ('持续火',), ('挥刀',), ('插剑',), ('砍',), ('转阶段',)]),
    dict(name='蕾咪', ref=('蕾咪', 'idle', '0.png'), clips=[
        ('蕾咪', 'idle'), ('蕾咪', 'idle2'), ('蕾咪', '开大'), ('蕾咪', '扔枪'),
        ('蕾咪', '撞击'), ('蕾咪', '转换2形态'), ('蕾咪', '召唤蝙蝠')]),
    dict(name='帕秋莉', ref=('帕秋莉', '出场', '19.png'), clips=[
        ('帕秋莉', '出场'), ('帕秋莉', '召唤贤者石')]),
    dict(name='不夜城', ref=('不夜城', 'idle', '0.png'), clips=[('不夜城', 'start')]),
]

MIN_IOU = 12.0

def fmt(v):
    s = ('%.7f' % v).rstrip('0').rstrip('.')
    return s

def plan_group(g):
    base = os.path.join(ROOT, *g['ref'][:-1])
    ref_path = os.path.join(base, g['ref'][-1])
    rp, _ = read_meta(ref_path + '.meta')
    A, (rw, rh) = bl_mask(ref_path)
    rpx = (rp[0] * rw, rp[1] * rh)
    out = []
    for clip in g['clips']:
        cdir = os.path.join(ROOT, *clip)
        fr = frames(cdir)
        rows = []
        for f in fr:
            p = os.path.join(cdir, f)
            B, sz = bl_mask(p)
            dx, dy, iou = best_offset(A, B)
            rows.append(dict(file=f, dx=dx, dy=dy, iou=iou, size=list(sz)))
        ious = np.array([r['iou'] for r in rows])
        k = max(2, len(rows) // 4)
        top = np.argsort(-ious)[:k]
        med_dx = float(np.median([rows[i]['dx'] for i in top]))
        med_dy = float(np.median([rows[i]['dy'] for i in top]))
        best = float(ious.max())
        pivot = (rpx[0] + med_dx, rpx[1] + med_dy)
        out.append(dict(clip='/'.join(clip), ref_px=rpx, pivot=pivot, best_iou=best,
                        med_iou=float(np.median(ious)), n=len(fr),
                        sizes=sorted(set(tuple(r['size']) for r in rows)),
                        rows=rows, skip=best < MIN_IOU))
    return out

if __name__ == '__main__':
    apply = '--apply' in sys.argv
    report = {}
    for g in GROUPS:
        base = os.path.join(ROOT, *g['ref'][:-1])
        ref_path = os.path.join(base, g['ref'][-1])
        rp, _ = read_meta(ref_path + '.meta')
        A, (rw, rh) = bl_mask(ref_path)
        rpx = (rp[0] * rw, rp[1] * rh)
        print('=' * 100)
        print(f"{g['name']}  ref={g['ref']} size={rw}x{rh} pivot={rp} px=({rpx[0]:.1f},{rpx[1]:.1f})")
        res = plan_group(g)
        report[g['name']] = res
        for r in res:
            print(f"  {'SKIP ' if r['skip'] else '     '}{r['clip']:22s} n={r['n']:3d} bestIoU={r['best_iou']:5.1f}% "
                  f"medIoU={r['med_iou']:5.1f}%  pivot=({r['pivot'][0]:7.1f},{r['pivot'][1]:7.1f})  sizes={r['sizes'][:3]}")
    json.dump(report, open(r'Tools\flan_pivot_plan.json', 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    print('saved Tools/flan_pivot_plan.json')

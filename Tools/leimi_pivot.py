import os, re, sys, json, zipfile
import numpy as np
from PIL import Image

ROOT = r'Assets\Resources\精灵\boss\芙兰\蕾咪'
REF = ('idle', '0.png')
CLIPS = ['idle', 'idle2', '开大', '扔枪', '撞击', '撞击后', '转换2形态', '召唤蝙蝠']
SKIP = ['枪']
MIN_IOU = 12.0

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

def best_offset(A, B, max_shift=360):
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
    union = A.sum() + B.sum() - score
    return float(-(int(ix) - max_shift)), float(-(int(iy) - max_shift)), (100.0 * score / union if union > 0 else 0.0)

def fmt(v):
    return ('%.7f' % v).rstrip('0').rstrip('.')

apply = '--apply' in sys.argv
ref_path = os.path.join(ROOT, *REF)
rp, _ = read_meta(ref_path + '.meta')
A, (rw, rh) = bl_mask(ref_path)
rpx = (rp[0] * rw, rp[1] * rh)
print('REF %s %dx%d pivot=%s px=(%.1f,%.1f)' % ('/'.join(REF), rw, rh, rp, rpx[0], rpx[1]))

plan = []
for clip in CLIPS:
    cdir = os.path.join(ROOT, clip)
    fr = frames(cdir)
    rows = []
    for f in fr:
        p = os.path.join(cdir, f)
        B, sz = bl_mask(p)
        dx, dy, iou = best_offset(A, B)
        rows.append((dx, dy, iou))
    ious = np.array([r[2] for r in rows])
    k = max(2, len(rows) // 4)
    top = np.argsort(-ious)[:k]
    med_dx = float(np.median([rows[i][0] for i in top]))
    med_dy = float(np.median([rows[i][1] for i in top]))
    pivot = (rpx[0] + med_dx, rpx[1] + med_dy)
    cur, al = read_meta(os.path.join(cdir, fr[0] + '.meta'))
    cw, ch = Image.open(os.path.join(cdir, fr[0])).size
    cur_px = (cur[0] * cw, cur[1] * ch)
    ok = bool(ious.max() >= MIN_IOU)
    plan.append(dict(clip=clip, pivot=pivot, cur_px=cur_px, size=(int(cw), int(ch)), n=len(fr),
                     best=float(ious.max()), med=float(np.median(ious)), ok=ok, align=al))
    print(f"{'OK  ' if ok else 'SKIP'} {clip:8s} n={len(fr):3d} {cw}x{ch:<4d} align={al} bestIoU={ious.max():5.1f}% "
          f"cur=({cur_px[0]:7.1f},{cur_px[1]:7.1f}) new=({pivot[0]:7.1f},{pivot[1]:7.1f}) "
          f"delta=({pivot[0]-cur_px[0]:+6.1f},{pivot[1]-cur_px[1]:+6.1f})")
json.dump(plan, open(r'Tools\leimi_pivot_plan.json', 'w', encoding='utf-8'), ensure_ascii=False, indent=1)

if not apply:
    print('\ndry run; pass --apply')
    sys.exit(0)

os.makedirs(r'Tools\pivot\backup', exist_ok=True)
zpath = r'Tools\pivot\backup\leimi_meta_before.zip'
n = 0
with zipfile.ZipFile(zpath, 'w', zipfile.ZIP_DEFLATED) as z:
    for item in plan:
        if not item['ok']:
            continue
        cdir = os.path.join(ROOT, item['clip'])
        px, py = item['pivot']
        for f in frames(cdir):
            p = os.path.join(cdir, f + '.meta')
            if not os.path.exists(p):
                continue
            w, h = Image.open(os.path.join(cdir, f)).size
            txt = open(p, encoding='utf-8').read()
            orig = txt
            txt = re.sub(r'^(\s*)alignment:\s*\d+\s*$', r'\g<1>alignment: 9', txt, count=1, flags=re.M)
            txt = re.sub(r'(spritePivot:\s*\{x:\s*)[-\d.eE]+(,\s*y:\s*)[-\d.eE]+(\s*\})',
                         lambda m: m.group(1) + fmt(px / w) + m.group(2) + fmt(py / h) + m.group(3), txt, count=1)
            if txt != orig:
                z.writestr(os.path.relpath(p, ROOT), orig.encode('utf-8'))
                open(p, 'wb').write(txt.encode('utf-8'))
                n += 1
print('wrote', n, 'metas; backup at', zpath)

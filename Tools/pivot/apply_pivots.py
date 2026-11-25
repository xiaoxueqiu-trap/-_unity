import os, re, sys, json, zipfile
import numpy as np

sys.path.insert(0, os.path.dirname(__file__))
from register3 import read_meta, bl_mask, best_offset, clip_frames, ROOT

CHARS = {
    'sanae':  ('东风谷早苗', 'idle'),
    'clown':  ('克劳恩皮丝(和取访)', 'idle'),
    'suwako': ('克劳恩皮丝(和取访)', '取访idle'),
    'marisa': ('雾雨魔理沙', '待机'),
}

def ideal_pivot(char, idle_folder, clip, ref_cache):
    """pivot in pixels for a clip, aligned to idle/0"""
    base = os.path.join(ROOT, char)
    idle_dir = os.path.join(base, idle_folder)
    ref = os.path.join(idle_dir, clip_frames(idle_dir)[0])
    ck = (char, idle_folder)
    if ck not in ref_cache:
        pA, _ = read_meta(ref + '.meta')
        A, szA = bl_mask(ref)
        ref_cache[ck] = dict(path=ref, px=(pA[0] * szA[0], pA[1] * szA[1]), A=A, sz=szA)
    R = ref_cache[ck]
    folder = os.path.join(base, clip)
    rows = []
    for f in clip_frames(folder):
        p = os.path.join(folder, f)
        B, sz = bl_mask(p)
        dx, dy, score = best_offset(R['A'], B)
        iou = 100.0 * score / (R['A'].sum() + B.sum() - score)
        rows.append((dx, dy, iou, f))
    ious = np.array([r[2] for r in rows])
    k = max(1, len(rows) // 4)
    top = np.argsort(-ious)[:k]
    dx = float(np.median([rows[i][0] for i in top]))
    dy = float(np.median([rows[i][1] for i in top]))
    size = bl_mask(os.path.join(folder, clip_frames(folder)[0]))[1]
    return (R['px'][0] + dx, R['px'][1] + dy), size, [(r[3], r[0], r[1], r[2]) for r in rows], top

def fmt(v):
    s = f'{v:.7f}'.rstrip('0').rstrip('.')
    return s

def patch_meta(path, pivot_px, size):
    txt = open(path, encoding='utf-8').read()
    orig = txt
    nx = pivot_px[0] / size[0]
    ny = pivot_px[1] / size[1]
    txt = re.sub(r'^(\s*)alignment:\s*\d+\s*$', r'\g<1>alignment: 9', txt, count=1, flags=re.M)
    txt = re.sub(r'(spritePivot:\s*\{x:\s*)[-\d.eE]+(,\s*y:\s*)[-\d.eE]+(\s*\})',
                 lambda m: f'{m.group(1)}{fmt(nx)}{m.group(2)}{fmt(ny)}{m.group(3)}', txt, count=1)
    return txt, orig, (nx, ny)

if __name__ == '__main__':
    apply = '--apply' in sys.argv
    cache = {}
    plan = []
    for key, (char, idle_folder) in CHARS.items():
        base = os.path.join(ROOT, char)
        clips = [c for c in ('十字斩', '发弹幕', '画星星') if key == 'sanae'] or \
                [c for c in ('一直举', '举火把', '击晕', '发射') if key == 'clown'] or \
                [c for c in ('取访攻击', '取访蹲起') if key == 'suwako'] or \
                [c for c in ('冲1', '冲2', '冲3', '发射') if key == 'marisa']
        for clip in clips:
            piv, size, rows, top = ideal_pivot(char, idle_folder, clip, cache)
            plan.append((key, char, clip, piv, size, rows, top))

    print(f'{"clip":28s} {"size":11s} {"old pivot(px)":18s} {"new pivot(px)":18s} delta')
    for key, char, clip, piv, size, rows, top in plan:
        folder = os.path.join(ROOT, char, clip)
        f0 = clip_frames(folder)[0]
        old, al = read_meta(os.path.join(folder, f0 + '.meta'))
        oldpx = (old[0] * size[0], old[1] * size[1])
        print(f'{char}/{clip:16s} {size[0]:4d}x{size[1]:<5d} '
              f'({oldpx[0]:7.1f},{oldpx[1]:7.1f})  ({piv[0]:7.1f},{piv[1]:7.1f})  '
              f'({piv[0]-oldpx[0]:6.1f},{piv[1]-oldpx[1]:6.1f})')

    if not apply:
        print('\n(dry run - pass --apply to write)')
        sys.exit(0)

    os.makedirs('Tools/pivot/backup', exist_ok=True)
    zpath = 'Tools/pivot/backup/original_meta.zip'
    log = []
    with zipfile.ZipFile(zpath, 'w', zipfile.ZIP_DEFLATED) as z:
        for key, char, clip, piv, size, rows, top in plan:
            folder = os.path.join(ROOT, char, clip)
            for f in clip_frames(folder):
                p = os.path.join(folder, f + '.meta')
                txt, orig, nv = patch_meta(p, piv, size)
                arc = os.path.relpath(p, ROOT)
                if orig != txt:
                    z.writestr(arc, orig.encode('utf-8'))
                    with open(p, 'w', encoding='utf-8', newline='\n') as fh:
                        fh.write(txt)
                    log.append(dict(file=arc, old_pivot=nv, new_pivot=nv, size=size,
                                    pivot_px=piv))
    json.dump(log, open('Tools/pivot/out/applied.json', 'w', encoding='utf-8'),
              ensure_ascii=False, indent=1)
    print(f'\nWrote {len(log)} .meta files; originals backed up to {zpath}')

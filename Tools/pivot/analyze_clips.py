import os, re, sys, json
import numpy as np
sys.path.insert(0, os.path.dirname(__file__))
from register3 import read_meta, bl_mask, best_offset, clip_frames, ROOT

# character -> (idle folder, character-clip folders)
CHARS = {
    'sanae': ('东风谷早苗', 'idle', ['十字斩', '发弹幕', '画星星']),
    'clown': ('克劳恩皮丝(和取访)', 'idle', ['一直举', '举火把', '击晕', '发射']),
    'suwako': ('克劳恩皮丝(和取访)', '取访idle', ['取访攻击', '取访蹲起']),
    'marisa': ('雾雨魔理沙', '待机', ['冲1', '冲2', '冲3', '发射']),
}

def analyze(char_key):
    char, idle_folder, folders = CHARS[char_key]
    base = os.path.join(ROOT, char)
    idle_dir = os.path.join(base, idle_folder)
    ref_path = os.path.join(idle_dir, clip_frames(idle_dir)[0])
    pA, _ = read_meta(ref_path + '.meta')
    A, szA = bl_mask(ref_path)
    pA_px = (pA[0] * szA[0], pA[1] * szA[1])
    out = {'char': char, 'idle': idle_folder, 'ref': ref_path,
           'ref_size': szA, 'ref_pivot': pA_px, 'clips': {}}
    for d in folders:
        folder = os.path.join(base, d)
        rows = []
        for f in clip_frames(folder):
            p = os.path.join(folder, f)
            pB, al = read_meta(p + '.meta')
            B, sz = bl_mask(p)
            dx, dy, score = best_offset(A, B)
            iou = 100.0 * score / (A.sum() + B.sum() - score)
            cur = (pB[0] * sz[0], pB[1] * sz[1])
            rows.append(dict(file=f, size=(int(sz[0]), int(sz[1])), dx=float(dx), dy=float(dy),
                             iou=float(iou), align=int(al),
                             cur=(float(cur[0]), float(cur[1])),
                             ideal=(float(pA_px[0] + dx), float(pA_px[1] + dy))))
        dxs = np.array([r['dx'] for r in rows]); dys = np.array([r['dy'] for r in rows])
        ious = np.array([r['iou'] for r in rows])
        k = max(1, len(rows) // 4)
        top = np.argsort(-ious)[:k]
        out['clips'][d] = dict(
            rows=rows, n=len(rows), size=rows[0]['size'],
            dx=float(np.median(dxs)), dy=float(np.median(dys)),
            dx_top=float(np.median(dxs[top])), dy_top=float(np.median(dys[top])),
            dx_min=float(dxs.min()), dx_max=float(dxs.max()),
            dy_min=float(dys.min()), dy_max=float(dys.max()),
            iou_max=float(ious.max()), iou_med=float(np.median(ious)),
            cur=rows[0]['cur'],
            top_files=[rows[i]['file'] for i in top])
    return out

if __name__ == '__main__':
    keys = sys.argv[1:] or list(CHARS)
    data = {}
    for k in keys:
        data[k] = analyze(k)
    os.makedirs('Tools/pivot/out', exist_ok=True)
    json.dump(data, open('Tools/pivot/out/analysis.json', 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    for k, d in data.items():
        print('=' * 100)
        print(k, d['char'], 'idle=', d['idle'], 'ref', d['ref_size'], 'pivot', d['ref_pivot'])
        for name, c in d['clips'].items():
            print(f"  {name:8s} {c['size']}  n={c['n']:2d}  "
                  f"dx med={c['dx']:6.1f} [{c['dx_min']:6.1f},{c['dx_max']:6.1f}]  "
                  f"dy med={c['dy']:6.1f} [{c['dy_min']:6.1f},{c['dy_max']:6.1f}]  "
                  f"top dx={c['dx_top']:6.1f} dy={c['dy_top']:6.1f}  "
                  f"IoU max={c['iou_max']:5.1f}")
            print(f"      cur pivot=({c['cur'][0]:7.1f},{c['cur'][1]:7.1f})  "
                  f"new(top) = ({d['ref_pivot'][0] + c['dx_top']:7.1f},{d['ref_pivot'][1] + c['dy_top']:7.1f})")

import os, re, sys, json, zipfile
import numpy as np
from PIL import Image

ROOT = r'Assets\Resources\精灵\boss\芙兰'
PLAN = json.load(open(r'Tools\flan_pivot_plan.json', encoding='utf-8'))
MIN_IOU = 24.0
AREA_LO, AREA_HI = 0.15, 4.0

def area(p):
    im = Image.open(p).convert('RGBA')
    a = np.asarray(im.split()[3], dtype=np.uint8)
    return int((a > 128).sum())

def read_meta(path):
    s = open(path, encoding='utf-8').read()
    a = re.search(r'^\s*alignment:\s*(\d+)', s, re.M)
    pv = re.search(r'spritePivot:\s*\{x:\s*([\d.eE+-]+),\s*y:\s*([\d.eE+-]+)\}', s)
    return (float(pv.group(1)), float(pv.group(2))) if pv else (0.5, 0.5), (int(a.group(1)) if a else 0)

def fmt(v):
    return ('%.7f' % v).rstrip('0').rstrip('.')

def patch(path, px, py, w, h):
    txt = open(path, encoding='utf-8').read()
    orig = txt
    txt = re.sub(r'^(\s*)alignment:\s*\d+\s*$', r'\g<1>alignment: 9', txt, count=1, flags=re.M)
    txt = re.sub(r'(spritePivot:\s*\{x:\s*)[-\d.eE]+(,\s*y:\s*)[-\d.eE]+(\s*\})',
                 lambda m: m.group(1) + fmt(px / w) + m.group(2) + fmt(py / h) + m.group(3), txt, count=1)
    return txt, orig

def frames(d):
    ps = [f for f in os.listdir(d) if f.lower().endswith('.png')]
    return sorted(ps, key=lambda s: int(re.sub(r'\D', '', s) or 0))

apply = '--apply' in sys.argv
to_write = []
skipped = []
ref_area_cache = {}
for gname, rows in PLAN.items():
    for r in rows:
        cdir = os.path.join(ROOT, *r['clip'].split('/'))
        fr = frames(cdir)
        areas = [area(os.path.join(cdir, f)) for f in fr]
        med_area = float(np.median(areas))
        if gname not in ref_area_cache:
            ref_clip = 'idle' if gname in ('芙兰', '蕾咪') else ('帕秋莉/出场' if gname == '帕秋莉' else '不夜城/idle')
            rf = frames(os.path.join(ROOT, *ref_clip.split('/')))
            rf0 = '19.png' if gname == '帕秋莉' else rf[0]
            ref_area_cache[gname] = area(os.path.join(ROOT, *ref_clip.split('/'), rf0))
        ratio = med_area / ref_area_cache[gname]
        ok = (r['best_iou'] >= MIN_IOU) and (AREA_LO <= ratio <= AREA_HI)
        tag = 'OK  ' if ok else 'SKIP'
        print(f"{tag} {gname:5s} {r['clip']:22s} bestIoU={r['best_iou']:5.1f}% areaRatio={ratio:5.2f} pivot=({r['pivot'][0]:.1f},{r['pivot'][1]:.1f})")
        if ok:
            to_write.append((gname, r))
        else:
            skipped.append((gname, r, r['best_iou'], ratio))

print('\nwill write', sum(len(frames(os.path.join(ROOT, *r['clip'].split('/')))) for _, r in to_write), 'metas;',
      'skip', len(skipped), 'clips')
if not apply:
    print('dry run; pass --apply')
    sys.exit(0)

os.makedirs(r'Tools\pivot\backup', exist_ok=True)
zpath = r'Tools\pivot\backup\flan_meta_before.zip'
n = 0
with zipfile.ZipFile(zpath, 'w', zipfile.ZIP_DEFLATED) as z:
    for gname, r in to_write:
        cdir = os.path.join(ROOT, *r['clip'].split('/'))
        px, py = r['pivot']
        for f in frames(cdir):
            p = os.path.join(cdir, f + '.meta')
            if not os.path.exists(p):
                continue
            im = Image.open(os.path.join(cdir, f))
            w, h = im.size
            txt, orig = patch(p, px, py, w, h)
            if txt != orig:
                z.writestr(os.path.relpath(p, ROOT), orig.encode('utf-8'))
                open(p, 'wb').write(txt.encode('utf-8'))
                n += 1
print('wrote', n, 'metas; backup at', zpath)

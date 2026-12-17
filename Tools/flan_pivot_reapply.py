import os, re, json, zipfile
import numpy as np
from PIL import Image

ROOT = r'Assets\Resources\精灵\boss\芙兰'
PLAN = json.load(open(r'Tools\flan_pivot_plan.json', encoding='utf-8'))
TARGETS = {'芙兰': ['举剑撞', '举剑附魔'], '蕾咪': ['蕾咪/idle2', '蕾咪/召唤蝙蝠']}

def frames(d):
    ps = [f for f in os.listdir(d) if f.lower().endswith('.png')]
    return sorted(ps, key=lambda s: int(re.sub(r'\D', '', s) or 0))

def fmt(v):
    return ('%.7f' % v).rstrip('0').rstrip('.')

n = 0
for gname, clips in TARGETS.items():
    for r in PLAN[gname]:
        if r['clip'] not in clips:
            continue
        cdir = os.path.join(ROOT, *r['clip'].split('/'))
        px, py = r['pivot']
        for f in frames(cdir):
            p = os.path.join(cdir, f + '.meta')
            im = Image.open(os.path.join(cdir, f))
            w, h = im.size
            txt = open(p, encoding='utf-8').read()
            txt = re.sub(r'^(\s*)alignment:\s*\d+\s*$', r'\g<1>alignment: 9', txt, count=1, flags=re.M)
            txt = re.sub(r'(spritePivot:\s*\{x:\s*)[-\d.eE]+(,\s*y:\s*)[-\d.eE]+(\s*\})',
                         lambda m: m.group(1) + fmt(px / w) + m.group(2) + fmt(py / h) + m.group(3), txt, count=1)
            open(p, 'wb').write(txt.encode('utf-8'))
            n += 1
print('re-applied', n, 'metas for', TARGETS)

import os, re, zipfile, json
import numpy as np
from PIL import Image

ROOT = r'Assets\Resources\精灵\boss\芙兰'
BACKUP = r'Tools\pivot\backup\flan_meta_before.zip'
REVERT = ['举剑撞', '举剑附魔', os.path.join('蕾咪', 'idle2'), os.path.join('蕾咪', '召唤蝙蝠')]

def frames(d):
    ps = [f for f in os.listdir(d) if f.lower().endswith('.png')]
    return sorted(ps, key=lambda s: int(re.sub(r'\D', '', s) or 0))

def pivot_of(meta):
    s = open(meta, encoding='utf-8').read()
    m = re.search(r'spritePivot:\s*\{x:\s*([\d.eE+-]+),\s*y:\s*([\d.eE+-]+)\}', s)
    return float(m.group(1)), float(m.group(2))

def bottom_px(png, pivot):
    im = Image.open(png).convert('RGBA')
    a = np.asarray(im.split()[3]) > 128
    h = a.shape[0]
    ys, xs = np.nonzero(a)
    if len(ys) == 0:
        return None
    bottom = h - 1 - int(ys.max())
    return pivot[1] * h - bottom

def revert_clips():
    z = zipfile.ZipFile(BACKUP)
    names = z.namelist()
    n = 0
    for clip in REVERT:
        pre = os.path.normcase(os.path.join('', clip)) 
        for name in names:
            nn = os.path.normcase(name)
            if nn.startswith(os.path.normcase(clip) + os.sep):
                target = os.path.join(ROOT, name)
                open(target, 'wb').write(z.read(name))
                n += 1
    print('reverted', n, 'metas for', REVERT)

def report():
    idle_ref = os.path.join(ROOT, 'idle')
    idle_bottom = np.median([b for f in frames(idle_ref)
                             for b in [bottom_px(os.path.join(idle_ref, f), pivot_of(os.path.join(idle_ref, f + '.meta')))] if b is not None])
    print('idle world_bottom = %.1f px' % idle_bottom)
    print(f'{"clip":26s} {"n":>4s} {"bottom":>8s} {"delta":>7s}')
    rows = []
    for dp, dn, fs in os.walk(ROOT):
        if not any(f.lower().endswith('.png') for f in fs):
            continue
        rel = os.path.relpath(dp, ROOT)
        if rel.split(os.sep)[0] not in ('芙兰', 'idle', 'idle2', '蕾咪', '帕秋莉', '不夜城', '举剑撞', '举剑被撞',
                                        '举剑附魔', '亡怒', '剑消失', '召唤1', '召唤2', '召唤3', '召唤黑洞',
                                        '开枪', '拔剑', '持续火', '挥刀', '插剑', '砍', '转阶段'):
            continue
        vals = []
        for f in frames(dp):
            p = os.path.join(dp, f)
            b = bottom_px(p, pivot_of(p + '.meta'))
            if b is not None:
                vals.append(b)
        if not vals:
            continue
        med = float(np.median(vals))
        rows.append((rel, len(vals), med, med - idle_bottom))
    rows.sort(key=lambda r: -abs(r[3]))
    for rel, n, med, d in rows:
        flag = '  <== ' if abs(d) > 60 else ''
        print(f'{rel:26s} {n:4d} {med:8.1f} {d:+7.1f}{flag}')

if __name__ == '__main__':
    revert_clips()
    report()

import os, re

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass
    return None

# 类 -> guid
meta = {}
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if f.endswith('.cs.meta'):
            q = os.path.join(dp, f)
            m = re.search(r'guid: (\w+)', read(q) or '')
            if m:
                meta[m.group(1)] = q[:-5]

classes = {}
for g, p in meta.items():
    s = read(p) or ''
    m = re.search(r'\bclass\s+(\w+)\s*:\s*([\w\.]+)', s)
    if m:
        classes[m.group(1)] = (m.group(2), g, p)

bases = ['gongyuan_parent', 'obstancleparent', 'cardfightparent', 'zombie_normal', 'bossparent', 'plantparent']
desc = set(bases)
ch = True
while ch:
    ch = False
    for c, (b, g, p) in classes.items():
        if c not in desc and b in desc:
            desc.add(c); ch = True

guid2cls = {classes[c][1]: c for c in desc if c in classes}

FIELDS = ['this_collider', 'boxcollider', 'sorting_group', 'main', 'card_image',
          'shadow', 'shadow_sprrenderer', 'animator', 'spriteRenderer',
          'skeletonRenderTexture', 'partRenderTextures',
          'butter_hat', 'ice_shadow', 'ladder', 'sleeping']

empty = []
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.prefab'):
            continue
        p = os.path.join(dp, f)
        t = read(p) or ''
        for m in re.finditer(r'--- !u!114 &(-?\d+)\nMonoBehaviour:\n(.*?)(?=\n--- |\Z)', t, re.S):
            body = m.group(2)
            sg = re.search(r'm_Script: \{fileID: -?\d+, guid: (\w+)', body)
            if not sg or sg.group(1) not in guid2cls:
                continue
            cls = guid2cls[sg.group(1)]
            for fld in FIELDS:
                for mm in re.finditer(r'^  ' + fld + r': (.*)$', body, re.M):
                    val = mm.group(1).strip()
                    if val == '{fileID: 0}' or val == '[]' or val == '':
                        empty.append((p, cls, fld, val))

from collections import Counter
print('空引用数量:', len(empty))
c = Counter((cls, fld) for _, cls, fld, _ in empty)
for (cls, fld), n in c.most_common(30):
    print('   %-26s %-24s %d' % (cls, fld, n))
print()
print('涉及 prefab:', len({p for p, _, _, _ in empty}))
for p in sorted({p for p, _, _, _ in empty})[:20]:
    print('   ', p.replace('Assets\\Resources\\', ''))

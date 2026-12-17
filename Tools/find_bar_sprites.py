import glob, re, os

targets = ['b6e5d4d52884e644bb4ad4cdde9714fa', '49b8fec64183cc149aa3d64b3609a691',
           '4197fdc35d779e042b9f80dbc0516c25', '307b928342d10ec47818b8239d67c492']
found = {}
for p in glob.glob('Assets/**/*.meta', recursive=True):
    try:
        s = open(p, encoding='utf-8', errors='replace').read(400)
    except Exception:
        continue
    m = re.search(r'guid:\s*(\w+)', s)
    if m and m.group(1) in targets and m.group(1) not in found:
        found[m.group(1)] = p[:-5]
for t in targets:
    print(t, '->', found.get(t))

# boss7 的 条 / 槽 的 SpriteRenderer sprite
import re as _re
t = open(r'Assets\Resources\物体\boss\第4期\骚灵三姐妹\obj_boss7blood.prefab', encoding='utf-8', errors='ignore').read()
for name in ['\\u6761', '\\u69FD']:
    i = t.find('m_Name: "%s"' % name)
    if i < 0:
        continue
    chunk = t[i:i + 4000]
    m = _re.search(r'm_SortingOrder: (-?\d+)', chunk)
    sp = _re.search(r'm_Sprite: \{fileID: \d+, guid: (\w+)', chunk)
    col = _re.search(r'm_Color: \{[^}]*\}', chunk)
    mi = _re.search(r'm_MaskInteraction: (-?\d+)', chunk)
    print(name, 'sprite', sp.group(1) if sp else '?', 'color', col.group(0) if col else '?', 'order', m.group(1) if m else '?', 'maskInteraction', mi.group(1) if mi else '?')

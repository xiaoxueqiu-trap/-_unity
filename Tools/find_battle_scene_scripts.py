import os, re, glob

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass
    return None

# guid 映射
meta = {}
prefab_meta = {}
for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if f.endswith('.cs.meta'):
            q = os.path.join(dp, f)
            m = re.search(r'guid: (\w+)', read(q) or '')
            if m:
                meta[m.group(1)] = q[:-5]
        elif f.endswith('.prefab.meta'):
            q = os.path.join(dp, f)
            m = re.search(r'guid: (\w+)', read(q) or '')
            if m:
                prefab_meta[m.group(1)] = q[:-5]

terrain_guid = None
for g, p in meta.items():
    if p.endswith('Event_terrain.cs'):
        terrain_guid = g
print('Event_terrain guid:', terrain_guid)

SCRIPT_RE = re.compile(r'm_Script: \{fileID: -?\d+, guid: (\w+), type: 3\}')
PREFAB_RE = re.compile(r'm_SourcePrefab: \{fileID: -?\d+, guid: (\w+), type: 3\}')

scenes = glob.glob(r'Assets\Resources\房间\*.unity')
battle_scenes = []
for sc in scenes:
    t = read(sc) or ''
    if terrain_guid in t:
        battle_scenes.append(sc)
print('含 obj_terrain 的战场场景:', len(battle_scenes))
for s in battle_scenes:
    print('  ', os.path.basename(s))

# 战场场景里挂的脚本（含场景放置 prefab 展开）
mounted = set()
seen = set()
queue = []
for sc in battle_scenes:
    t = read(sc) or ''
    mounted |= set(SCRIPT_RE.findall(t))
    queue += list(PREFAB_RE.findall(t))
while queue:
    g = queue.pop()
    if g in seen:
        continue
    seen.add(g)
    p = prefab_meta.get(g)
    if not p:
        continue
    t = read(p) or ''
    mounted |= set(SCRIPT_RE.findall(t))
    queue += list(PREFAB_RE.findall(t))

mounted_cs = sorted(meta[g] for g in mounted if g in meta and meta[g].startswith('Assets\\Resources'))
print()
print('战场场景挂载的脚本:', len(mounted_cs))
for p in mounted_cs:
    print('  ', p.replace('Assets\\Resources\\', ''))

open('Tools/battle_scene_scripts.txt', 'w', encoding='utf-8').write('\n'.join(mounted_cs))

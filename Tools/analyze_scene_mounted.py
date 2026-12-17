import os, re, glob
from collections import defaultdict

# 1) guid -> cs 路径
meta = {}
for dp, dn, fs in os.walk('Assets'):
    if not q_ok := True:
        pass
for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if f.endswith('.cs.meta'):
            q = os.path.join(dp, f)
            try:
                t = open(q, encoding='utf-8', errors='replace').read()
            except Exception:
                continue
            m = re.search(r'guid: (\w+)', t)
            if m:
                meta[m.group(1)] = q[:-5]

# 2) prefab guid -> 路径
prefab_meta = {}
for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if f.endswith('.prefab.meta'):
            q = os.path.join(dp, f)
            try:
                t = open(q, encoding='utf-8', errors='replace').read()
            except Exception:
                continue
            m = re.search(r'guid: (\w+)', t)
            if m:
                prefab_meta[m.group(1)] = q[:-5]

SCRIPT_RE = re.compile(r'm_Script: \{fileID: -?\d+, guid: (\w+), type: 3\}')
PREFAB_RE = re.compile(r'm_SourcePrefab: \{fileID: -?\d+, guid: (\w+), type: 3\}')

def scan_text(t):
    return set(SCRIPT_RE.findall(t)), set(PREFAB_RE.findall(t))

# 3) 场景
scene_dir = r'Assets\Resources\房间'
scenes = glob.glob(os.path.join(scene_dir, '*.unity'))
print('房间场景数:', len(scenes))

scene_scripts = set()
scene_prefabs = set()
for sc in scenes:
    try:
        t = open(sc, encoding='utf-8', errors='ignore').read()
    except Exception:
        continue
    s, p = scan_text(t)
    scene_scripts |= s
    scene_prefabs |= p
print('场景直接挂的脚本数:', len(scene_scripts), '| 场景里引用的 prefab 数:', len(scene_prefabs))

# 4) 场景放置的 prefab 里含的脚本（含嵌套 prefab，最多展开 4 层）
visited = set()
queue = list(scene_prefabs)
prefab_scripts = set()
while queue:
    g = queue.pop()
    if g in visited:
        continue
    visited.add(g)
    path = prefab_meta.get(g)
    if not path:
        continue
    try:
        t = open(path, encoding='utf-8', errors='ignore').read()
    except Exception:
        continue
    s, p = scan_text(t)
    prefab_scripts |= s
    for np in p:
        if np not in visited:
            queue.append(np)

print('场景放置的 prefab 展开后含脚本数:', len(prefab_scripts), '| 展开 prefab 数:', len(visited))

mounted_guids = scene_scripts | prefab_scripts
mounted_cs = {(meta[g] if g in meta else None) for g in mounted_guids}
mounted_cs = {p for p in mounted_cs if p}

# 5) 所有 Resources 下的脚本
res_scripts = [os.path.join(dp, f) for dp, dn, fs in os.walk(r'Assets\Resources') for f in fs if f.endswith('.cs')]
print()
print('Resources 脚本总数:', len(res_scripts))
mounted_res = sorted(p for p in res_scripts if p in mounted_cs)
only_runtime = sorted(p for p in res_scripts if p not in mounted_cs)
print('其中会挂到场景（含场景放置的 prefab）上的:', len(mounted_res))
print('只在运行时创建的:', len(only_runtime))

print()
print('=== 会挂场景的 Resources 脚本 ===')
for p in mounted_res:
    print('  ', p.replace('Assets\\Resources\\', ''))

open('Tools/scene_mounted_scripts.txt', 'w', encoding='utf-8').write('\n'.join(mounted_res))
print()
print('列表已写入 Tools/scene_mounted_scripts.txt')

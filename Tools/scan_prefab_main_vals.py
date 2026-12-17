import os, re

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass

root = r'Assets\Resources\物体\植物'
bad = []
for dp, dn, fs in os.walk(root):
    for f in sorted(fs):
        if not f.endswith('.prefab'):
            continue
        p = os.path.join(dp, f)
        s = read(p)
        m1 = re.search(r'^\s*main: \{fileID: (-?\d+)\}', s, re.M)
        m2 = re.search(r'^\s*sorting_group: \{fileID: (-?\d+)\}', s, re.M)
        v1 = m1.group(1) if m1 else None
        v2 = m2.group(1) if m2 else None
        if v1 in (None, '0') or v2 in (None, '0'):
            bad.append((f, v1, v2))
        # 只挑植物 prefab（有 main 或 sorting_group）
print('bad/unassigned main/sorting_group prefabs:', len(bad))
for x in bad:
    print('  ', x)

# 查 obj_languatou 的 sorting_group 指向的是哪个 GameObject
p = None
for dp, dn, fs in os.walk(root):
    if 'obj_languatou.prefab' in fs:
        p = os.path.join(dp, 'obj_languatou.prefab')
s = read(p)
m = re.search(r'^\s*sorting_group: \{fileID: (-?\d+)\}', s, re.M)
print('languatou sorting_group:', m.group(1) if m else None)

import os, re
from collections import defaultdict

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass
    return None

def norm(x):
    return re.sub(r'[^a-z0-9\u4e00-\u9fff]', '', x.lower())

ROOT = r'Assets'

# prefab 按规范化名
prefabs = defaultdict(list)
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith('.prefab'):
            p = os.path.join(dp, f)
            prefabs[norm(f[:-7])].append(p)

def has_sorting_group(path):
    s = read(path) or ''
    return 'SortingGroup:' in s

def is_variant(path):
    s = read(path) or ''
    return 'm_SourcePrefab:' in s or 'PrefabInstance:' in s

rows = []
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s = read(p) or ''
        if 'sorting_set' not in s:
            continue
        L = s.replace('\r\n', '\n').replace('\r', '\n').split('\n')
        for i, l in enumerate(L):
            if 'sorting_set' not in l:
                continue
            # 向上找 instance_create 的 prefab
            prefab = None
            for k in range(i, max(-1, i - 30), -1):
                m = re.search(r'global\.instance_create<[\w\.]+>\(\s*([^,]+),', L[k])
                if m:
                    prefab = m.group(1).strip()
                    break
            if not prefab:
                rows.append((f, i + 1, '?', 'no-create', ''))
                continue
            name = norm(prefab.split('.')[-1])
            cands = prefabs.get(name)
            if not cands:
                rows.append((f, i + 1, prefab, 'no-prefab', ''))
                continue
            info = []
            for c in cands:
                info.append((os.path.basename(c), has_sorting_group(c), is_variant(c)))
            if any(x[1] for x in info):
                rows.append((f, i + 1, prefab, 'ok', info))
            else:
                rows.append((f, i + 1, prefab, 'NO-SORTINGGROUP', info))

print('sorting_set 调用点:', len(rows))
from collections import Counter
print(Counter(r[3] for r in rows))
print()
seen = set()
for r in rows:
    if r[3] in ('NO-SORTINGGROUP', 'no-prefab') and r[2] not in seen:
        seen.add(r[2])
        print('%-28s %4d %-40s %s' % (r[0], r[1], r[2], r[3] if r[3]=='no-prefab' else r[4]))

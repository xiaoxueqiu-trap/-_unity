import os, re
from collections import defaultdict
from functools import lru_cache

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

# prefab guid -> path
guid_path = {}
path_guid = {}
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith('.prefab'):
            p = os.path.join(dp, f)
            meta = read(p + '.meta')
            if not meta:
                continue
            m = re.search(r'guid:\s*([0-9a-f]{32})', meta)
            if m:
                guid_path[m.group(1)] = p
                path_guid[p] = m.group(1)

prefabs = defaultdict(list)
for p in path_guid:
    prefabs[norm(os.path.basename(p)[:-7])].append(p)

@lru_cache(maxsize=None)
def has_sorting_group(path):
    s = read(path) or ''
    if 'SortingGroup:' in s:
        return True
    # 变体：跟着 m_SourcePrefab 往上找
    m = re.search(r'm_SourcePrefab:\s*\{fileID:\s*-?\d+,\s*guid:\s*([0-9a-f]{32})', s)
    if m and m.group(1) in guid_path:
        return has_sorting_group(guid_path[m.group(1)])
    return False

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
            prefab = None
            for k in range(i, max(-1, i - 40), -1):
                m = re.search(r'global\.instance_create<[\w\.]+>\(\s*([^,]+),', L[k])
                if m:
                    prefab = m.group(1).strip()
                    break
            if not prefab:
                rows.append((f, i + 1, '?', 'unknown'))
                continue
            name = norm(prefab.split('.')[-1])
            cands = prefabs.get(name, [])
            if not cands:
                rows.append((f, i + 1, prefab, 'no-prefab'))
            elif any(has_sorting_group(c) for c in cands):
                rows.append((f, i + 1, prefab, 'ok'))
            else:
                rows.append((f, i + 1, prefab, 'NO-SG:' + ','.join(os.path.basename(c) for c in cands)))

from collections import Counter
print('sorting_set 调用点:', len(rows))
print(Counter(r[3] if r[3] in ('ok', 'no-prefab', 'unknown') else 'NO-SG' for r in rows))
print()
for r in rows:
    if r[3] not in ('ok',):
        print('%-28s %4d %-42s %s' % (r[0], r[1], r[2], r[3]))

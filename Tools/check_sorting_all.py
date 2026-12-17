import os, re
from collections import defaultdict, Counter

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

# prefab guid <-> path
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

# 字段 -> guid（全部 YAML）
field_guids = defaultdict(set)
fre = re.compile(r'^\s{2,}([A-Za-z_\u4e00-\u9fff][\w\u4e00-\u9fff]*):\s*\{fileID:\s*-?\d+,\s*guid:\s*([0-9a-f]{32})', re.M)
# 变体 propertyPath + objectReference
vre = re.compile(r'propertyPath:\s*([A-Za-z_\u4e00-\u9fff][\w\u4e00-\u9fff]*)\s*\n\s*value:[^\n]*\n\s*objectReference:\s*\{fileID:\s*-?\d+(?:,\s*guid:\s*([0-9a-f]{32}))?', re.M)
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith(('.prefab', '.unity', '.asset')):
            s = read(os.path.join(dp, f))
            if not s:
                continue
            for m in fre.finditer(s):
                field_guids[m.group(1)].add(m.group(2))
            for m in vre.finditer(s):
                if m.group(2):
                    field_guids[m.group(1)].add(m.group(2))

prefabs = defaultdict(list)
for p in path_guid:
    prefabs[norm(os.path.basename(p)[:-7])].append(p)

def has_sg(path, seen=None):
    if seen is None:
        seen = set()
    if path in seen:
        return False
    seen.add(path)
    s = read(path) or ''
    if 'SortingGroup:' in s:
        return True
    m = re.search(r'm_SourcePrefab:\s*\{fileID:\s*-?\d+,\s*guid:\s*([0-9a-f]{32})', s)
    if m and m.group(1) in guid_path:
        return has_sg(guid_path[m.group(1)], seen)
    return False

def is_variant(path):
    s = read(path) or ''
    return 'm_SourcePrefab:' in s

# 收集 sorting_set 的 prefab 表达式
exprs = Counter()
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        s = read(os.path.join(dp, f)) or ''
        if 'sorting_set' not in s:
            continue
        L = s.replace('\r\n', '\n').replace('\r', '\n').split('\n')
        for i, l in enumerate(L):
            if 'sorting_set' not in l:
                continue
            for k in range(i, max(-1, i - 40), -1):
                m = re.search(r'global\.instance_create<[\w\.]+>\(\s*([^,]+),', L[k])
                if m:
                    exprs[m.group(1).strip()] += 1
                    break

print('sorting_set 覆盖的创建表达式:', len(exprs))
unresolved = []
missing = []
for expr, cnt in exprs.items():
    field = expr.split('.')[-1]
    # 1) 名字归一化
    cands = prefabs.get(norm(field), [])
    # 2) 字段 GUID
    if not cands:
        for g in field_guids.get(field, set()):
            if g in guid_path:
                cands.append(guid_path[g])
    if not cands:
        unresolved.append(expr)
        continue
    if any(has_sg(c) for c in cands):
        continue
    for c in cands:
        missing.append((c, is_variant(c)))

print('无法解析的表达式:', len(unresolved))
for u in unresolved:
    print('   ', u)
print()
uniq = {}
for c, v in missing:
    uniq[c] = v
print('缺少 SortingGroup 的 prefab:', len(uniq))
for c, v in sorted(uniq.items(), key=lambda x: os.path.basename(x[0])):
    print('   %-44s %s' % (os.path.basename(c), 'variant' if v else 'plain'))

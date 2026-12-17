import os, re
from collections import defaultdict

def read(p):
    try:
        return open(p, 'rb').read().decode('utf-8', 'ignore')
    except Exception:
        return None

ROOT = r'Assets'

# .cs 文件与类
cs_classes = {}   # file base -> [class names]
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith('.cs'):
            s = read(os.path.join(dp, f)) or ''
            cs_classes[f[:-3]] = re.findall(r'\bclass\s+(\w+)', s)

cls_guid = {}
file_guid = {}
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith('.cs.meta'):
            s = read(os.path.join(dp, f)) or ''
            m = re.search(r'guid:\s*([0-9a-f]{32})', s)
            if m:
                file_guid[f[:-8]] = m.group(1)

# 类名 -> cs 文件（同名类取第一个）
class_file = {}
for base, classes in cs_classes.items():
    for c in classes:
        class_file.setdefault(c, base)

bases = {}
for base, classes in cs_classes.items():
    s = read(os.path.join(ROOT, base + '.cs')) if False else None
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith('.cs'):
            s = read(os.path.join(dp, f)) or ''
            for m in re.finditer(r'\bclass\s+(\w+)\s*:\s*([\w\.]+)', s):
                bases[m.group(1)] = m.group(2)

def is_unit(cls, d=0):
    if d > 12 or cls not in bases:
        return False
    b = bases[cls]
    if b == 'UnitScript':
        return True
    if b in ('MonoBehaviour', 'ScriptableObject'):
        return False
    return is_unit(b, d + 1)

# prefab: guid -> path / classes / fields
prefab_guid = {}
guid_path = {}
guid_classes = {}
guid_fields = {}
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if not f.endswith('.prefab'):
            continue
        p = os.path.join(dp, f)
        meta = read(p + '.meta')
        if not meta:
            continue
        m = re.search(r'guid:\s*([0-9a-f]{32})', meta)
        if not m:
            continue
        g = m.group(1)
        prefab_guid[p] = g
        guid_path[g] = p
        s = read(p) or ''
        cls = []
        for mm in re.finditer(r'm_Script:\s*\{fileID:\s*11500000,\s*guid:\s*([0-9a-f]{32})', s):
            base = None
            for fbase, fg in file_guid.items():
                if fg == mm.group(1):
                    base = fbase
                    break
            if base:
                for c in cs_classes.get(base, []):
                    if c not in cls:
                        cls.append(c)
        guid_classes[g] = cls
        fld = {}
        for mm in re.finditer(r'^\s{2,}([A-Za-z_\u4e00-\u9fff][\w\u4e00-\u9fff]*):\s*\{fileID:\s*-?\d+,\s*guid:\s*([0-9a-f]{32})', s, re.M):
            if mm.group(2) in guid_path:
                fld[mm.group(1)] = mm.group(2)
        # 变体 prefab 的 m_Modifications
        for mm in re.finditer(r'propertyPath:\\s*([\\w\\u4e00-\\u9fff]+)\\s*\\n\\s*value:[^\\n]*\\n\\s*objectReference:\\s*\\{fileID:\\s*-?\\d+(?:,\\s*guid:\\s*([0-9a-f]{32}))?', s):
            gg = mm.group(2)
            if gg and gg in guid_path:
                fld[mm.group(1)] = gg
        guid_fields[g] = fld

# 变体：prefab -> 源 prefab guid\nprefab_parent = {}\nfor g, pp in guid_path.items():\n    ss = read(pp) or ''\n    mm = re.search(r'm_SourcePrefab:\\s*\\{fileID:\\s*-?\\d+,\\s*guid:\\s*([0-9a-f]{32})', ss)\n    if mm and mm.group(1) in guid_path:\n        prefab_parent[g] = mm.group(1)\ndef inherit(g, seen=None):\n    if seen is None: seen=set()\n    if g in seen: return\n    seen.add(g)\n    pg = prefab_parent.get(g)\n    if pg:\n        for c in guid_classes.get(pg, []):\n            if c not in guid_classes[g]: guid_classes[g].append(c)\n        for k, v in guid_fields.get(pg, {}).items():\n            guid_fields[g].setdefault(k, v)\n        inherit(pg, seen)\nfor g in list(guid_path.keys()):\n    inherit(g)\n\n# 类 -> 它所在的 prefab guid 列表
class_prefabs = defaultdict(set)
for g, cls in guid_classes.items():
    for c in cls:
        class_prefabs[c].add(g)

def unit_class_of_guid(g):
    for c in guid_classes.get(g, []):
        if c != 'UnitScript' and is_unit(c):
            return c
    return None

report = []
resolved = []
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s = read(p) or ''
        if 'instance_create<UnitScript>' not in s:
            continue
        cls_names = set(cs_classes.get(f[:-3], []))
        for m in re.finditer(r'global\.instance_create<UnitScript>\(([^,]+),', s):
            expr = m.group(1).strip()
            if '.' in expr:
                report.append((f[:-3], expr, 'holder.field'))
                continue
            target = None
            for cname in cls_names:
                for pg in class_prefabs.get(cname, ()):
                    t = guid_fields.get(pg, {}).get(expr)
                    if t:
                        target = t
                        break
                if target:
                    break
            if not target:
                report.append((f[:-3], expr, 'field not found'))
                continue
            uc = unit_class_of_guid(target)
            if not uc:
                report.append((f[:-3], expr, 'prefab has no unit class'))
                continue
            resolved.append((f[:-3], expr, uc))
            report.append((f[:-3], expr, uc))

print('可解析:', len(resolved))
from collections import Counter
c = Counter(r[2] for r in report)
for k, v in c.most_common(8):
    print('  ', k, v)
for r in resolved[:20]:
    print('   ', r)

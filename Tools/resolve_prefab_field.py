import os, re

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass
    return None

ROOT = r'Assets\Resources'

# 1) 类 -> cs guid
cls_guid = {}
cs_files = {}
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith('.cs'):
            base = f[:-3]
            p = os.path.join(dp, f)
            cs_files[base] = (p, read(p) or '')
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith('.cs.meta'):
            s = read(os.path.join(dp, f))
            if not s:
                continue
            m = re.search(r'guid:\s*([0-9a-f]{32})', s)
            if m:
                cls_guid[f[:-8]] = m.group(1)

# 2) prefab 文件 -> guid
prefab_guid = {}
prefab_path = {}
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith('.prefab'):
            p = os.path.join(dp, f)
            meta = read(p + '.meta')
            if not meta:
                continue
            m = re.search(r'guid:\s*([0-9a-f]{32})', meta)
            if m:
                prefab_guid[f[:-7]] = m.group(1)
                prefab_path[f[:-7]] = p

guid_prefab = {v: k for k, v in prefab_guid.items()}

# 3) prefab -> 组件类集合
guid2class = cls_guid
prefab_classes = {}
for name, p in prefab_path.items():
    s = read(p) or ''
    lst = []
    for m in re.finditer(r'm_Script:\s*\{fileID:\s*11500000,\s*guid:\s*([0-9a-f]{32})', s):
        c = guid2class.get(m.group(1))
        if c:
            lst.append(c)
    prefab_classes[name] = lst

bases = {}
for key, (p, s) in cs_files.items():
    for m in re.finditer(r'\bclass\s+(\w+)\s*:\s*([\w\.]+)', s):
        bases[m.group(1)] = m.group(2)

def is_unit(cls, d=0):
    if d > 10 or cls not in bases:
        return False
    b = bases[cls]
    if b == 'UnitScript':
        return True
    if b in ('MonoBehaviour', 'ScriptableObject'):
        return False
    return is_unit(b, d + 1)

def unit_class_of_prefab(name):
    for c in prefab_classes.get(name, []):
        if c != 'UnitScript' and is_unit(c):
            return c
    return None

# 4) prefab -> {字段名: prefab名}
field_map = {}
for name, p in prefab_path.items():
    s = read(p) or ''
    fm = {}
    for m in re.finditer(r'^\s{2,}([A-Za-z_\u4e00-\u9fff][\w\u4e00-\u9fff]*):\s*\{fileID:\s*(-?\d+),\s*guid:\s*([0-9a-f]{32})', s, re.M):
        g = m.group(3)
        pn = guid_prefab.get(g)
        if pn:
            fm[m.group(1)] = pn
    field_map[name] = fm

# 5) 类 -> 它所在的 prefab
class_prefab = {}
for name, lst in prefab_classes.items():
    for c in lst:
        class_prefab.setdefault(c, name)

# 6) 处理每个文件里的 instance_create<UnitScript>
report = []
resolved = 0
for base, (p, s) in cs_files.items():
    if 'instance_create<UnitScript>' not in s:
        continue
    for m in re.finditer(r'global\.instance_create<UnitScript>\(([^,]+),', s):
        expr = m.group(1).strip()
        # 只处理裸字段
        if '.' in expr:
            report.append((base, expr, 'holder.field'))
            continue
        pf = class_prefab.get(base)
        if not pf:
            report.append((base, expr, 'no prefab'))
            continue
        target = field_map.get(pf, {}).get(expr)
        if not target:
            report.append((base, expr, 'field not found'))
            continue
        c = unit_class_of_prefab(target)
        if not c:
            report.append((base, expr, 'prefab no unit class'))
            continue
        report.append((base, expr, c))
        resolved += 1

print('可解析的简单字段:', resolved)
from collections import Counter
c = Counter(r[2] for r in report)
for k, v in c.most_common(10):
    print('  ', k, v)
for r in report[:15]:
    print('   ', r)

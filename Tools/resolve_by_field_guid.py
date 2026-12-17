import os, re
from collections import defaultdict

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e, b[:3] == '\ufeff'
        except Exception:
            pass
    return None, None, False

def write(p, s, enc, bom):
    d = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
    if bom and enc == 'utf-8-sig':
        d = b'\xef\xbb\xbf' + d
    open(p, 'wb').write(d)

ROOT = r'Assets'

# --- cs 类信息 ---
cs_classes = {}
bases = {}
guid_file = {}
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        p = os.path.join(dp, f)
        if f.endswith('.cs'):
            s = read(p)[0] or ''
            cs_classes[f[:-3]] = re.findall(r'\bclass\s+(\w+)', s)
            for m in re.finditer(r'\bclass\s+(\w+)\s*:\s*([\w\.]+)', s):
                bases[m.group(1)] = m.group(2)
        elif f.endswith('.cs.meta'):
            s = read(p)[0] or ''
            m = re.search(r'guid:\s*([0-9a-f]{32})', s)
            if m:
                guid_file[m.group(1)] = f[:-8]

def is_unit(cls, d=0):
    if d > 12 or cls not in bases:
        return False
    b = bases[cls]
    if b == 'UnitScript':
        return True
    if b in ('MonoBehaviour', 'ScriptableObject'):
        return False
    return is_unit(b, d + 1)

# --- prefab guid -> path / classes(含源 prefab 继承) ---
guid_path = {}
prefab_guid = {}
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith('.prefab'):
            p = os.path.join(dp, f)
            meta = read(p + '.meta')[0]
            if not meta:
                continue
            m = re.search(r'guid:\s*([0-9a-f]{32})', meta)
            if m:
                guid_path[m.group(1)] = p
                prefab_guid[p] = m.group(1)

direct_cls = {}
sources = {}
for g, p in guid_path.items():
    s = read(p)[0] or ''
    cls = []
    for m in re.finditer(r'm_Script:\s*\{fileID:\s*11500000,\s*guid:\s*([0-9a-f]{32})', s):
        base = guid_file.get(m.group(1))
        if base:
            cls.extend(cs_classes.get(base, []))
    direct_cls[g] = cls
    src = set()
    for m in re.finditer(r'm_SourcePrefab:\s*\{fileID:\s*-?\d+,\s*guid:\s*([0-9a-f]{32})', s):
        if m.group(1) in guid_path:
            src.add(m.group(1))
    sources[g] = src

from functools import lru_cache
@lru_cache(maxsize=None)
def all_classes(g):
    out = set(direct_cls.get(g, []))
    for sg in sources.get(g, ()):
        out |= all_classes(sg)
    return frozenset(out)

def unit_class(g):
    for c in all_classes(g):
        if c != 'UnitScript' and is_unit(c):
            return c
    return None

# --- 全局字段 -> guid（扫所有 prefab/unity/asset YAML）---
field_guids = defaultdict(set)
field_re = re.compile(r'^\s{2,}([A-Za-z_\u4e00-\u9fff][\w\u4e00-\u9fff]*):\s*\{fileID:\s*-?\d+,\s*guid:\s*([0-9a-f]{32})', re.M)
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith(('.prefab', '.unity', '.asset')):
            s = read(os.path.join(dp, f))[0]
            if not s:
                continue
            for m in field_re.finditer(s):
                field_guids[m.group(1)].add(m.group(2))

resolved = 0
unresolved = []
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s, enc, bom = read(p)
        if s is None or 'instance_create<UnitScript>' not in s:
            continue
        new = s
        off = 0
        pos = 0
        while True:
            i = s.find('global.instance_create<UnitScript>(', pos)
            if i < 0:
                break
            j = s.index('(', i)
            depth = 0
            k = j
            while k < len(s):
                if s[k] == '(':
                    depth += 1
                elif s[k] == ')':
                    depth -= 1
                    if depth == 0:
                        break
                k += 1
            call = s[i:k + 1]
            pos = k + 1
            m = re.match(r'\s*([^,]+),', call[call.index('(') + 1:])
            if not m:
                continue
            expr = m.group(1).strip()
            field = expr.split('.')[-1]
            guids = field_guids.get(field, set())
            uc = None
            for g in guids:
                if g in guid_path:
                    uc = unit_class(g)
                    if uc:
                        break
            if not uc:
                unresolved.append((f[:-3], expr, 'unresolved'))
                continue
            newcall = call.replace('instance_create<UnitScript>', 'instance_create<' + uc + '>', 1)
            new = new[:i + off] + newcall + new[k + 1 + off:]
            off += len(newcall) - len(call)
            resolved += 1
        if new != s:
            if new.count('{') != new.count('}'):
                print('!! brace', f)
                continue
            write(p, new, enc, bom)

print('resolved:', resolved)
print('unresolved:', len(unresolved))
for u in unresolved[:25]:
    print('   ', u)

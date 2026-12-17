import os, re

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e, b[:3] == b'\xef\xbb\xbf'
        except Exception:
            pass
    return None, None, False

def write(p, s, enc, bom):
    d = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
    if bom and enc == 'utf-8-sig':
        d = b'\xef\xbb\xbf' + d
    open(p, 'wb').write(d)

def norm(x):
    return re.sub(r'[^a-z0-9\u4e00-\u9fff]', '', x.lower())

ROOT = r'Assets'

# prefab 规范化名 -> 路径
prefab_by_norm = {}
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith('.prefab'):
            prefab_by_norm.setdefault(norm(f[:-7]), []).append(os.path.join(dp, f))

# cs 类与继承
cs_classes = {}
bases = {}
guid_file = {}
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith('.cs'):
            p = os.path.join(dp, f)
            s = read(p)[0] or ''
            cs_classes[f[:-3]] = re.findall(r'\bclass\s+(\w+)', s)
            for m in re.finditer(r'\bclass\s+(\w+)\s*:\s*([\w\.]+)', s):
                bases[m.group(1)] = m.group(2)
        elif f.endswith('.cs.meta'):
            s = read(os.path.join(dp, f))[0] or ''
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

def prefab_unit_class(path):
    s = read(path)[0] or ''
    lst = []
    for m in re.finditer(r'm_Script:\s*\{fileID:\s*11500000,\s*guid:\s*([0-9a-f]{32})', s):
        base = guid_file.get(m.group(1))
        if base:
            for c in cs_classes.get(base, []):
                lst.append(c)
    for c in lst:
        if c != 'UnitScript' and is_unit(c):
            return c
    return None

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
            inner = call[call.index('(') + 1:]
            m = re.match(r'\s*([^,]+),', inner)
            if not m:
                continue
            expr = m.group(1).strip()
            if '.' in expr:
                unresolved.append((f[:-3], expr, 'holder'))
                continue
            cand = prefab_by_norm.get(norm(expr))
            if not cand:
                unresolved.append((f[:-3], expr, 'no prefab'))
                continue
            uc = None
            for cp in cand:
                uc = prefab_unit_class(cp)
                if uc:
                    break
            if not uc:
                unresolved.append((f[:-3], expr, 'no unit class'))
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
from collections import Counter
c = Counter(u[2] for u in unresolved)
print(c)
for u in unresolved[:25]:
    print('   ', u)

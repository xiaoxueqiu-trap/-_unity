import os, re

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

def norm(x):
    return re.sub(r'[^a-z0-9\u4e00-\u9fff]', '', x.lower())

ROOT = r'Assets'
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

def is_unit(c, d=0):
    if d > 12 or c not in bases:
        return False
    b = bases[c]
    if b == 'UnitScript':
        return True
    if b in ('MonoBehaviour', 'ScriptableObject'):
        return False
    return is_unit(b, d + 1)

guid_path = {}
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

def prefab_scripts(path):
    s = read(path)[0] or ''
    out = []
    for m in re.finditer(r'm_Script:\s*\{fileID:\s*11500000,\s*guid:\s*([0-9a-f]{32})', s):
        base = guid_file.get(m.group(1))
        if base:
            out.extend(cs_classes.get(base, []))
    return out

def unit_of_prefab(path):
    for c in prefab_scripts(path):
        if c != 'UnitScript' and is_unit(c):
            return c
    return None

# 名称归一化 -> prefab 路径
by_norm = {}
for g, p in guid_path.items():
    by_norm.setdefault(norm(os.path.basename(p)[:-7]), []).append(p)

# change_plant 数组 -> 候选 prefab 路径
arr_targets = {}
for g, p in guid_path.items():
    s = read(p)[0] or ''
    m = re.search(r'change_plant:\s*\n((?:\s*-\s*\{fileID:\s*-?\d+,\s*guid:\s*[0-9a-f]{32}[^\n]*\n)+)', s)
    if not m:
        continue
    guids = re.findall(r'guid:\s*([0-9a-f]{32})', m.group(1))
    paths = [guid_path[x] for x in guids if x in guid_path]
    if paths:
        arr_targets[os.path.basename(p)] = paths

print('数组字段所在 prefab:', {k: len(v) for k, v in arr_targets.items()})

resolved = 0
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
            uc = None
            # 数组形式
            if '[' in field:
                base = field.split('[')[0]
                for pname, paths in arr_targets.items():
                    if base in pname or base.replace('_', '') in pname.replace('_', ''):
                        cands = set()
                        for pp in paths:
                            c = unit_of_prefab(pp)
                            if c:
                                cands.add(c)
                        if len(cands) == 1:
                            uc = cands.pop()
                        break
            else:
                cands = by_norm.get(norm(field), [])
                for pp in cands:
                    uc = unit_of_prefab(pp)
                    if uc:
                        break
            if not uc:
                continue
            newcall = call.replace('instance_create<UnitScript>', 'instance_create<' + uc + '>', 1)
            new = new[:i + off] + newcall + new[k + 1 + off:]
            off += len(newcall) - len(call)
            resolved += 1
            print('resolve', f, '->', uc, '|', expr)
        if new != s:
            if new.count('{') != new.count('}'):
                print('!! brace', f)
                continue
            write(p, new, enc, bom)

print('resolved:', resolved)

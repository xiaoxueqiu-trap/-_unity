import os, re, glob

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

ROOT = r'Assets\Resources'

# ---- 类继承关系 ----
files = {}
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith('.cs'):
            p = os.path.join(dp, f)
            s = read(p)[0]
            if s is not None:
                files[f[:-3]] = (p, s)

bases = {}
for cls, (p, s) in files.items():
    m = re.search(r'\bclass\s+' + cls + r'\s*:\s*([\w\.]+)', s)
    if m:
        bases[cls] = m.group(1)

def is_unit(cls, d=0):
    if d > 10 or cls not in bases:
        return False
    b = bases[cls]
    if b == 'UnitScript':
        return True
    if b in ('MonoBehaviour', 'ScriptableObject'):
        return False
    return is_unit(b, d + 1)

def sets_sorting(cls, d=0):
    if d > 10 or cls not in files:
        return False
    s = files[cls][1]
    if 'sortingLayerName' in s or 'sortingOrder' in s:
        return True
    b = bases.get(cls)
    return sets_sorting(b, d + 1) if b else False

# ---- GUID -> 类名 ----
guid2class = {}
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith('.cs.meta'):
            p = os.path.join(dp, f)
            s = read(p)[0]
            if s is None:
                continue
            m = re.search(r'guid:\s*([0-9a-f]{32})', s)
            if m:
                guid2class[m.group(1)] = f[:-8]

# ---- prefab -> 脚本类集合 ----
prefab_classes = {}
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if not f.endswith('.prefab'):
            continue
        p = os.path.join(dp, f)
        s = read(p)[0]
        if s is None:
            continue
        cls = set()
        for m in re.finditer(r'm_Script:\s*\{fileID:\s*11500000,\s*guid:\s*([0-9a-f]{32})', s):
            c = guid2class.get(m.group(1))
            if c:
                cls.add(c)
        prefab_classes[f[:-7]] = (p, cls)

def prefab_has_unit(name):
    if name in prefab_classes:
        for c in prefab_classes[name][1]:
            if is_unit(c):
                return True
        return False
    return None  # 无法判断

def prefab_sorting(name):
    if name not in prefab_classes:
        return None
    for c in prefab_classes[name][1]:
        if sets_sorting(c):
            return True
    return False

def split_args(a):
    out = []
    depth = 0
    cur = ''
    instr = False
    i = 0
    while i < len(a):
        ch = a[i]
        if instr:
            cur += ch
            if ch == '\\' and i + 1 < len(a):
                cur += a[i + 1]
                i += 2
                continue
            if ch == '"':
                instr = False
            i += 1
            continue
        if ch == '"':
            instr = True
            cur += ch
        elif ch in '([{':
            depth += 1
            cur += ch
        elif ch in ')]}':
            depth -= 1
            cur += ch
        elif ch == ',' and depth == 0:
            out.append(cur.strip())
            cur = ''
        else:
            cur += ch
        i += 1
    if cur.strip():
        out.append(cur.strip())
    return out

def find_calls(text):
    res = []
    idx = 0
    key = 'global.instance_create_t<UnitScript>('
    while True:
        i = text.find(key, idx)
        if i < 0:
            break
        j = i + len(key)
        depth = 1
        k = j
        instr = False
        while k < len(text):
            ch = text[k]
            if instr:
                if ch == '\\':
                    k += 2
                    continue
                if ch == '"':
                    instr = False
            else:
                if ch == '"':
                    instr = True
                elif ch == '(':
                    depth += 1
                elif ch == ')':
                    depth -= 1
                    if depth == 0:
                        break
            k += 1
        res.append((i, k + 1, text[j:k]))
        idx = k + 1
    return res

stats = {'done': 0, 'skip': 0}
for cls, (p, s) in list(files.items()):
    if 'instance_create_t<UnitScript>' not in s:
        continue
    calls = find_calls(s)
    for (start, end, argstr) in reversed(calls):
        args = split_args(argstr)
        if len(args) < 5:
            stats['skip'] += 1
            continue
        prefab, pos, rot, layer, depth = args[:5]
        rest = args[5:]
        parent = None
        for r in rest:
            if r == 'null':
                continue
            if '=>' in r:
                stats['skip'] += 1
                parent = None
                break
            parent = r
        t_init_needed = prefab_has_unit(prefab)
        need_sort = prefab_sorting(prefab)
        if need_sort is None:
            need_sort = True
        if t_init_needed is None:
            t_init_needed = True

        parts = []
        if parent:
            parts.append('o.transform.SetParent(' + parent + ')')
        if need_sort:
            parts.append('global.sorting_set(o, ' + layer + ', ' + depth + ')')
        new_args = [prefab, pos, rot]
        new_args.append('item => { }' if t_init_needed else 'null')
        if parts:
            new_args.append('o => { ' + '; '.join(parts) + '; }')
        call = 'global.instance_create<UnitScript>(' + ', '.join(new_args) + ')'

        pre = s[:start]
        m = re.search(r'var\s+(\w+)\s*=\s*$', pre)
        m2 = re.search(r'([A-Za-z_]\w*)\s*=\s*$', pre)
        if m:
            call = 'var (' + m.group(1) + ', _) = ' + call
            pre = pre[:m.start()]
        elif m2:
            call = m2.group(1) + ' = ' + call + '.return_t'
            pre = pre[:m2.start()]
        tail = s[end:]
        if re.match(r'\.(GetComponent|transform|gameObject)', tail):
            call = call + '.return_t'
        s = pre + call + tail
        stats['done'] += 1
    if s.count('{') != s.count('}'):
        print('!! brace', cls)
        continue
    write(p, s, *read(p)[1:])
print(stats)

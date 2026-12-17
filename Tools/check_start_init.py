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

files = {}
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith('.cs'):
            p = os.path.join(dp, f)
            s = read(p)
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

guid2class = {}
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith('.cs.meta'):
            s = read(os.path.join(dp, f))
            if s:
                m = re.search(r'guid:\s*([0-9a-f]{32})', s)
                if m:
                    guid2class[m.group(1)] = f[:-8]

prefab_unit = {}
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith('.prefab'):
            s = read(os.path.join(dp, f))
            if s is None:
                continue
            has = False
            for m in re.finditer(r'm_Script:\s*\{fileID:\s*11500000,\s*guid:\s*([0-9a-f]{32})', s):
                c = guid2class.get(m.group(1))
                if c and is_unit(c):
                    has = True
                    break
            prefab_unit[f[:-7]] = has

def call_end(text, start):
    j = text.index('(', start)
    depth = 0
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
                    return k + 1
        k += 1
    return -1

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

missing = []
for cls, (p, s) in files.items():
    idx = 0
    while True:
        i = s.find('global.instance_create<', idx)
        if i < 0:
            break
        end = call_end(s, i)
        call = s[i:end]
        m = re.match(r'global\.instance_create<([\w\.]+)>', call)
        typ = m.group(1)
        inner = call[call.index('(') + 1:-1]
        args = split_args(inner)
        prefab = args[0] if args else '?'
        t_init = args[3] if len(args) >= 4 else None
        has_init = bool(t_init) and t_init != 'null'
        # 解析 prefab 变量名
        name = re.sub(r'[^\w]', '', prefab)
        pu = prefab_unit.get(name)
        if pu is None:
            # 尝试 obj_ 前缀
            pu = prefab_unit.get(name.replace('global.', ''))
        if pu and not has_init:
            missing.append((cls, i + 1, typ, prefab[:40], 'prefab 有 UnitScript 但 t_init 为空'))
        elif pu is None and not has_init and typ == 'UnitScript':
            missing.append((cls, i + 1, typ, prefab[:40], '无法确认 prefab（建议给非空 t_init 或确认无 UnitScript）'))
        idx = end

print('=== 可能有 Start_Init 遗漏的 instance_create ===')
for x in missing:
    print('   %-26s %5d  T=%-18s %-32s %s' % x)
print('总计', len(missing))

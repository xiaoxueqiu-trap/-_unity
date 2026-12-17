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

ROOT = r'Assets\Resources'
files = {}
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith('.cs'):
            p = os.path.join(dp, f)
            s = read(p)[0]
            if s is not None:
                files[f[:-3]] = (p, s)

# 类继承（类名可能与文件名不同，扫 class 声明）
bases = {}
for file_cls, (p, s) in files.items():
    for m in re.finditer(r'\bclass\s+(\w+)\s*:\s*([\w\.]+)', s):
        bases[m.group(1)] = m.group(2)

def is_unit_cls(cls, d=0):
    if d > 10 or cls not in bases:
        return False
    b = bases[cls]
    if b == 'UnitScript':
        return True
    if b in ('MonoBehaviour', 'ScriptableObject'):
        return False
    return is_unit_cls(b, d + 1)

# GUID -> 类
guid2class = {}
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith('.cs.meta'):
            s = read(os.path.join(dp, f))[0]
            if s:
                m = re.search(r'guid:\s*([0-9a-f]{32})', s)
                if m:
                    guid2class[m.group(1)] = f[:-8]

# prefab -> 类列表（按 m_Script 顺序）
prefab_cls = {}
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith('.prefab'):
            s = read(os.path.join(dp, f))[0]
            if s is None:
                continue
            lst = []
            for m in re.finditer(r'm_Script:\s*\{fileID:\s*11500000,\s*guid:\s*([0-9a-f]{32})', s):
                c = guid2class.get(m.group(1))
                if c:
                    lst.append(c)
            prefab_cls[f[:-7]] = lst

def prefab_unit_class(name):
    lst = prefab_cls.get(name)
    if not lst:
        return None
    for c in lst:
        if c != 'UnitScript' and is_unit_cls(c):
            return c
    return None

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

changed = 0
for file_cls, (p, s) in files.items():
    if 'instance_create<UnitScript>' not in s:
        continue
    new_text = s
    off = 0
    pos = 0
    while True:
        i = s.find('global.instance_create<UnitScript>(', pos)
        if i < 0:
            break
        end = call_end(s, i)
        call = s[i:end]
        inner = call[call.index('(') + 1:-1]
        # 取第一个参数
        depth = 0
        first = ''
        for ch in inner:
            if ch in '([{':
                depth += 1
            elif ch in ')]}':
                depth -= 1
            elif ch == ',' and depth == 0:
                break
            first += ch
        prefab = first.strip()
        pos = end
        name = prefab.split('.')[-1].strip()
        c = prefab_unit_class(name)
        if not c:
            continue
        new_call = call.replace('instance_create<UnitScript>', 'instance_create<' + c + '>', 1)
        new_text = new_text[:i + off] + new_call + new_text[end + off:]
        off += len(new_call) - len(call)
        print('T:', file_cls, '->', c, '| prefab', name)
    if new_text != s:
        if new_text.count('{') != new_text.count('}'):
            print('!! brace', file_cls)
            continue
        write(p, new_text, *read(p)[1:])
        changed += 1

print('files changed', changed)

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

bases = {}
for cls, (p, s) in files.items():
    m = re.search(r'\bclass\s+' + cls + r'\s*:\s*([\w\.]+)', s)
    if m:
        bases[cls] = m.group(1)

guid2class = {}
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith('.cs.meta'):
            s = read(os.path.join(dp, f))[0]
            if s:
                m = re.search(r'guid:\s*([0-9a-f]{32})', s)
                if m:
                    guid2class[m.group(1)] = f[:-8]

prefab_cls = {}
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith('.prefab'):
            s = read(os.path.join(dp, f))[0]
            if s is None:
                continue
            cls = set()
            for m in re.finditer(r'm_Script:\s*\{fileID:\s*11500000,\s*guid:\s*([0-9a-f]{32})', s):
                c = guid2class.get(m.group(1))
                if c:
                    cls.add(c)
            prefab_cls[f[:-7]] = cls

def has_init(cls):
    if cls not in files:
        return False
    s = files[cls][1]
    if 'On_Start_Init' in s:
        return True
    b = bases.get(cls)
    return has_init(b) if b and b != 'MonoBehaviour' else False

def prefab_has_init(name):
    if name not in prefab_cls:
        return None
    return any(has_init(c) for c in prefab_cls[name])

n = 0
for cls, (p, s) in files.items():
    if 'item => { }' not in s:
        continue
    L = s.replace('\r\n', '\n').split('\n')
    changed = False
    for i, l in enumerate(L):
        if 'item => { }' not in l or 'instance_create<' not in l:
            continue
        m = re.search(r'instance_create<[\w\.]+>\(([^,]+),', l)
        if not m:
            continue
        prefab = m.group(1).strip()
        name = re.sub(r'[^\w]', '', prefab.split('.')[-1])
        hi = prefab_has_init(name)
        if hi is False:
            L[i] = l.replace('item => { }', 'null')
            changed = True
            n += 1
            print('reverted', cls, i + 1, prefab)
    if changed:
        s2 = '\r\n'.join(L) if '\r\n' in s else '\n'.join(L)
        if s2.count('{') != s2.count('}'):
            print('!! brace', cls)
            continue
        write(p, s2, *read(p)[1:])
print('total', n)

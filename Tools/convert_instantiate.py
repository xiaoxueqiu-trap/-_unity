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

def is_unit(cls, d=0):
    if d > 10 or cls not in bases:
        return False
    b = bases[cls]
    if b == 'UnitScript':
        return True
    if b in ('MonoBehaviour', 'ScriptableObject'):
        return False
    return is_unit(b, d + 1)

def has_init(cls, d=0):
    if d > 10 or cls not in files:
        return False
    s = files[cls][1]
    if 'On_Start_Init' in s:
        return True
    b = bases.get(cls)
    return has_init(b, d + 1) if b and b not in ('MonoBehaviour', 'UnitScript') else ('On_Start_Init' in files['UnitScript'][1])

# A: var X = Instantiate(P, POS, ROT).GetComponent<T>();
patA = re.compile(r'var\s+(\w+)\s*=\s*Instantiate\((.*?)\)\.GetComponent<(\w+)>\(\)')
# C: 独立语句 Instantiate(P, POS, ROT);
patC = re.compile(r'^(\s*)Instantiate\((.*?)\);\s*$', re.M)

doneA = 0
doneC = 0
skipped = []

for cls, (p, s) in files.items():
    if 'Instantiate(' not in s or cls == 'global':
        continue
    orig = s

    def replA(m):
        global doneA
        name, args, typ = m.group(1), m.group(2), m.group(3)
        if is_unit(typ):
            init = 'item => { }' if has_init(typ) else 'null'
            new = 'var ' + name + ' = global.instance_create<' + typ + '>(' + args + ', ' + init + ').return_t'
        else:
            new = 'var ' + name + ' = global.instance_create<UnitScript>(' + args + ').return_obj.GetComponent<' + typ + '>()'
        doneA += 1
        return new

    s = patA.sub(replA, s)

    def replC(m):
        global doneC
        indent, args = m.group(1), m.group(2)
        doneC += 1
        return indent + 'global.instance_create<UnitScript>(' + args + ');'

    s = patC.sub(replC, s)

    if s != orig:
        if s.count('{') != s.count('}'):
            print('!! brace', cls)
            continue
        write(p, s, *read(p)[1:])

print('A converted:', doneA, '| C converted:', doneC)

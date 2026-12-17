import os, re, sys

DRY = os.environ.get('DRY', '1') == '1'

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

SUBS = ['Event_baozi', 'Event_basketball', 'Event_bean', 'Event_boss_bean', 'Event_butter', 'Event_corn',
        'Event_jianci_bullet', 'Event_juanxincai', 'Event_melom', 'Event_star', 'Event_wintermelom']
TYPES = ['bulletparent', 'shootbulletparent', 'throwbulletparent'] + SUBS

# 1) 找创建点（只认 instance_create / Instantiate 的行）
rows = []
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s, enc, bom = read(p)
        if s is None:
            continue
        nl = '\r\n' if '\r\n' in s else '\n'
        L = s.split(nl)
        for i, l in enumerate(L):
            if 'GetComponent<' not in l:
                continue
            if 'instance_create' not in l and 'Instantiate(' not in l:
                continue
            if not any('GetComponent<' + t + '>' in l for t in TYPES):
                continue
            m = re.match(r'\s*(?:var\s+)?([\w\.]+)\s*=', l)
            if not m:
                rows.append((p, i, None, L))
                continue
            rows.append((p, i, m.group(1), L))

print('创建点:', len(rows))
plans = []
for p, i, var, L in rows:
    if var is None:
        print('  !! 非赋值:', os.path.basename(p), i + 1)
        continue
    cre = len(re.match(r'[ \t]*', L[i]).group(0))
    last = i
    k = i + 1
    while k < len(L):
        line = L[k]
        st = line.strip()
        ind = len(re.match(r'[ \t]*', line).group(0))
        if st.startswith('}') and ind <= cre:
            break
        if ind == cre and re.match(r'\s*' + re.escape(var) + r'\s*\.', line):
            last = k
        k += 1
    plans.append((p, i, var, last, L))
    print('  %-30s create@%-4d var=%-10s insert-after=%-4d  %s' % (os.path.basename(p), i + 1, var, last + 1, L[last].strip()[:70]))

if DRY:
    sys.exit(0)

# 2) 转换类文件
def class_path(name):
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if name + '.cs' in fs:
            return os.path.join(dp, name + '.cs')
    return None

# 基类
p = class_path('bulletparent')
s, enc, bom = read(p)
assert 'class bulletparent : MonoBehaviour' in s
s = s.replace('class bulletparent : MonoBehaviour', 'class bulletparent : UnitScript', 1)
write(p, s, enc, bom)
print('bulletparent -> UnitScript')

for name in ['shootbulletparent', 'throwbulletparent']:
    p = class_path(name)
    s, enc, bom = read(p)
    assert 'protected virtual void Start()' in s, name
    s = s.replace('protected virtual void Start()', 'protected override void On_Start_Init()', 1)
    write(p, s, enc, bom)
    print(name, 'ok')

for name in SUBS:
    p = class_path(name)
    s, enc, bom = read(p)
    if 'protected override void Start()' not in s:
        print(name, 'no override Start')
        continue
    s = s.replace('protected override void Start()', 'protected override void On_Start_Init()', 1)
    s = s.replace('base.Start();', 'base.On_Start_Init();')
    write(p, s, enc, bom)
print('subclasses ok')

# 3) 插调用
by = {}
for p, i, var, last, L in plans:
    by.setdefault(p, []).append((last, var))
for p, items in by.items():
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    L = s.split(nl)
    for last, var in sorted(items, reverse=True):
        indent = re.match(r'[ \t]*', L[last]).group(0)
        L.insert(last + 1, indent + var + '.Start_Init();')
    write(p, nl.join(L), enc, bom)
print('inserted calls:', sum(len(v) for v in by.values()))

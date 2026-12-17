import os, re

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

def class_path(name):
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if name + '.cs' in fs:
            return os.path.join(dp, name + '.cs')
    return None

# 1) bulletparent -> UnitScript
p = class_path('bulletparent')
s, enc, bom = read(p)
assert 'class bulletparent : MonoBehaviour' in s
s = s.replace('class bulletparent : MonoBehaviour', 'class bulletparent : UnitScript', 1)
if not DRY: write(p, s, enc, bom)
print('bulletparent -> UnitScript')

# 2) 两个中间层：virtual Start -> override On_Start_Init，并保留 Start 兜底
for name in ['shootbulletparent', 'throwbulletparent']:
    p = class_path(name)
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    assert 'protected virtual void Start()' in s, name
    s = s.replace('protected virtual void Start()', 'protected override void On_Start_Init()', 1)
    if 'protected virtual void Start()' not in s and 'void Start()' not in s.split('protected override void On_Start_Init()')[1][:200]:
        # 在 On_Start_Init 之后插入 Start 兜底
        anchor = 'protected override void On_Start_Init()'
        idx = s.index(anchor)
        # 找到该方法结束：简单按大括号配对
        j = s.index('{', idx)
        depth = 0
        for k in range(j, len(s)):
            if s[k] == '{':
                depth += 1
            elif s[k] == '}':
                depth -= 1
                if depth == 0:
                    end = k + 1
                    break
        block = (nl + nl +
                 '    //兜底：还没加显式调用的创建点靠 Start 在下一帧初始化（幂等，不影响已显式初始化的）' + nl +
                 '    protected virtual void Start()' + nl +
                 '    {' + nl +
                 '        Start_Init();' + nl +
                 '    }')
        s = s[:end] + block + s[end:]
    if not DRY: write(p, s, enc, bom)
    print(name, 'ok')

# 3) 子类 override Start -> On_Start_Init
for name in SUBS:
    p = class_path(name)
    s, enc, bom = read(p)
    if 'protected override void Start()' not in s:
        print('  skip', name)
        continue
    s = s.replace('protected override void Start()', 'protected override void On_Start_Init()', 1)
    s = s.replace('base.Start();', 'base.On_Start_Init();')
    if not DRY: write(p, s, enc, bom)
print('subclasses done')

# 4) 创建点（GetComponent 在创建行上的 6 处）
plans = []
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
            if not any(('GetComponent<' + t + '>') in l for t in ['throwbulletparent', 'shootbulletparent', 'bulletparent'] + SUBS):
                continue
            m = re.match(r'\s*(?:var\s+)?([\w\.]+)\s*=', l)
            if not m:
                continue
            var = m.group(1)
            cre = len(re.match(r'[ \t]*', l).group(0))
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
            plans.append((p, last, var))

by = {}
for p, last, var in plans:
    by.setdefault(p, []).append((last, var))
for p, items in by.items():
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    L = s.split(nl)
    for last, var in sorted(items, reverse=True):
        indent = re.match(r'[ \t]*', L[last]).group(0)
        L.insert(last + 1, indent + var + '.Start_Init();')
    if not DRY: write(p, nl.join(L), enc, bom)
print('calls:', len(plans))

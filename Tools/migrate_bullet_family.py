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

SUBS = ['Event_boss10star', 'Event_boss1hudie', 'Event_boss1nosun', 'Event_boss3bottle', 'Event_boss3star',
        'Event_boss4chahuo', 'Event_boss4huan', 'Event_boss4huodan', 'Event_boss4movemoon', 'Event_boss4pressmoon',
        'Event_boss4qufangfire', 'Event_boss4throwmoon', 'Event_boss7_1zidan', 'Event_boss8butterfly',
        'Event_boss9feidao', 'boss7_3bullet']

def plan(cls):
    rows = []
    for dp, dn, fs in os.walk('Assets'):
        for f in fs:
            if not f.endswith('.cs'):
                continue
            q = os.path.join(dp, f)
            s, enc, bom = read(q)
            if s is None:
                continue
            L = s.split('\r\n' if '\r\n' in s else '\n')
            for i, l in enumerate(L):
                if ('GetComponent<' + cls + '>') not in l:
                    continue
                m = re.match(r'\s*(?:var\s+)?([\w\.]+)\s*=[^=]', l)
                if not m:
                    print('  !! not assignment', f, i + 1)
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
                rows.append((q, i, var, last))
    return rows

all_plans = {}
SKIP_PLAN = {'Event_boss7_1zidan', 'Event_boss4movemoon', 'Event_boss4pressmoon'}
for cls in SUBS:
    if cls in SKIP_PLAN:
        continue
    rows = plan(cls)
    all_plans[cls] = rows
    print('%-26s sites=%d' % (cls, len(rows)))
    for q, i, var, last in rows:
        print('     %-28s create@%d -> after %d  (%s)' % (os.path.basename(q), i + 1, last + 1, var))

if DRY:
    sys.exit(0)

# ---- 1) 基类 ----
p = r'Assets\Resources\物体\boss\boss_bullet_paret.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
s = s.replace('class boss_bullet_paret : MonoBehaviour', 'class boss_bullet_paret : UnitScript', 1)
s = s.replace('public virtual void Event_Init_Set()', 'public override void Start_Init()', 1)
s = s.replace('        if (is_inited)' + nl + '            return;' + nl + '        is_inited = true;' + nl, '', 1)
s = re.sub(r'[ \t]*private bool is_inited;' + re.escape(nl) + r'(?:' + re.escape(nl) + r')?', '', s, count=1)
s = s.replace('    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）' + nl, '', 1)
m = re.search(r'[ \t]*protected virtual void Start\(\)[ \t]*\r?\n[ \t]*\{[ \t]*\r?\n[ \t]*Event_Init_Set\(\);[ \t]*\r?\n[ \t]*\}[ \t]*\r?\n', s)
assert m, 'base start block'
s = s[:m.start()] + s[m.end():]
write(p, s, enc, bom)
print('base converted | braces', s.count('{'), s.count('}'))

# ---- 2) 4 个有 Start 的子类 ----
for rel, cls in [(r'Assets\Resources\物体\boss\第2期\克劳恩皮丝(和取访)\Event_boss4movemoon.cs', 'Event_boss4movemoon'),
                 (r'Assets\Resources\物体\boss\第4期\幽幽子\Event_boss8butterfly.cs', 'Event_boss8butterfly'),
                 (r'Assets\Resources\物体\boss\第3期\咲夜\Event_boss9feidao.cs', 'Event_boss9feidao'),
                 (r'Assets\Resources\物体\boss\第4期\骚灵三姐妹\Event_boss7_3bullet.cs', 'boss7_3bullet')]:
    s, enc, bom = read(rel)
    nl = '\r\n' if '\r\n' in s else '\n'
    assert 'protected override void Start()' in s, rel
    s = s.replace('protected override void Start()', 'public override void Start_Init()', 1)
    s = s.replace('base.Start();', 'base.Start_Init();')
    write(rel, s, enc, bom)
    print('sub converted', cls, '| braces', s.count('{'), s.count('}'))

# ---- 3) 创建点 ----
for cls, rows in all_plans.items():
    by = {}
    for q, i, var, last in rows:
        by.setdefault(q, []).append((last, var))
    for q, items in by.items():
        s, enc, bom = read(q)
        nl = '\r\n' if '\r\n' in s else '\n'
        L = s.split(nl)
        for last, var in sorted(items, reverse=True):
            indent = re.match(r'[ \t]*', L[last]).group(0)
            L.insert(last + 1, indent + var + '.Start_Init();')
        write(q, nl.join(L), enc, bom)
print('calls inserted:', sum(len(v) for v in all_plans.values()))

# ---- 4) boss7_1zidan：prefab 内嵌，由 fashe 的 Awake 显式初始化 ----
p = r'Assets\Resources\物体\boss\第4期\骚灵三姐妹\Event_boss7_1fashe.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
if 'zidan.Start_Init();' not in s:
    old = '        sorting_group = all.GetComponent<SortingGroup>();' + nl
    assert s.count(old) == 1
    s = s.replace(old, old + '        if (zidan != null)' + nl + '            zidan.Start_Init();' + nl, 1)
    write(p, s, enc, bom)
    print('fashe: zidan.Start_Init added | braces', s.count('{'), s.count('}'))
print('done')

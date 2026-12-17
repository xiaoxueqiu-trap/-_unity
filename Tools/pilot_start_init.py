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

def convert(q, cls):
    s, enc, bom = read(q)
    nl = '\r\n' if '\r\n' in s else '\n'

    # 1) 基类
    old_decl = re.search(r'class\s+' + cls + r'\s*:\s*MonoBehaviour', s)
    assert old_decl, q
    s = s.replace('class ' + cls + ' : MonoBehaviour', 'class ' + cls + ' : UnitScript', 1)

    # 2) 去掉 is_inited 字段
    s = re.sub(r'[ \t]*private bool is_inited;' + re.escape(nl) + r'(?:' + re.escape(nl) + r')?', '', s, count=1)

    # 3) Event_Init_Set -> Start_Init，去掉 guard
    pat = re.compile(
        r'[ \t]*//创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）' + re.escape(nl) +
        r'[ \t]*public void Event_Init_Set\(\)' + re.escape(nl) +
        r'[ \t]*\{' + re.escape(nl) +
        r'[ \t]*if \(is_inited\)' + re.escape(nl) +
        r'[ \t]*return;' + re.escape(nl) +
        r'[ \t]*is_inited = true;' + re.escape(nl) +
        re.escape(nl) +
        r'[ \t]*')
    assert pat.search(s), q + ' | init block'
    s = pat.sub('    public override void Start_Init()' + nl + '    {' + nl + '        ', s, count=1)

    # 4) 删掉 Start 方法
    pat_start = re.compile(
        re.escape(nl) + r'[ \t]*(?:private |public |protected )?void Start\(\)' + re.escape(nl) +
        r'[ \t]*\{' + re.escape(nl) +
        r'[ \t]*Event_Init_Set\(\);' + re.escape(nl) +
        r'[ \t]*\}' + re.escape(nl))
    assert pat_start.search(s), q + ' | start method'
    s = pat_start.sub(nl, s, count=1)

    write(q, s, enc, bom)
    return s

# ---- 类文件 ----
targets = [(r'Assets\Resources\物体\植物\其他\Event_plant_squash.cs', 'Event_plant_squash'),
           (r'Assets\Resources\物体\僵尸\其他\Event_stuff_throw.cs', 'Event_stuff_throw'),
           (r'Assets\Resources\物体\僵尸\舞王\Event_dirt_zombiemake.cs', 'Event_dirt_zombiemake')]
backup = r'Tools\Pilot_backup'
for q, cls in targets:
    dest = os.path.join(backup, os.path.relpath(q, r'Assets\Resources'))
    os.makedirs(os.path.dirname(dest), exist_ok=True)
    open(dest, 'wb').write(open(q, 'rb').read())
    s = convert(q, cls)
    print('converted', cls, '| braces', s.count('{'), s.count('}'))

# ---- 创建点 ----
def patch_site(q, old, new, count=1):
    s, enc, bom = read(q)
    assert s.count(old) == count, (q, s.count(old))
    s = s.replace(old, new)
    write(q, s, enc, bom)
    print('site patched', os.path.basename(q), 'x', count)

# plantparent: 已有 a.Event_Init_Set(); -> Start_Init
patch_site(r'Assets\Resources\物体\植物\plantparent.cs',
           'a.Event_Init_Set();', 'a.Start_Init();', 3)

# zombie_normal: a.is_color = is_color; 之后
s, enc, bom = read(r'Assets\Resources\物体\僵尸\zombie_normal.cs')
nl = '\r\n' if '\r\n' in s else '\n'
old = '        a.main = obj;' + nl + '        a.is_color = is_color;' + nl
assert s.count(old) == 1
s = s.replace(old, old + '        a.Start_Init();' + nl, 1)
write(r'Assets\Resources\物体\僵尸\zombie_normal.cs', s, enc, bom)
print('site patched zombie_normal x1')

# Event_wuwang: a.is_imitate = imitate;
s, enc, bom = read(r'Assets\Resources\物体\僵尸\舞王\Event_wuwang.cs')
nl = '\r\n' if '\r\n' in s else '\n'
old = '                                    a.is_imitate = imitate;' + nl
assert s.count(old) == 1
s = s.replace(old, old + '                                    a.Start_Init();' + nl, 1)
write(r'Assets\Resources\物体\僵尸\舞王\Event_wuwang.cs', s, enc, bom)
print('site patched Event_wuwang x1')

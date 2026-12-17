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
    assert ('class ' + cls + ' : MonoBehaviour') in s, (q, 'decl')
    s = s.replace('class ' + cls + ' : MonoBehaviour', 'class ' + cls + ' : UnitScript', 1)
    s = re.sub(r'[ \t]*private bool is_inited;' + re.escape(nl) + r'(?:' + re.escape(nl) + r')?', '', s, count=1)
    pat = re.compile(
        r'[ \t]*//创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）' + re.escape(nl) +
        r'[ \t]*public void Event_Init_Set\(\)' + re.escape(nl) +
        r'[ \t]*\{' + re.escape(nl) +
        r'[ \t]*if \(is_inited\)' + re.escape(nl) +
        r'[ \t]*return;' + re.escape(nl) +
        r'[ \t]*is_inited = true;' + re.escape(nl) +
        re.escape(nl) +
        r'[ \t]*')
    assert pat.search(s), (q, 'init')
    s = pat.sub('    public override void Start_Init()' + nl + '    {' + nl + '        ', s, count=1)
    pat_start = re.compile(
        re.escape(nl) + r'[ \t]*(?:private |public |protected )?void Start\(\)' + re.escape(nl) +
        r'[ \t]*\{' + re.escape(nl) +
        r'[ \t]*Event_Init_Set\(\);' + re.escape(nl) +
        r'[ \t]*\}' + re.escape(nl))
    assert pat_start.search(s), (q, 'start')
    s = pat_start.sub(nl, s, count=1)
    write(q, s, enc, bom)
    print('converted', cls, '| braces', s.count('{'), s.count('}'))

# ===== 类文件 =====
convert(r'Assets\Resources\物体\boss\第3期\咲夜\Event_boss9shiting.cs', 'Event_boss9shiting')
convert(r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10hongmeiling.cs', 'Event_boss10hongmeiling')
convert(r'Assets\Resources\物体\卡片\Event_cardchoose.cs', 'Event_cardchoose')

# ===== 创建点 =====
def patch(p, pairs):
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    for old, new in pairs:
        cnt = s.count(old)
        assert cnt == 1, (p, old[:40], cnt)
        s = s.replace(old, new, 1)
    write(p, s, enc, bom)
    print('patched', os.path.basename(p), '| braces', s.count('{'), s.count('}'))

# boss9: a2 + 裸创建
patch(r'Assets\Resources\物体\boss\第3期\咲夜\Event_boss9.cs', [
    ('                a2.style = 1;' + '\r\n',
     '                a2.style = 1;' + '\r\n' + '                a2.Start_Init();' + '\r\n'),
    ('                global.instance_create(obj_shiting, global.main_camera_pos + new Vector3(5.5f,0,10), Quaternion.identity, "layer_boss", 10);' + '\r\n',
     '                var a3 = global.instance_create(obj_shiting, global.main_camera_pos + new Vector3(5.5f,0,10), Quaternion.identity, "layer_boss", 10).GetComponent<Event_boss9shiting>();' + '\r\n' +
     '                a3.Start_Init();' + '\r\n'),
])

# boss10hongmeiling: 三个 case
patch(r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10.cs', [
    ('                                        a._animation = "普攻";' + '\r\n',
     '                                        a._animation = "普攻";' + '\r\n' + '                                        a.Start_Init();' + '\r\n'),
    ('                                        a._animation = "气功";' + '\r\n',
     '                                        a._animation = "气功";' + '\r\n' + '                                        a.Start_Init();' + '\r\n'),
    ('                                        a._animation = "踩";' + '\r\n',
     '                                        a._animation = "踩";' + '\r\n' + '                                        a.Start_Init();' + '\r\n'),
])

# card: 两处，都在 global.choose_nownum += 1; 之后（外层缩进 12）
for p, varname in [(r'Assets\Resources\物体\卡片\Event_card.cs', 'c'),
                   (r'Assets\Resources\物体\卡片\Event_zombie_card.cs', 'c')]:
    patch(p, [
        ('            global.choose_nownum += 1;' + '\r\n',
         '            global.choose_nownum += 1;' + '\r\n' + '            c.Start_Init();' + '\r\n'),
    ])
print('done')

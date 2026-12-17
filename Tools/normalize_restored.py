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

def convert_c(q, cls):
    """Event_Init_Set + Start + guard -> UnitScript + On_Start_Init"""
    s, enc, bom = read(q)
    nl = '\r\n' if '\r\n' in s else '\n'
    if ('class ' + cls + ' : MonoBehaviour') in s:
        s = s.replace('class ' + cls + ' : MonoBehaviour', 'class ' + cls + ' : UnitScript', 1)
    s = s.replace('public virtual void Event_Init_Set()', 'public override void On_Start_Init()', 1)
    s = s.replace('public void Event_Init_Set()', 'public override void On_Start_Init()', 1)
    s = s.replace('        if (is_inited)' + nl + '            return;' + nl + '        is_inited = true;' + nl, '', 1)
    s = re.sub(r'[ \t]*private bool is_inited;' + re.escape(nl) + r'(?:' + re.escape(nl) + r')?', '', s, count=1)
    s = s.replace('    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）' + nl, '', 1)
    # 去掉 Start 包装
    s = re.sub(r'[ \t]*(?:private |public |protected )?void Start\(\)[ \t]*\r?\n[ \t]*\{[ \t]*\r?\n[ \t]*Event_Init_Set\(\);[ \t]*\r?\n[ \t]*\}[ \t]*\r?\n', '', s, count=1)
    write(q, s, enc, bom)
    return s

def convert_plain(q, cls):
    """普通 Start() -> On_Start_Init, 基类 MonoBehaviour -> UnitScript"""
    s, enc, bom = read(q)
    if ('class ' + cls + ' : MonoBehaviour') in s:
        s = s.replace('class ' + cls + ' : MonoBehaviour', 'class ' + cls + ' : UnitScript', 1)
    m = re.search(r'(?:private |public |protected )?void Start\s*\(\)', s)
    assert m, q
    s = s[:m.start()] + 'protected override void On_Start_Init()' + s[m.end():]
    write(q, s, enc, bom)
    return s

def convert_override(q, cls):
    """protected override void Start() -> On_Start_Init（子类，基类已是 UnitScript）"""
    s, enc, bom = read(q)
    assert 'protected override void Start()' in s, q
    s = s.replace('protected override void Start()', 'protected override void On_Start_Init()')
    s = s.replace('base.Start();', 'base.On_Start_Init();')
    write(q, s, enc, bom)
    return s

R = r'Assets\Resources'
tasks = [
    ('c', r'物体\boss\boss_bullet_paret.cs', 'boss_bullet_paret'),
    ('c', r'物体\boss\第3期\咲夜\Event_boss9shiting.cs', 'Event_boss9shiting'),
    ('c', r'物体\boss\第3期\芙兰\Event_boss10hongmeiling.cs', 'Event_boss10hongmeiling'),
    ('c', r'物体\僵尸\其他\Event_stuff_throw.cs', 'Event_stuff_throw'),
    ('c', r'物体\僵尸\其他\灰烬\Event_zombieboom.cs', 'Event_zombieboom'),
    ('c', r'物体\僵尸\舞王\Event_dirt_zombiemake.cs', 'Event_dirt_zombiemake'),
    ('c', r'物体\卡片\cardfightparent.cs', 'cardfightparent'),
    ('c', r'物体\植物\其他\Event_plant_squash.cs', 'Event_plant_squash'),
    ('o', r'物体\boss\第2期\克劳恩皮丝(和取访)\Event_boss4movemoon.cs', 'Event_boss4movemoon'),
    ('o', r'物体\boss\第3期\咲夜\Event_boss9feidao.cs', 'Event_boss9feidao'),
    ('o', r'物体\boss\第4期\幽幽子\Event_boss8butterfly.cs', 'Event_boss8butterfly'),
    ('o', r'物体\boss\第4期\骚灵三姐妹\Event_boss7_3bullet.cs', 'boss7_3bullet'),
    ('p', r'物体\场景物体\Event_scene_background_change.cs', 'Event_scene_background_change'),
    ('p', r'物体\场景物体\Event_scene_windowsblack_change.cs', 'Event_scene_windowsblack_change'),
    ('p', r'物体\场景物体\obj_scene_plant_create.cs', 'obj_scene_plant_create'),
    ('p', r'物体\场景物体\obj_scene_zombie_create.cs', 'obj_scene_zombie_create'),
    ('p', r'物体\控制\Event_background_controller.cs', 'Event_background_controller'),
    ('p', r'物体\控制\Event_controller.cs', 'Event_controller'),
    ('p', r'物体\菜单\AudioSpectrumSidebars.cs', 'AudioSpectrumSidebars'),
    ('p', r'物体\菜单\pause_menu.cs', 'pause_menu'),
    ('p', r'物体\菜单\TooltipBox.cs', 'TooltipBox'),
]

for kind, rel, cls in tasks:
    q = os.path.join(R, rel)
    if kind == 'c':
        s = convert_c(q, cls)
    elif kind == 'o':
        s = convert_override(q, cls)
    else:
        s = convert_plain(q, cls)
    print('%-28s kind=%s braces=%d/%d' % (cls, kind, s.count('{'), s.count('}')))

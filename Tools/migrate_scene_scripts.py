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

targets = [
    r'Assets\Resources\物体\场景物体\Event_scene_background_change.cs',
    r'Assets\Resources\物体\场景物体\Event_scene_boss_create.cs',
    r'Assets\Resources\物体\场景物体\Event_scene_windowsblack_change.cs',
    r'Assets\Resources\物体\场景物体\obj_scene_plant_create.cs',
    r'Assets\Resources\物体\场景物体\obj_scene_zombie_create.cs',
    r'Assets\Resources\物体\控制\Event_background_controller.cs',
    r'Assets\Resources\物体\控制\Event_controller.cs',
    r'Assets\Resources\物体\菜单\AudioSpectrumSidebars.cs',
    r'Assets\Resources\物体\菜单\TooltipBox.cs',
    r'Assets\Resources\物体\菜单\pause_menu.cs',
]

for q in targets:
    if not os.path.exists(q):
        print('MISSING', q)
        continue
    s, enc, bom = read(q)
    cls = re.search(r'class\s+(\w+)\s*:\s*MonoBehaviour', s)
    if not cls:
        print('!! no MonoBehaviour decl', q)
        continue
    name = cls.group(1)
    s2 = s.replace('class ' + name + ' : MonoBehaviour', 'class ' + name + ' : UnitScript', 1)
    m = re.search(r'(?:private |public |protected )?void Start\s*\(\)', s2)
    if not m:
        print('!! no Start', q)
        continue
    s2 = s2[:m.start()] + 'protected override void On_Start_Init()' + s2[m.end():]
    if 'base.Start()' in s2:
        print('!! base.Start present', q)
    if s2.count('{') != s2.count('}'):
        print('!! brace mismatch', q)
        continue
    if not DRY:
        write(q, s2, enc, bom)
    print('%-40s -> UnitScript + On_Start_Init | braces %d/%d' % (name, s2.count('{'), s2.count('}')))

# Event_terrain 保持原样（它的 Awake 依赖 global，不能改执行顺序）

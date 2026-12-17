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

def find(name):
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if name in fs:
            return os.path.join(dp, name)
    return None

def convert_c(q, cls, has_base_init=False):
    s, enc, bom = read(q)
    nl = '\r\n' if '\r\n' in s else '\n'
    if ('class ' + cls + ' : MonoBehaviour') in s:
        s = s.replace('class ' + cls + ' : MonoBehaviour', 'class ' + cls + ' : UnitScript', 1)
    s = s.replace('public virtual void Event_Init_Set()', 'public override void On_Start_Init()', 1)
    s = s.replace('public void Event_Init_Set()', 'public override void On_Start_Init()', 1)
    s = s.replace('        if (is_inited)' + nl + '            return;' + nl + '        is_inited = true;' + nl, '', 1)
    s = re.sub(r'[ \t]*private bool is_inited;' + re.escape(nl) + r'(?:' + re.escape(nl) + r')?', '', s, count=1)
    s = s.replace('    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）' + nl, '', 1)
    s = re.sub(r'[ \t]*(?:private |public |protected )?void Start\(\)[ \t]*\r?\n[ \t]*\{[ \t]*\r?\n[ \t]*Event_Init_Set\(\);[ \t]*\r?\n[ \t]*\}[ \t]*\r?\n', '', s, count=1)
    assert s.count('{') == s.count('}'), q
    write(q, s, enc, bom)
    print('converted', cls)

for cls, fname in [('Event_boss7_2changdi', 'Event_boss7_2changdi.cs'),
                   ('boss10_leimi_qiang', 'Event_boss10_leimi_qiang.cs'),
                   ('Event_tombstone', 'Event_tombstone.cs'),
                   ('Event_zombiestart_idle', 'Event_zombiestart_idle.cs'),
                   ('Event_fog', 'Event_fog.cs')]:
    convert_c(find(fname), cls)

# obstancleparent 基类
p = find('obstancleparent.cs')
s, enc, bom = read(p)
assert 'class obstancleparent : MonoBehaviour' in s
s = s.replace('class obstancleparent : MonoBehaviour', 'class obstancleparent : UnitScript', 1)
assert s.count('{') == s.count('}')
write(p, s, enc, bom)
print('obstancleparent -> UnitScript')

# --- 创建点 ---
def patch(name, old, new):
    p = find(name)
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    old = old.replace('NL', nl)
    new = new.replace('NL', nl)
    assert s.count(old) == 1, (name, old[:50].replace(nl, '|'), s.count(old))
    s = s.replace(old, new, 1)
    assert s.count('{') == s.count('}')
    write(p, s, enc, bom)
    print('patched', name)

patch('Event_controller.cs',
      '                            tombstone.pos = new Vector2Int(pos2.x, pos2.y);' + 'NL',
      '                            tombstone.pos = new Vector2Int(pos2.x, pos2.y);' + 'NL' +
      '                            tombstone.Start_Init();' + 'NL')

patch('Event_terrain.cs',
      '                Instantiate(zombiestartidle, pos, Quaternion.identity).GetComponent<Event_zombiestart_idle>().zombie_data = zombie;' + 'NL',
      '                var zsi = Instantiate(zombiestartidle, pos, Quaternion.identity).GetComponent<Event_zombiestart_idle>();' + 'NL' +
      '                zsi.zombie_data = zombie;' + 'NL' +
      '                zsi.Start_Init();' + 'NL')

patch('Event_terrain.cs',
      '            global.fog = Instantiate(obj_fog, new Vector3(13.5f, -6, 0), Quaternion.identity).GetComponent<Event_fog>();' + 'NL',
      '            global.fog = Instantiate(obj_fog, new Vector3(13.5f, -6, 0), Quaternion.identity).GetComponent<Event_fog>();' + 'NL' +
      '            global.fog.Start_Init();' + 'NL')

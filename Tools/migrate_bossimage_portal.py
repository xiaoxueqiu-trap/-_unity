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
        if name + '.cs' in fs:
            return os.path.join(dp, name + '.cs')
    return None

def to_unit(cls):
    p = find(cls)
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    m = re.search(r'class ' + cls + r' : MonoBehaviour', s)
    assert m, cls + ' base'
    s = s.replace(m.group(0), 'class ' + cls + ' : UnitScript', 1)
    s = s.replace('public void Event_Init_Set()', 'protected override void On_Start_Init()', 1)
    s = re.sub(r'[ \t]*if \(is_inited\)\r?\n[ \t]*return;\r?\n[ \t]*is_inited = true;\r?\n\r?\n?', '', s, count=1)
    s = re.sub(r'[ \t]*private bool is_inited;\r?\n(\r?\n)?', '', s, count=1)
    s = re.sub(r'[ \t]*//创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）\r?\n', '', s)
    s = re.sub(r'[ \t]*void Start\(\)[ \t]*\r?\n[ \t]*\{[ \t]*\r?\n[ \t]*Event_Init_Set\(\);[ \t]*\r?\n[ \t]*\}[ \t]*\r?\n', '', s, count=1)
    assert s.count('{') == s.count('}'), cls
    write(p, s, enc, bom)
    print(cls, '-> UnitScript')

to_unit('Event_boss_image')
to_unit('Event_portal')

# 创建点补 Start_Init
def patch(name, old, new):
    p = find(name)
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    old = old.replace('NL', nl)
    new = new.replace('NL', nl)
    c = s.count(old)
    assert c >= 1, (name, old[:50].replace(nl, '|'), c)
    s = s.replace(old, new)
    assert s.count('{') == s.count('}')
    write(p, s, enc, bom)
    print('patched', name, 'x', c)

patch('bossparent', 'boss_picture_obj.GetComponent<Event_boss_image>().is_right = false;' + 'NL',
      'boss_picture_obj.GetComponent<Event_boss_image>().is_right = false;' + 'NL' +
      'boss_picture_obj.GetComponent<Event_boss_image>().Start_Init();' + 'NL')

patch('Event_boss4qufang', 'boss_picture_obj.GetComponent<Event_boss_image>().is_right = false;' + 'NL',
      'boss_picture_obj.GetComponent<Event_boss_image>().is_right = false;' + 'NL' +
      'boss_picture_obj.GetComponent<Event_boss_image>().Start_Init();' + 'NL')

patch('Event_boss4qufang', 'item.GetComponent<Event_boss_image>().is_right = false;' + 'NL',
      'item.GetComponent<Event_boss_image>().is_right = false;' + 'NL' +
      'item.GetComponent<Event_boss_image>().Start_Init();' + 'NL')

patch('Event_portal_create', 'a.portal_style = style;' + 'NL' + 'b.portal_style = style;' + 'NL',
      'a.portal_style = style;' + 'NL' + 'b.portal_style = style;' + 'NL' +
      'a.Start_Init();' + 'NL' + 'b.Start_Init();' + 'NL')

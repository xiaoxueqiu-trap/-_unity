import os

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

# ---- Event_boss7_2 ----
p = find('Event_boss7_2.cs')
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = (
    '                var co = global.instance_create_t<Event_boss7_2changdi>(obj_boss7changdi, global.background.transform.position + new Vector3(6.21f, -3.17f), Quaternion.identity, "layer_background", 2, global.background, item =>' + nl +
    '                {' + nl +
    '                });' + nl +
    '                var ani = a.GetComponent<Animator>();' + nl +
    '                var style = UnityEngine.Random.Range(0, 2); ;' + nl +
    '                co.style = style;' + nl)
new = (
    '                var style = UnityEngine.Random.Range(0, 2);' + nl +
    '                var co = global.instance_create_t<Event_boss7_2changdi>(obj_boss7changdi, global.background.transform.position + new Vector3(6.21f, -3.17f), Quaternion.identity, "layer_background", 2, item =>' + nl +
    '                {' + nl +
    '                    item.style = style;' + nl +
    '                }, global.background);' + nl +
    '                var ani = co.GetComponent<Animator>();' + nl)
assert s.count(old) == 1, 'boss7_2 block'
s = s.replace(old, new, 1)
assert s.count('{') == s.count('}')
write(p, s, enc, bom)
print('Event_boss7_2 fixed')

# ---- Event_fight_start ----
p = find('Event_fight_start.cs')
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = ('            global.instance_create(obj_fightcontrol, global.main_camera_pos + new Vector3(4, -3, 10), Quaternion.identity, "layer_ui", 0).GetComponent<Event_fightcontrol>();' + nl)
new = ('            var a = global.instance_create(obj_fightcontrol, global.main_camera_pos + new Vector3(4, -3, 10), Quaternion.identity, "layer_ui", 0).GetComponent<Event_fightcontrol>();' + nl +
       '            a.Start_Init();' + nl)
assert s.count(old) == 1, 'fight_start'
s = s.replace(old, new, 1)
assert s.count('{') == s.count('}')
write(p, s, enc, bom)
print('Event_fight_start fixed')

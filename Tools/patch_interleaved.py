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

def patch(name, pairs):
    p = find(name)
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    for old, new in pairs:
        old = old.replace('NL', nl)
        new = new.replace('NL', nl)
        assert s.count(old) == 1, (name, old[:60].replace(nl, '|'), s.count(old))
        s = s.replace(old, new, 1)
    assert s.count('{') == s.count('}'), name
    write(p, s, enc, bom)
    print('patched', name)

# Event_boss1 两处传送
patch('Event_boss1.cs', [
    ('                        var a = global.instance_create(obj_boss1chuansong, main_pos, Quaternion.identity, "layer_boss", 10).GetComponent<Event_boss1_chuansong>();' + 'NL' +
     '                        GameWorld.Instance.sound_play(mirror);' + 'NL' +
     '                        a.boss1 = this;' + 'NL' +
     '                        a.des_pos = self_transform.position;' + 'NL' +
     '                        a.is_zhenchuan = false;' + 'NL' +
     '                        a.Start_Init();' + 'NL',
     '                        global.instance_create_t<Event_boss1_chuansong>(obj_boss1chuansong, main_pos, Quaternion.identity, "layer_boss", 10, item =>' + 'NL' +
     '                        {' + 'NL' +
     '                            item.boss1 = this;' + 'NL' +
     '                            item.des_pos = self_transform.position;' + 'NL' +
     '                            item.is_zhenchuan = false;' + 'NL' +
     '                        });' + 'NL' +
     '                        GameWorld.Instance.sound_play(mirror);' + 'NL'),
    ('                        var a = global.instance_create(obj_boss1chuansong, main_pos, Quaternion.identity, "layer_boss", 10).GetComponent<Event_boss1_chuansong>();' + 'NL' +
     '                        GameWorld.Instance.sound_play(mirror);' + 'NL' +
     '                        a.boss1 = this;' + 'NL' +
     '                        a.des_pos = pos_list[0];' + 'NL' +
     '                        a.is_zhenchuan = true;' + 'NL' +
     '                        a.Start_Init();' + 'NL',
     '                        global.instance_create_t<Event_boss1_chuansong>(obj_boss1chuansong, main_pos, Quaternion.identity, "layer_boss", 10, item =>' + 'NL' +
     '                        {' + 'NL' +
     '                            item.boss1 = this;' + 'NL' +
     '                            item.des_pos = pos_list[0];' + 'NL' +
     '                            item.is_zhenchuan = true;' + 'NL' +
     '                        });' + 'NL' +
     '                        GameWorld.Instance.sound_play(mirror);' + 'NL'),
])

# Event_boss10 星弹
patch('Event_boss10.cs', [
    ('                                    if (a == null)' + 'NL' +
     '                                        continue;' + 'NL' +
     '                                    a.goal_pos = goal;' + 'NL' +
     '                                    a.real_pos = pos[i];' + 'NL' +
     '                                    a.change_pos_speed = 5f;' + 'NL' +
     '                                    a.style = 0;' + 'NL' +
     '                                    a.is_zhaohuan = true;' + 'NL' +
     '                                    a.Start_Init();' + 'NL',
     '                                    if (a == null)' + 'NL' +
     '                                        continue;' + 'NL'),
    ('                                    var a = global.instance_create(obj_boss3star, spawn_pos, Quaternion.identity, "layer_boss", 0).GetComponent<Event_boss10star>();' + 'NL',
     '                                    var a = global.instance_create_t<Event_boss10star>(obj_boss3star, spawn_pos, Quaternion.identity, "layer_boss", 0, item =>' + 'NL' +
     '                                    {' + 'NL' +
     '                                        item.goal_pos = goal;' + 'NL' +
     '                                        item.real_pos = pos[i];' + 'NL' +
     '                                        item.change_pos_speed = 5f;' + 'NL' +
     '                                        item.style = 0;' + 'NL' +
     '                                        item.is_zhaohuan = true;' + 'NL' +
     '                                    });' + 'NL'),
])

# Event_fightcontrol 旗帜
patch('Event_fightcontrol.cs', [
    ('                    var f = global.instance_create(findflag.gameObject, transform.position + new UnityEngine.Vector3(-1.4f / 9f',
     '                    PLACEHOLDER_A'),
], )

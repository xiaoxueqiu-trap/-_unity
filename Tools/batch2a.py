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

def find(n):
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if n in fs:
            return os.path.join(dp, n)
    return None

def repl(name, start, end, lines):
    p = find(name)
    s, enc, bom = read(p)
    crlf = '\r\n' in s
    t = s.replace('\r\n', '\n').replace('\r', '\n')
    b0 = (t.count('{'), t.count('}'))
    L = t.split('\n')
    L[start - 1:end] = lines
    t = '\n'.join(L)
    b1 = (t.count('{'), t.count('}'))
    assert b1[0] - b0[0] == b1[1] - b0[1], (name, b0, b1)
    write(p, t.replace('\n', '\r\n') if crlf else t, enc, bom)
    print('fixed', name, start, end)

# 1) boss_blood_parent:30-43
repl('boss_blood_parent.cs', 30, 43, [
    '        var (boss, _) = global.instance_create<bossparent>(boss_obj, new Vector3(global.main_camera_pos.x + boss_des_pos.x, grass_script.scr_grass(0, boss_des_pos.y).y), Quaternion.identity, item =>',
    '        {',
    '            item.hp = hp;',
    '            item.allhp = hp;',
    '            if (obj_scene_bac.Length > 0)',
    '                item.obj_scene_bac = obj_scene_bac;',
    '            if (obj_scene_window_bla.Length > 0)',
    '                item.obj_scene_windowbla = obj_scene_window_bla;',
    '            if (obj_scene_mus.Length > 0)',
    '                item.obj_scene_mus = obj_scene_mus;',
    '            item.is_two_line = is_two_lines;',
    '        }, o =>',
    '        {',
    '            if (is_fanmian)',
    '                o.transform.localScale = Vector3.Scale(o.transform.localScale, new Vector3(-1, 1, 1));',
    '        });',
])

# 2) Event_boss1_youyouzi:147-158
repl('Event_boss1_youyouzi.cs', 147, 158, [
    '            global.instance_create<Event_boss1hudie>(hudie, pos, Quaternion.identity, item =>',
    '            {',
    '                item.real_pos = pos_list[0];',
    '                item.goal_pos = pos_list[0] + terrain;',
    '                item.change_pos_time_ = 0.5f;',
    '                item.is_sound = i == 1;',
    '                item.style = 0;',
    '            }, o => { global.sorting_set(o, "layer_boss", -1); });',
])

# 3) Event_boss4qufang:413-425
repl('Event_boss4qufang.cs', 413, 425, [
    '                        global.instance_create<Event_boss4huan>(obj_boss5huan, clone_spr[i].transform.position + new Vector3(0, 0.3f), Quaternion.identity, item =>',
    '                        {',
    '                            item.goal_pos = main.transform.position + new Vector3(0, 0.3f);',
    '                            item.change_pos_speed = 20f;',
    '                            if (is_sanyueliang)',
    '                                item.style = 0;',
    '                            else',
    '                                item._style = style == 2 ? 1 : style;',
    '                            if (i == 0)',
    '                                item.boss5 = this;',
    '                            item.main = main;',
    '                        }, o => { global.sorting_set(o, "layer_boss", 0); });',
])

# 4) Event_boss4qufang:456
repl('Event_boss4qufang.cs', 456, 456, [
    '        global.instance_create<Event_boss_image>(obj_boss_image, new Vector2(global.main_camera_pos.x - 5, transform.position.y), Quaternion.identity, null);',
])

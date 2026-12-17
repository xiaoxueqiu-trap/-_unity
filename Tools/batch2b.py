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

# 1) Event_boss10_leimi:99  去掉未使用的 var
repl('Event_boss10_leimi.cs', 99, 99, [
    '                global.instance_create<boss10_leimi_qiang>(obj_boss10_leimi_qiang, transform.position, Quaternion.identity, null);',
])

# 2) Event_boss7_2:85-93
repl('Event_boss7_2.cs', 85, 93, [
    '                    global.instance_create<Event_boss7_2changdi>(obj_boss7changdi, global.background.transform.position + new Vector3(6.21f, -3.17f), Quaternion.identity,',
    '                        item => { item.style = style; },',
    '                        o =>',
    '                        {',
    '                            o.transform.SetParent(global.background);',
    '                            global.sorting_set(o, "layer_background", 2);',
    '                            var ani = o.GetComponent<Animator>();',
    '                            if (style == 0)',
    '                                ani.Play("特效1");',
    '                            else',
    '                                ani.Play("特效2");',
    '                        });',
])

# 3) Event_binche:401-410
repl('Event_binche.cs', 401, 410, [
    '        global.instance_create<UnitScript>(obj_zaboni_ice, new Vector3(0, dy), Quaternion.identity, null, o =>',
    '        {',
    '            var component2 = o.transform.Find("collider").GetComponent<Event_zaboni_ice_mask>();',
    '            component2.binche.Add(this);',
    '            component2.layer_num = layer_num;',
    '            zaboni_ice = component2;',
    '            component2.org_dy = dy;',
    '            component2.ice.transform.position = new Vector3(x1, dy) + global.terrian_set(new Vector3(x1, 0), true);',
    '            component2.right_ice.transform.position = new Vector3(x2, dy) + global.terrian_set(new Vector3(x2, 0), true);',
    '            component2.self_transform.position = new Vector3(xcenter, dy);',
    '        });',
])

# 4) Event_kuanggong:192-203
repl('Event_kuanggong.cs', 192, 203, [
    '                global.instance_create<Event_zombieboom>(zombie_prefab_use.obj_zombieboom, view_pos + pos, Quaternion.identity, item =>',
    '                {',
    '                    item.transform.localScale = main_child.lossyScale * 0.5f;',
    '                    item.zhanwei_select = zhanwei_select;',
    '                    item.zhanwei_id = zhanwei_id;',
    '                    item.anim_name = die_sprite_rank == 1 ? "矿工2" : "矿工";',
    '                    item.draw_event(is_mask || is_water, view_pos.y - mask_depth);',
    '                }, o => { global.sorting_set(o, layer_id, zhanwei_nowid); });',
])

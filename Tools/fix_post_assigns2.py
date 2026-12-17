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

def repl_block(fname, start, end, lines):
    p = find(fname)
    s, enc, bom = read(p)
    crlf = '\r\n' in s
    cr = ('\r' in s and '\n' not in s)
    t = s.replace('\r\n', '\n').replace('\r', '\n')
    L = t.split('\n')
    L[start - 1:end] = lines
    t = '\n'.join(L)
    assert t.count('{') == t.count('}'), (fname, t.count('{'), t.count('}'))
    out = t.replace('\n', '\r\n') if crlf else (t.replace('\n', '\r') if cr else t)
    write(p, out, enc, bom)
    print('fixed', fname, start, end)

repl_block('Event_wuwang.cs', 270, 277, [
    '                                    global.instance_create<Event_dirt_zombiemake>(obj_dirt_zombiemake, transform.position + Vector3.Scale(pos[i],new Vector3(1.5f * global.grass_dx,-global.grass_dy)), Quaternion.identity, item =>',
    '                                    {',
    '                                        item.dirt_time = dirt_time;',
    '                                        item.zombie_data = zombie_data;',
    '                                        item.number = i;',
    '                                        item.wuwang = this;',
    '                                        item.is_plant = is_plant;',
    '                                        item.is_imitate = imitate;',
    '                                    });',
])

repl_block('Event_controller.cs', 120, 122, [
    '                            var tombstone = global.instance_create<Event_tombstone>(obj_tombstone, pos[i], Quaternion.identity,',
    '                                item => { item.pos = new Vector2Int(pos2.x, pos2.y); }).return_t;',
])

repl_block('Event_plantwillset.cs', 755, 759, [
    '            var b = global.instance_create<Event_mofangzhe>(global.imitate_plant, real_pos, Quaternion.identity, item =>',
    '            {',
    '                item.carddata = card_data;',
    '                item.use_sleep = use_sleep;',
    '                item.is_sleep = is_sleep;',
    '            }).return_t;',
])

repl_block('Event_conveyorbelt.cs', 143, 150, [
    '        var a = global.instance_create<Event_cardfight_conveyor_belt>(obj_cardfight_conveyor_belt, transform.position + new Vector3(0.075f + 0.5f * 10f, -0.09f), Quaternion.identity,',
    '            item =>',
    '            {',
    '                Cardfight_Conveyor_Belts.Add(item);',
    '                item.main = this;',
    '                item.serial_choose_num = global.choose_nownum;',
    '                item.card_data = data;',
    '            },',
    '            o => SetupChildrenRenderers(o.transform)).return_t;',
    '        global.choose_nownum += 1;',
])

repl_block('Event_mofangzhe.cs', 128, 135, [
    '                    var a = global.instance_create<plantparent>(plant_self_obj, transform.position, Quaternion.identity, item =>',
    '                    {',
    '                        item.plant_self_card = carddata.图案;',
    '                        item.plant_self_obj = carddata.对应实例;',
    '                        item.carddata = carddata;',
    '                        item.imitate = true;',
    '                        if (use_sleep)',
    '                            item.set_sleep(is_sleep);',
    '                    }).return_t;',
])

repl_block('p_and_z_script.cs', 552, 554, [
    '            var b = global.instance_create<Event_mofangzhe>(global.imitate_plant, pos, Quaternion.identity,',
    '                item => { item.carddata = card_data; }).return_t;',
])

repl_block('p_and_z_script.cs', 559, 563, [
    '            a = global.instance_create<plantparent>(card_data.对应实例, pos, Quaternion.identity, item =>',
    '            {',
    '                item.plant_self_card = card_data.图案;',
    '                item.plant_self_obj = card_data.对应实例;',
    '                item.carddata = card_data;',
    '            }).return_t;',
])

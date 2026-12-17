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

repl('daoying.cs', 21, 22, [
    '        global.instance_create<UnitScript>(skeletonRenderTexture.quad, transform.position, Quaternion.identity, null,',
    '            o => { o.transform.SetParent(transform.parent, false); });',
])

repl('manager.cs', 15, 16, [
    '            global.instance_create<UnitScript>(New_Prefab, new Vector3(4.11f, -3.28f), Quaternion.identity, null,',
    '                o => { o.transform.SetParent(transform.parent, false); });',
])

repl('Event_boss10.cs', 172, 175, [
    '                            global.instance_create<UnitScript>(obj_boss10guang, global.main_camera_pos + new Vector3(5.5f, 0, 10), Quaternion.identity, null, o =>',
    '                            {',
    '                                if (obj_scene_bac.Length > 0)',
    '                                    o.GetComponent<Event_boss10guang>().dis_scene = obj_scene_bac[0];',
    '                            });',
])

repl('Event_boss2.cs', 214, 223, [
    '                global.instance_create<UnitScript>(obj_boss2jiuziqie, new Vector3(camera_min_pos.x, pos.y), Quaternion.identity);',
    '                pos = grass_script.scr_grass(0, global.本关行数 - 1);',
    '                global.instance_create<UnitScript>(obj_boss2jiuziqie, new Vector3(camera_max_pos.x, pos.y), Quaternion.identity, null,',
    '                    o => { o.GetComponent<Event_boss2_shizizhan>().speed = new Vector3(-20, 0); });',
    '                pos = grass_script.scr_grass(3, 0);',
    '                global.instance_create<UnitScript>(obj_boss2jiuziqie, new Vector3(pos.x, camera_min_pos.y), Quaternion.identity, null,',
    '                    o => { o.GetComponent<Event_boss2_shizizhan>().speed = new Vector3(0, -20); });',
    '                pos = grass_script.scr_grass(7, 0);',
    '                global.instance_create<UnitScript>(obj_boss2jiuziqie, new Vector3(pos.x, camera_max_pos.y), Quaternion.identity, null,',
    '                    o => { o.GetComponent<Event_boss2_shizizhan>().speed = new Vector3(0, 20); });',
])

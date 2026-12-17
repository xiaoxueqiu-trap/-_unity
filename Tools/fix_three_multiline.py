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

def replace_lines(fname, start, end, newlines):
    p = find(fname)
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    L = s.split(nl)
    L[start - 1:end] = [x.replace('NL', nl) for x in newlines]
    s2 = nl.join(L)
    assert s2.count('{') == s2.count('}'), fname
    write(p, s2, enc, bom)
    print('patched', fname)

replace_lines('Event_boss10blood.cs', 156, 158, [
    '                                    white = global.instance_create<UnitScript>(白屏, global.main_camera_pos + new Vector3(-5.5f, 3f, 2),',
    '                                        Quaternion.identity, null, o => global.sorting_set(o, "layer_win", 0)).return_obj',
    '                                        .GetComponent<Event_whitescreen>();',
])

replace_lines('Event_terrain.cs', 236, 238, [
    '                                        var part = global.instance_create<UnitScript>(global.obj_partical, a.view_pos, Quaternion.identity,',
    '                                            null, o => global.sorting_set(o, str, 0)).return_obj',
    '                                            .GetComponent<Event_partical>();',
])

replace_lines('Event_lawncarcreate.cs', 58, 60, [
    '                    var obj = global.instance_create<UnitScript>(obj_lawncar, transform.position, Quaternion.identity,',
    '                        null, o => global.sorting_set(o, "layer_shadow", 0)).return_obj',
    '                        .transform.GetChild(0).GetChild(0).GetComponent<SortingGroup>();',
])

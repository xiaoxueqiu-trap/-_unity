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

repl('Event_boss7_1zidan.cs', 80, 84, [
    '        global.instance_create<Event_partical>(obj_texiao, goal_pos + global.terrian_set(goal_pos), Quaternion.identity,',
    '            item => { item.Play("击中"); },',
    '            o => { global.sorting_set(o, "layer_partical", 0); });',
])

repl('Event_boss7_3bullet.cs', 35, 39, [
    '            global.instance_create<Event_partical>(obj_texiao, real_pos, Quaternion.identity,',
    '                item => { item.Play("击中扩散"); },',
    '                o => { global.sorting_set(o, "layer_partical", 0); });',
])

repl('Event_terrain.cs', 235, 238, [
    '                                        global.instance_create<Event_partical>(global.obj_partical, a.view_pos, Quaternion.identity,',
    '                                            item => { item.Play("水花"); },',
    '                                            o => { global.sorting_set(o, str, 0); o.transform.localScale = Vector3.one * 0.6f; });',
])

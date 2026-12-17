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
    out = t.replace('\n', '\r\n') if crlf else t
    write(p, out, enc, bom)
    print('fixed', name)

repl('bossparent.cs', 467, 469, [
    '       global.instance_create<UnitScript>(boss_prefab.obj_spark_obj, transform.position, Quaternion.identity, null, o =>',
    '       {',
    '           var a = o.GetComponent<Event_boss_spark>();',
    '           a.tmp.text = spark_str;',
    '           a.set_pos(shang, you);',
    '       });',
])

repl('Event_boss4qufang.cs', 475, 478, [
    '        global.instance_create<UnitScript>(obj_shuiliu_line, Vector3.zero, Quaternion.identity, null, o =>',
    '        {',
    '            var a = o.GetComponent<Event_boss4shuizhu_line>();',
    '            a.pos = new Vector2Int(_x, chuchang_pos[skill_rank].y);',
    '            a.fangxiang = chuchang_pos[skill_rank].x;',
    '        });',
    '        skill_rank++;',
])

repl('Event_boss4qufang.cs', 482, 484, [
    '        global.instance_create<UnitScript>(obj_spark_obj, transform.position, Quaternion.identity, null, o =>',
    '        {',
    '            var a = o.GetComponent<Event_boss_spark>();',
    '            a.tmp.text = spark_str;',
    '            a.set_pos(shang, you);',
    '        });',
])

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

repl('bossparent.cs', 478, 480, [
    '            global.instance_create<UnitScript>(boss_prefab.obj_afterimage, main.position, Quaternion.identity, null, o =>',
    '            {',
    '                global.sorting_set(o, "layer_boss", -1);',
    '                o.GetComponent<SpriteRenderer>().sprite = spriteRenderer.sprite;',
    '                o.transform.localScale = main.localScale;',
    '            });',
])

repl('Event_boss4.cs', 716, 718, [
    '                        global.instance_create<UnitScript>(obj_boss4bigfire, transform.position + new Vector3(-1f, 0.3f), Quaternion.identity, null,',
    '                            o => { o.GetComponent<Event_boss4bigfire>().qufang = qufang_obj; });',
    '                        is_make_skill_qufang = true;',
])

repl('Event_boss4qufang.cs', 334, 337, [
    '                                        global.instance_create<UnitScript>(obj_shuizhu, bigfire.transform.position, Quaternion.identity, null, o =>',
    '                                        {',
    '                                            global.sorting_set(o, "layer_boss", 12);',
    '                                            o.transform.GetChild(0).GetComponent<Event_boss4shuiliu>().huomiao = bigfire.gameObject;',
    '                                            o.transform.localScale = Vector3.one * 1.5f;',
    '                                        });',
])

repl('Event_setcar.cs', 22, 24, [
    '            global.instance_create<UnitScript>(obj_lawncarcreate, new Vector3(2f, grassy), Quaternion.identity, null, o =>',
    '            {',
    '                o.transform.GetChild(0).GetChild(0).GetComponent<SpriteRenderer>().sortingLayerName = "layer_fight_line_plant_" + i.ToString();',
    '                o.transform.GetComponent<Event_lawncarcreate>().i = i;',
    '            });',
])

repl('Event_lawncarcreate.cs', 58, 61, [
    '                    global.instance_create<UnitScript>(obj_lawncar, transform.position, Quaternion.identity, null, o =>',
    '                    {',
    '                        global.sorting_set(o, "layer_shadow", 0);',
    '                        var sg = o.transform.GetChild(0).GetChild(0).GetComponent<SortingGroup>();',
    '                        sg.sortingLayerName = "layer_fight_line_boss_" + i.ToString();',
    '                    });',
])

repl('Event_boss5.cs', 124, 134, [
    '                global.instance_create<Event_boss5paopao>(obj_boss5paopao, pos[pop_num], Quaternion.identity, item =>',
    '                {',
    '                    item.style = event_num == 1 ? 1 : 0;',
    '                });',
])

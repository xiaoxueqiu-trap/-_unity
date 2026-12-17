import os

def read(p):
    b = open(p, 'rb').read()
    bom = b[:3] == b'\xef\xbb\xbf'
    try:
        s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
    except Exception:
        s = b.decode('gb18030'); enc = 'gb18030'
    sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
    return s.replace(sep, '\n'), enc, bom, sep

def write(p, t, enc, bom, sep):
    out = t.replace('\n', sep)
    data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
    if bom and enc == 'utf-8-sig':
        data = b'\xef\xbb\xbf' + data
    open(p, 'wb').write(data)

def find_file(name):
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if name in fs:
            return os.path.join(dp, name)
    raise Exception('not found: ' + name)

# ============ plantparent.cs ============
p = find_file('plantparent.cs')
t, enc, bom, sep = read(p)
b0 = (t.count('{'), t.count('}'))

old = '    [HideInInspector] public bool huge_no_move = false;\n'
assert t.count(old) == 1, t.count(old)
t = t.replace(old, '    //同帧防重：上一次被移动（place_set）的帧号\n    [HideInInspector] public int place_set_frame = -1;\n', 1)

old = '''        if (is_delete_this)
            return null;

        if (!huge_no_move)
        {
            huge_no_move = true;
        }
        else
        {
            return null;
        }
'''
new = '''        if (is_delete_this)
            return null;

        //同帧防重：同一帧内同一株只移动一次
        //（避免 end_pos 落到别的格子上被再次移动，造成循环）
        if (place_set_frame == Time.frameCount)
            return null;
        place_set_frame = Time.frameCount;
'''
assert t.count(old) == 1, ('place_set dedupe', t.count(old))
t = t.replace(old, new, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
write(p, t, enc, bom, sep)
print('plantparent patched', b0, '->', b1)

# ============ call sites ============
sites = {
    'Event_lianzou.cs': '''                        //这里防止移动后的物体的endpos在另一格子上然后又被移动造成循环，所以用huge_no_move打断令移动过的不参与二次计算
                        var num = plant_list.Count;
                        if (num > 0)
                            for (var i = 0; i < num; i++)
                                plant_list[i].huge_no_move = false;
                        plant_list.Clear();
''',
    'Event_boss10_relang.cs': '''        //这里防止移动后的物体的endpos在另一格子上然后又被移动造成循环，所以用huge_no_move打断令移动过的不参与二次计算
        var num = plant_list.Count;
        if (num > 0)
            for (var i = 0; i < num; i++)
                plant_list[i].huge_no_move = false;
        plant_list.Clear();
''',
    'Event_boss7_4_changdiyidong.cs': '''        //这里防止移动后的物体的endpos在另一格子上然后又被移动造成循环，所以用huge_no_move打断令移动过的不参与二次计算
        var num = plant_list.Count;
        if (num > 0)
            for (var i = 0; i < num; i++)
                plant_list[i].huge_no_move = false;
        plant_list.Clear();
''',
    'Event_boss1_huanwei.cs': '''        var num = plant_list.Count;
        if (num > 0)
            for (var i = 0; i < num; i++)
                plant_list[i].huge_no_move = false;
        plant_list.Clear();
''',
}

for f, old in sites.items():
    p = find_file(f)
    t, enc, bom, sep = read(p)
    b0 = (t.count('{'), t.count('}'))
    assert t.count(old) == 1, (f, t.count(old))
    indent = old.split('\n')[0][:len(old.split('\n')[0]) - len(old.split('\n')[0].lstrip())]
    t = t.replace(old, indent + 'plant_list.Clear();\n', 1)
    b1 = (t.count('{'), t.count('}'))
    assert b1[0] - b0[0] == b1[1] - b0[1], (f, b0, b1)
    write(p, t, enc, bom, sep)
    print(f, 'patched (reset loop removed)')

# 确认已经没有 huge_no_move 残留
left = []
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        s, _, _, _ = read(os.path.join(dp, f))
        if 'huge_no_move' in s:
            left.append(f)
print('huge_no_move leftovers:', left)

import os, re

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

def find_func(t, sig):
    i = t.find(sig)
    assert i >= 0, 'sig not found: ' + sig[:60]
    ob = t.index('{', i)
    depth = 0
    for k in range(ob, len(t)):
        if t[k] == '{':
            depth += 1
        elif t[k] == '}':
            depth -= 1
            if depth == 0:
                return i, k + 1
    raise Exception('brace mismatch')

# ============ boss_script.cs ============
p = find_file('boss_script.cs')
t, enc, bom, sep = read(p)
b0 = (t.count('{'), t.count('}'))

i, e = find_func(t, '    public static void plant_change_pos(')
new_change = '''    public static void plant_change_pos(Vector3 pos1, Vector3 pos2, bool is_linlei_set = false)
    {
        Vector3Int grass_pos1 = grass_script.scr_grass_reversal(pos1.x, pos1.y);
        Vector3Int grass_pos2 = grass_script.scr_grass_reversal(pos2.x, pos2.y);
        if (grass_pos1.x >= 1 && grass_pos1.y <= 9 && grass_pos1.y >= 1 && grass_pos1.y <= global.本关行数)
        {
            var plants = new HashSet<plantparent>(global.terrain.terrain_infos[grass_pos1.y - 1].plants[grass_pos1.x - 1]);
            foreach (var plant in plants)
                plant.place_set(pos2, 0);
            if (is_linlei_set)
            {
                var heye = new HashSet<plantparent>(global.terrain.terrain_infos[grass_pos1.y - 1].heye[grass_pos1.x - 1]);
                foreach (var plant in heye)
                    plant.place_set(pos2, 0);
                var huapen = new HashSet<plantparent>(global.terrain.terrain_infos[grass_pos1.y - 1].huapen[grass_pos1.x - 1]);
                foreach (var plant in huapen)
                    plant.place_set(pos2, 0);
            }
        }

        if (grass_pos2.x >= 1 && grass_pos2.y <= 9 && grass_pos2.y >= 1 && grass_pos2.y <= global.本关行数)
        {
            var plants = new HashSet<plantparent>(global.terrain.terrain_infos[grass_pos2.y - 1].plants[grass_pos2.x - 1]);
            foreach (var plant in plants)
                plant.place_set(pos1, 0);
            if (is_linlei_set)
            {
                var heye = new HashSet<plantparent>(global.terrain.terrain_infos[grass_pos2.y - 1].heye[grass_pos2.x - 1]);
                foreach (var plant in heye)
                    plant.place_set(pos1, 0);
                var huapen = new HashSet<plantparent>(global.terrain.terrain_infos[grass_pos2.y - 1].huapen[grass_pos2.x - 1]);
                foreach (var plant in huapen)
                    plant.place_set(pos1, 0);
            }
        }
    }'''
t = t[:i] + new_change + t[e:]

i, e = find_func(t, '    public static void plant_place_set(')
new_place = '''    public static void plant_place_set(Vector3Int pos1, Vector3Int pos2, Vector3 des_pos, float speed, bool is_linlei_set = false)
    {
        for (int x = pos1.x; x <= pos2.x; x++)
        {
            for (int y = pos1.y; y <= pos2.y; y++)
            {
                var pos = new Vector3Int(x, y);
                if (pos.x >= 1 && pos.y <= 9 && pos.y >= 1 && pos.y <= global.本关行数)
                {
                    var plants = new HashSet<plantparent>(global.terrain.terrain_infos[pos.y - 1].plants[pos.x - 1]);
                    plants.UnionWith(global.terrain.terrain_infos[pos.y - 1].teshu_plant[pos.x - 1]);
                    foreach (var plant in plants)
                        plant.place_set(des_pos + plant.end_pos, speed);
                    if (!is_linlei_set)
                        continue;

                    var heye = new HashSet<plantparent>(global.terrain.terrain_infos[pos.y - 1].heye[pos.x - 1]);
                    heye.UnionWith(global.terrain.terrain_infos[pos.y - 1].huapen[pos.x - 1]);
                    foreach (var plant in heye)
                        plant.place_set(des_pos + plant.end_pos, speed);
                }
            }
        }
    }'''
t = t[:i] + new_place + t[e:]

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
write(p, t, enc, bom, sep)
print('boss_script patched', b0, '->', b1)

# ============ call sites ============
for f in ['Event_lianzou.cs', 'Event_boss10_relang.cs', 'Event_boss7_4_changdiyidong.cs', 'Event_boss1_huanwei.cs']:
    p = find_file(f)
    t, enc, bom, sep = read(p)
    b0 = (t.count('{'), t.count('}'))

    # 去掉 plant_list 字段
    t2 = re.sub(r'\n[ \t]*private List<plantparent> plant_list = new List<plantparent>\(\);\n', '\n', t)
    assert t2.count('plant_list') < t.count('plant_list'), (f, 'field')
    t = t2

    # 去掉调用里的 plant_list 实参（两种写法：plant_list, / plant_list）
    t = t.replace('plant_place_set(plant_list, ', 'plant_place_set(')
    t = t.replace('plant_place_set(plant_list,', 'plant_place_set(')
    t = t.replace('plant_change_pos(plant_list,', 'plant_change_pos(')
    t = t.replace('plant_change_pos(plant_list, ', 'plant_change_pos(')

    # 去掉 Clear 行
    t = re.sub(r'\n[ \t]*plant_list\.Clear\(\);\n', '\n', t)

    assert 'plant_list' not in t, (f, 'leftover')
    b1 = (t.count('{'), t.count('}'))
    assert b1[0] - b0[0] == b1[1] - b0[1], (f, b0, b1)
    write(p, t, enc, bom, sep)
    print(f, 'patched')

# 确认没有残留
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if f.endswith('.cs'):
            s, _, _, _ = read(os.path.join(dp, f))
            if 'plant_list' in s or 'allplants' in s:
                print('LEFTOVER', f)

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

p = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'Event_fightcontrol.cs' in fs:
        p = os.path.join(dp, 'Event_fightcontrol.cs')
        break
t, enc, bom, sep = read(p)
b0 = (t.count('{'), t.count('}'))

# 1) 突袭恢复不受保护影响（如果之前加过就撤掉）
old = '''        //收集所有水格（先排除丢车保护中的行，避免"只刷出 1~2 只"的偏差）
        var cells = new List<Vector2Int>();
        for (int row = 1; row <= global.本关行数 && row - 1 < terrain.terrain_infos.Length; row++)
        {
            //这一行在丢车保护中：整行都不参与水路突袭
            if (lane_protected(row))
                continue;

            var info = terrain.terrain_infos[row - 1];'''
if t.count(old) == 1:
    new = '''        //收集所有水格（水路突袭属于中途加入，不受丢车保护影响）
        var cells = new List<Vector2Int>();
        for (int row = 1; row <= global.本关行数 && row - 1 < terrain.terrain_infos.Length; row++)
        {
            var info = terrain.terrain_infos[row - 1];'''
    t = t.replace(old, new, 1)
    print('tuxi filter reverted')

# 2) spawn_zombie 签名 + pick 调用
old2 = 'private zombie_normal spawn_zombie(Zombie_data zombiedata, List<int> line, ref int _line)\n'
new2 = 'private zombie_normal spawn_zombie(Zombie_data zombiedata, List<int> line, ref int _line, bool ignore_protect = false)\n'
assert t.count(old2) == 1, ('spawn sig', t.count(old2))
t = t.replace(old2, new2, 1)

old2b = '        int line_now = pick_zombie_lane(zombiedata, line, ref _line);\n'
new2b = '        int line_now = pick_zombie_lane(zombiedata, line, ref _line, ignore_protect);\n'
assert t.count(old2b) == 1, ('spawn pick', t.count(old2b))
t = t.replace(old2b, new2b, 1)

# 3) pick_zombie_lane 签名
old3 = 'private int pick_zombie_lane(Zombie_data data, List<int> line, ref int cursor)\n'
new3 = 'private int pick_zombie_lane(Zombie_data data, List<int> line, ref int cursor, bool ignore_protect = false)\n'
assert t.count(old3) == 1, ('pick sig', t.count(old3))
t = t.replace(old3, new3, 1)

# 4) pick 内部两处判定
old4 = '''            var row = line[i];
            if (!lane_available(row, allow_normal, allow_water))
                continue;'''
new4 = '''            var row = line[i];
            var ok = ignore_protect
                ? lane_allowed(row, allow_normal, allow_water)
                : lane_available(row, allow_normal, allow_water);
            if (!ok)
                continue;'''
assert t.count(old4) == 1, ('pick loop', t.count(old4))
t = t.replace(old4, new4, 1)

old5 = '''        for (var row = 1; row <= rows; row++)
            if (lane_available(row, allow_normal, allow_water))
                candidates.Add(row);'''
new5 = '''        for (var row = 1; row <= rows; row++)
        {
            var ok = ignore_protect
                ? lane_allowed(row, allow_normal, allow_water)
                : lane_available(row, allow_normal, allow_water);
            if (ok)
                candidates.Add(row);
        }'''
assert t.count(old5) == 1, ('pick cand', t.count(old5))
t = t.replace(old5, new5, 1)

# 5) 一大波额外僵尸忽略保护
old6 = '        if (flag != null)\n            spawn_zombie(flag, line, ref _line);'
new6 = '        if (flag != null)\n            spawn_zombie(flag, line, ref _line, true);'
assert t.count(old6) == 1, ('flag spawn', t.count(old6))
t = t.replace(old6, new6, 1)

old7 = '''        for (int i = 0; i < num; i++)
            spawn_zombie(normal, line, ref _line);'''
new7 = '''        for (int i = 0; i < num; i++)
            spawn_zombie(normal, line, ref _line, true);'''
assert t.count(old7) == 1, ('normal spawn', t.count(old7))
t = t.replace(old7, new7, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
write(p, t, enc, bom, sep)
print('done; braces', b0, '->', b1)

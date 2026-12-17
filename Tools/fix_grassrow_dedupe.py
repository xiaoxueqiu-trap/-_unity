NL = chr(13) + chr(10)

# ---------- 1) boss_grassrow_get：过滤非法/重复行，保证返回的行互不重复 ----------
p = r'Assets\Resources\脚本\boss_script.cs'
b = open(p, 'rb').read()
s = b.decode('utf-8-sig')

old = (
'        List<float> plantrow = new List<float>();' + NL +
'        List<float> emptyrow = new List<float>();' + NL +
'        for (var i = 0; i < rows.Length; i++)' + NL +
'        {' + NL +
'            var realrow = grass_script.scr_grass(0, rows[i]).y;' + NL +
'            if (noplant == 2)' + NL)
new = (
'        List<float> plantrow = new List<float>();' + NL +
'        List<float> emptyrow = new List<float>();' + NL +
'        List<int> used_row = new List<int>();' + NL +
'        for (var i = 0; i < rows.Length; i++)' + NL +
'        {' + NL +
'            //非法行（定长数组里残留的 0）和重复行直接跳过：' + NL +
'            //否则 scr_grass 会把 0 夹成第 1 行，导致同一行被选中两次' + NL +
'            var row = rows[i];' + NL +
'            if (row < 1 || row > global.本关行数)' + NL +
'                continue;' + NL +
'            if (used_row.Contains(row))' + NL +
'                continue;' + NL +
'            used_row.Add(row);' + NL +
'            var realrow = grass_script.scr_grass(0, row).y;' + NL +
'            if (noplant == 2)' + NL)
assert s.count(old) == 1, ('grassrow head', s.count(old))
s = s.replace(old, new)

old2 = '                    var pos = new Vector3Int(j, rows[i]);'
new2 = '                    var pos = new Vector3Int(j, row);'
assert s.count(old2) == 1, ('grassrow pos', s.count(old2))
s = s.replace(old2, new2)
open(p, 'wb').write(s.encode('utf-8-sig'))
print('patched boss_grassrow_get')

# ---------- 2) Event_boss10：花盆/睡莲不算"有植物" ----------
p2 = r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10.cs'
b2 = open(p2, 'rb').read()
s2 = b2.decode('gb18030')
old3 = ('                                        //花盆、睡莲上的植物也算这一行有植物' + NL +
        '                                        if (info.plants[x - 1].Count > 0 || info.heye[x - 1].Count > 0 || info.huapen[x - 1].Count > 0)' + NL)
new3 = ('                                        if (info.plants[x - 1].Count > 0)' + NL)
assert s2.count(old3) == 1, ('boss10 plant check', s2.count(old3))
s2 = s2.replace(old3, new3)
open(p2, 'wb').write(s2.encode('gb18030'))
print('patched Event_boss10 plant check')

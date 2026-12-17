NL = chr(13) + chr(10)

p = r'Assets\Resources\脚本\boss_script.cs'
b = open(p, 'rb').read()
s = b.decode('utf-8-sig')

old_sig = '    public static List<float> boss_grassrow_get(int[] rows, Vector2Int hang_scope, int num, int noplant = 0)'
new_sig = ('    //count_teppan：为 true 时，如果某行只有睡莲/花盆（水上/瓦片关），也当作"有植物"的行' + NL +
           '    public static List<float> boss_grassrow_get(int[] rows, Vector2Int hang_scope, int num, int noplant = 0, bool count_teppan = false)')
assert s.count(old_sig) == 1, ('sig', s.count(old_sig))
s = s.replace(old_sig, new_sig)

old_chk = ('                    if (pos.x >= 1 && pos.x <= 9 && pos.y >= 1 && pos.y <= global.本关行数)' + NL +
           '                    {' + NL +
           '                        var plants = global.terrain.terrain_infos[pos.y - 1].plants[pos.x - 1];' + NL +
           '                        var teshu = global.terrain.terrain_infos[pos.y - 1].teshu_plant[pos.x - 1];' + NL +
           '                        if (plants.Count + teshu.Count > 0)' + NL)
new_chk = ('                    if (pos.x >= 1 && pos.x <= 9 && pos.y >= 1 && pos.y <= global.本关行数)' + NL +
           '                    {' + NL +
           '                        var plants = global.terrain.terrain_infos[pos.y - 1].plants[pos.x - 1];' + NL +
           '                        var teshu = global.terrain.terrain_infos[pos.y - 1].teshu_plant[pos.x - 1];' + NL +
           '                        int have_count = plants.Count + teshu.Count;' + NL +
           '                        if (have_count <= 0 && count_teppan)' + NL +
           '                        {' + NL +
           '                            //水上/瓦片关：植物都种在睡莲/花盆上，这两类格子也算"有植物"' + NL +
           '                            have_count = global.terrain.terrain_infos[pos.y - 1].heye[pos.x - 1].Count' + NL +
           '                                        + global.terrain.terrain_infos[pos.y - 1].huapen[pos.x - 1].Count;' + NL +
           '                        }' + NL +
           '                        if (have_count > 0)' + NL)
assert s.count(old_chk) == 1, ('chk', s.count(old_chk))
s = s.replace(old_chk, new_chk)
open(p, 'wb').write(s.encode('utf-8-sig'))
print('patched boss_grassrow_get count_teppan')

p2 = r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10_leimi.cs'
b2 = open(p2, 'rb').read()
s2 = b2.decode('gb18030')
old2 = 'boss_script.boss_grassrow_get(new int[] { 1, 2, 3, 4, 5 },new Vector2Int(1,9), 1)[0]'
new2 = 'boss_script.boss_grassrow_get(new int[] { 1, 2, 3, 4, 5 }, new Vector2Int(1, 9), 1, 0, true)[0]'
assert s2.count(old2) == 1, ('leimi call', s2.count(old2))
s2 = s2.replace(old2, new2)
open(p2, 'wb').write(s2.encode('gb18030'))
print('patched leimi spear row pick')

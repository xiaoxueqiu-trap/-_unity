NL = chr(13) + chr(10)
p = r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10.cs'
b = open(p, 'rb').read()
s = b.decode('gb18030')

# ---------- 1) 技能开始时先清掉可能残留的分身 ----------
old1 = (
'                            if (scr_boss_picture_create(picture))' + NL +
'                            {' + NL +
'                                //四重存在：3 个分身优先占"有植物的行"，不足再从其余行随机补齐；' + NL)
new1 = (
'                            if (scr_boss_picture_create(picture))' + NL +
'                            {' + NL +
'                                //先清掉上一次可能残留的分身（技能被转阶段打断时不会走 case 7 的回收）' + NL +
'                                for (int i = 0; i < fenshen.Count; i++)' + NL +
'                                {' + NL +
'                                    if (fenshen[i] != null)' + NL +
'                                        Destroy(fenshen[i].gameObject);' + NL +
'                                }' + NL +
'                                fenshen.Clear();' + NL +
'                                //四重存在：3 个分身优先占"有植物的行"，不足再从其余行随机补齐；' + NL)
assert s.count(old1) == 1, ('cleanup', s.count(old1))
s = s.replace(old1, new1)

# ---------- 2) 用"离 boss 最近的行"当 not_row，避免 y 有偏移时排除错行 ----------
old2 = (
'                                var not_row = grass_script.scr_grass_reversal(0, transform.position.y).y;' + NL +
'                                List<int> _row = new List<int>();' + NL +
'                                for (int i = 1; i <= global.本关行数; i++)' + NL +
'                                {' + NL +
'                                    if (i != not_row)' + NL +
'                                        _row.Add(i);' + NL +
'                                }' + NL)
new2 = (
'                                //取离 boss 当前位置最近的一行作为它所在的行（防止 y 有偏移时排除错行，导致分身和本体重叠）' + NL +
'                                int not_row = 1;' + NL +
'                                float not_row_dis = float.MaxValue;' + NL +
'                                for (int i = 1; i <= global.本关行数; i++)' + NL +
'                                {' + NL +
'                                    float dis = Mathf.Abs(grass_script.scr_grass(0, i).y - transform.position.y);' + NL +
'                                    if (dis < not_row_dis)' + NL +
'                                    {' + NL +
'                                        not_row_dis = dis;' + NL +
'                                        not_row = i;' + NL +
'                                    }' + NL +
'                                }' + NL +
'                                List<int> _row = new List<int>();' + NL +
'                                for (int i = 1; i <= global.本关行数; i++)' + NL +
'                                {' + NL +
'                                    if (i != not_row)' + NL +
'                                        _row.Add(i);' + NL +
'                                }' + NL)
assert s.count(old2) == 1, ('not_row', s.count(old2))
s = s.replace(old2, new2)

open(p, 'wb').write(s.encode('gb18030'))
print('patched Event_boss10 clone cleanup + nearest row')

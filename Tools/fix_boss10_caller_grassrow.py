NL = chr(13) + chr(10)
p = r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10.cs'
b = open(p, 'rb').read()
s = b.decode('gb18030')

start = '                                //四重存在：3 个分身优先占"有植物的行"，不足再从其余行随机补齐；三行互不重复，也不会选到 boss 自己所在的行' + NL
end = '                                skill_rank = 1;' + NL
i0 = s.find(start)
i1 = s.find(end, i0)
assert i0 >= 0 and i1 > i0

new = (
'                                //四重存在：3 个分身优先占"有植物的行"，不足再从其余行随机补齐；' + NL +
'                                //行是否重复、是否越界由 boss_grassrow_get 内部过滤，这里只负责把 boss 自己那一行排除掉' + NL +
'                                var not_row = grass_script.scr_grass_reversal(0, transform.position.y).y;' + NL +
'                                List<int> _row = new List<int>();' + NL +
'                                for (int i = 1; i <= global.本关行数; i++)' + NL +
'                                {' + NL +
'                                    if (i != not_row)' + NL +
'                                        _row.Add(i);' + NL +
'                                }' + NL +
'                                List<float> choose_row = boss_script.boss_grassrow_get(_row.ToArray(), new Vector2Int(1, 9), 3);' + NL +
'                                for (int ii = 0; ii < choose_row.Count; ii++)' + NL +
'                                {' + NL +
'                                    int choose_row_now = grass_script.scr_grass_reversal(0, choose_row[ii]).y;' + NL +
'                                    Event_boss10_fenshen _fenshen = global.instance_create(obj_boss10_fenshen, transform.position, Quaternion.identity, "layer_boss", choose_row_now - not_row).GetComponent<Event_boss10_fenshen>();' + NL +
'                                    _fenshen.animator.Play("idle2", 0, animator.GetCurrentAnimatorStateInfo(0).normalizedTime);' + NL +
'                                    _fenshen.end_pos = new Vector3(transform.position.x, choose_row[ii]);' + NL +
'                                    _fenshen.change_pos_speed = fenshen_speed;' + NL +
'                                    fenshen.Add(_fenshen);' + NL +
'                                }' + NL
)
s = s[:i0] + new + s[i1:]
open(p, 'wb').write(s.encode('gb18030'))
print('caller restored to use boss_grassrow_get with List<int>')

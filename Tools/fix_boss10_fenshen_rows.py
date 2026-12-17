NL = chr(13) + chr(10)
p = r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10.cs'
b = open(p, 'rb').read()
s = b.decode('gb18030')

old = (
'                                var not_row = grass_script.scr_grass_reversal(0, transform.position.y).y;' + NL +
'                                int[] _row = new int[4];' + NL +
'                                int ii = 0;' + NL +
'                                for (int i = 1; i < global.本关行数 + 1; i++)' + NL +
'                                {' + NL +
'                                    if (i != not_row)' + NL +
'                                    {' + NL +
'                                        _row[ii] = i;' + NL +
'                                        ii += 1;' + NL +
'                                    } ' + NL +
'                                }' + NL +
'                                List<float> choose_row = boss_script.boss_grassrow_get(_row,new Vector2Int(1,9), 3);' + NL +
'                                for(ii = 0; ii < choose_row.Count; ii++)' + NL +
'                                {' + NL +
'                                    int choose_row_now = grass_script.scr_grass_reversal(0, choose_row[ii]).y;' + NL +
'                                    Event_boss10_fenshen _fenshen = global.instance_create(obj_boss10_fenshen, transform.position, Quaternion.identity, "layer_boss", choose_row_now - not_row).GetComponent<Event_boss10_fenshen>();' + NL +
'                                    _fenshen.animator.Play("idle2", 0, animator.GetCurrentAnimatorStateInfo(0).normalizedTime);' + NL +
'                                    _fenshen.end_pos = new Vector3(transform.position.x, choose_row[ii]);' + NL +
'                                    _fenshen.change_pos_speed = fenshen_speed;' + NL +
'                                    fenshen.Add(_fenshen);' + NL +
'                                }' + NL
)

new = (
'                                //四重存在：3 个分身优先占"有植物的行"，不足再从其余行随机补齐；三行互不重复，也不会选到 boss 自己所在的行' + NL +
'                                var not_row = grass_script.scr_grass_reversal(0, transform.position.y).y;' + NL +
'                                List<int> plant_row = new List<int>();' + NL +
'                                List<int> empty_row = new List<int>();' + NL +
'                                for (int i = 1; i <= global.本关行数; i++)' + NL +
'                                {' + NL +
'                                    if (i == not_row)' + NL +
'                                        continue;' + NL +
'                                    var info = global.terrain.terrain_infos[i - 1];' + NL +
'                                    bool have_plant = false;' + NL +
'                                    for (int x = 1; x <= 9; x++)' + NL +
'                                    {' + NL +
'                                        //花盆、睡莲上的植物也算这一行有植物' + NL +
'                                        if (info.plants[x - 1].Count > 0 || info.heye[x - 1].Count > 0 || info.huapen[x - 1].Count > 0)' + NL +
'                                        {' + NL +
'                                            have_plant = true;' + NL +
'                                            break;' + NL +
'                                        }' + NL +
'                                    }' + NL +
'                                    if (have_plant)' + NL +
'                                        plant_row.Add(i);' + NL +
'                                    else' + NL +
'                                        empty_row.Add(i);' + NL +
'                                }' + NL +
'                                plant_row = plant_row.OrderBy(x => UnityEngine.Random.value).ToList();' + NL +
'                                empty_row = empty_row.OrderBy(x => UnityEngine.Random.value).ToList();' + NL +
'                                List<int> choose_row = plant_row.Take(3).ToList();' + NL +
'                                if (choose_row.Count < 3)' + NL +
'                                    choose_row.AddRange(empty_row.Take(3 - choose_row.Count));' + NL +
'                                for (int ii = 0; ii < choose_row.Count; ii++)' + NL +
'                                {' + NL +
'                                    int choose_row_now = choose_row[ii];' + NL +
'                                    Event_boss10_fenshen _fenshen = global.instance_create(obj_boss10_fenshen, transform.position, Quaternion.identity, "layer_boss", choose_row_now - not_row).GetComponent<Event_boss10_fenshen>();' + NL +
'                                    _fenshen.animator.Play("idle2", 0, animator.GetCurrentAnimatorStateInfo(0).normalizedTime);' + NL +
'                                    _fenshen.end_pos = new Vector3(transform.position.x, grass_script.scr_grass(0, choose_row_now).y);' + NL +
'                                    _fenshen.change_pos_speed = fenshen_speed;' + NL +
'                                    fenshen.Add(_fenshen);' + NL +
'                                }' + NL
)

assert s.count(old) == 1, s.count(old)
s = s.replace(old, new)
open(p, 'wb').write(s.encode('gb18030'))
print('patched Event_boss10.cs clone row selection')

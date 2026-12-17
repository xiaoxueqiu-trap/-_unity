NL = chr(13) + chr(10)
p = r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10.cs'
b = open(p, 'rb').read()
s = b.decode('gb18030')

# ---------- 1) 新增字段：记录上一帧是否在放技能 ----------
old_field = '    private List<Event_boss10_fenshen> fenshen = new List<Event_boss10_fenshen>();' + NL
new_field = (old_field +
             '    //上一帧是否在放技能：用来在技能刚结束时补一个最短 CD，避免连续放两次' + NL +
             '    private bool was_make_skill = false;' + NL)
assert s.count(old_field) == 1, ('field', s.count(old_field))
s = s.replace(old_field, new_field)

# ---------- 2) 技能结束时补最短 CD ----------
old_rank = ('        if (boss_now_rank != 1)' + NL +
            '            return;' + NL +
            NL)
new_rank = ('        if (boss_now_rank != 1)' + NL +
            '            return;' + NL +
            NL +
            '        //技能刚结束：至少隔 1 秒再选下一个技能，避免连续放两次' + NL +
            '        if (was_make_skill && !is_make_skill)' + NL +
            '            skill_time = Mathf.Max(skill_time, 1f);' + NL +
            '        was_make_skill = is_make_skill;' + NL +
            NL)
assert s.count(old_rank) == 1, ('rank', s.count(old_rank))
s = s.replace(old_rank, new_rank)

# ---------- 3) 重写移动/技能判定块 ----------
old_block = (
'        if (!is_make_skill)' + NL +
'        {' + NL +
'            //移动' + NL +
'            if (move_time > 0)' + NL +
'                move_time -= Time.deltaTime;' + NL +
'            else' + NL +
'            {' + NL +
'                if (!is_move)' + NL +
'                {' + NL +
'                    is_move = true;' + NL +
'                    var not_row = grass_script.scr_grass_reversal(0, transform.position.y).y;' + NL +
'                    List<int> _row = new List<int>();' + NL +
'                    for (int i = 1; i <= global.本关行数; i++)' + NL +
'                    {' + NL +
'                        if (i != not_row)' + NL +
'                            _row.Add(i);' + NL +
'                    }' + NL +
NL +
'                    float choose_row = boss_script.boss_grassrow_get(_row.ToArray(), new Vector2Int(1, 9), 1,2)[0];' + NL +
'                    main_pos = new Vector3(self_transform.position.x, choose_row);' + NL +
'                }' + NL +
NL +
'                if (scr_change_pos(1.2f, main_pos, true))' + NL +
'                {' + NL +
'                    is_move =  false;' + NL +
'                    move_time = Random.Range(move_alltime.x,move_alltime.y); ' + NL +
'                }' + NL +
'            }' + NL +
'            ' + NL +
'            //选技能' + NL +
'            if (skill_time > 0)' + NL +
'                skill_time -= Time.deltaTime;' + NL +
'            else if (!is_move)' + NL +
'            {' + NL +
'                is_set_skill = 1;' + NL +
'                idle_anim_set();' + NL +
'            }' + NL +
'        }' + NL)

new_block = (
'        if (!is_make_skill)' + NL +
'        {' + NL +
'            //移动' + NL +
'            if (is_move)' + NL +
'            {' + NL +
'                if (scr_change_pos(1.2f, main_pos, true))' + NL +
'                {' + NL +
'                    is_move = false;' + NL +
'                    move_time = Random.Range(move_alltime.x, move_alltime.y);' + NL +
'                }' + NL +
'            }' + NL +
'            else if (move_time > 0)' + NL +
'            {' + NL +
'                move_time -= Time.deltaTime;' + NL +
'            }' + NL +
'            else' + NL +
'            {' + NL +
'                //到点开始移动（本帧只发起移动，不判定技能）' + NL +
'                is_move = true;' + NL +
'                var not_row = grass_script.scr_grass_reversal(0, transform.position.y).y;' + NL +
'                List<int> _row = new List<int>();' + NL +
'                for (int i = 1; i <= global.本关行数; i++)' + NL +
'                {' + NL +
'                    if (i != not_row)' + NL +
'                        _row.Add(i);' + NL +
'                }' + NL +
NL +
'                float choose_row = boss_script.boss_grassrow_get(_row.ToArray(), new Vector2Int(1, 9), 1, 2)[0];' + NL +
'                main_pos = new Vector3(self_transform.position.x, choose_row);' + NL +
'            }' + NL +
NL +
'            //选技能：只有站着不动时才计算 CD，移动过程中完全不判定' + NL +
'            if (!is_move)' + NL +
'            {' + NL +
'                if (skill_time > 0)' + NL +
'                    skill_time -= Time.deltaTime;' + NL +
'                else' + NL +
'                {' + NL +
'                    is_set_skill = 1;' + NL +
'                    idle_anim_set();' + NL +
'                }' + NL +
'            }' + NL +
'        }' + NL)

assert s.count(old_block) == 1, ('block', s.count(old_block))
s = s.replace(old_block, new_block)

open(p, 'wb').write(s.encode('gb18030'))
print('patched Event_boss10 move/skill gating')

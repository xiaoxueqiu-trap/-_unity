NL = chr(13) + chr(10)
p = r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10.cs'
b = open(p, 'rb').read()
s = b.decode('gb18030')

old = (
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
'            }' + NL)

new = (
'            //技能倒计时：移动中也照常扣；到时间后要等移动结束才放技能' + NL +
'            if (skill_time > 0)' + NL +
'                skill_time -= Time.deltaTime;' + NL +
'            else if (!is_move)' + NL +
'            {' + NL +
'                is_set_skill = 1;' + NL +
'                idle_anim_set();' + NL +
'            }' + NL)

assert s.count(old) == 1, s.count(old)
s = s.replace(old, new)
open(p, 'wb').write(s.encode('gb18030'))
print('patched: countdown always ticks, cast only when not moving')

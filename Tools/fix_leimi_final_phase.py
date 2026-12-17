NL = chr(13) + chr(10)

# ---------- 1) 芙兰本体：死亡流程第一步，不管 boxcollider 是否为空都要让蕾咪进入 rank2 ----------
p = r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10.cs'
b = open(p, 'rb').read()
s = b.decode('gb18030')

old = (
'                    case 0:' + NL +
'                        if (boxcollider != null)' + NL +
'                        {' + NL +
'                            if (boxcollider.enabled)' + NL +
'                            {' + NL +
'                                boxcollider.enabled = false;' + NL +
'                                leimi_obj.boss_now_rank = 2;' + NL +
'                                temp_time = death_alltime;' + NL +
'                            }' + NL +
'                        }' + NL +
'                        death_rank = 1;' + NL +
'                        break;' + NL)
new = (
'                    case 0:' + NL +
'                        //注意：本体的 boxcollider 在 prefab 里没挂上（field 为 0），不能再把' + NL +
'                        //"让蕾咪进入最终阶段"写在 boxcollider 非空的条件里，否则蕾咪会一直留在 rank1 继续扔枪' + NL +
'                        if (boxcollider != null && boxcollider.enabled)' + NL +
'                            boxcollider.enabled = false;' + NL +
'                        leimi_obj.boss_now_rank = 2;' + NL +
'                        temp_time = death_alltime;' + NL +
'                        death_rank = 1;' + NL +
'                        break;' + NL)
assert s.count(old) == 1, ('death_rank0', s.count(old))
s = s.replace(old, new)

old2 = ('        boxcollider.enabled = true;' + NL +
        '    }' + NL)
new2 = ('        if (boxcollider != null)' + NL +
        '            boxcollider.enabled = true;' + NL +
        '    }' + NL)
assert s.count(old2) == 1, ('start collider', s.count(old2))
s = s.replace(old2, new2)
open(p, 'wb').write(s.encode('gb18030'))
print('patched Event_boss10 death_rank0 + Start collider guard')

# ---------- 2) 蕾咪：rank2 时不要自己淡出销毁，交给本体的死亡演出控制 ----------
p2 = r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10_leimi.cs'
b2 = open(p2, 'rb').read()
s2 = b2.decode('gb18030')
old3 = ('    public void anim_event(int _event)')
if old3 not in s2:
    old3 = ('    //动画事件统一走 bossparent 的虚方法 anim_event()（Event_boss_event 转发时只调用无参版本），' + NL)
assert s2.count(old3) == 1, ('anchor', s2.count(old3))
insert = (
'    //最终阶段进入 rank2 只是让她停止放技能；淡出/位移/开大由本体 Event_boss10 的死亡演出统一控制，' + NL +
'    //所以这里不要走基类的"淡出后销毁"，否则她在瞬移到中间之前就被销毁了' + NL +
'    protected override void is_disaappear()' + NL +
'    {' + NL +
'    }' + NL +
NL)
s2 = s2.replace(old3, insert + old3)
open(p2, 'wb').write(s2.encode('gb18030'))
print('patched Event_boss10_leimi is_disaappear override')

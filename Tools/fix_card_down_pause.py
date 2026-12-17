NL = chr(13) + chr(10)

# ---------- 1) cardfightparent.Start：is_no_cd 为 true 时不要再把 firstcd 设回卡片的初始冷却 ----------
p = r'Assets\Resources\物体\卡片\cardfightparent.cs'
b = open(p, 'rb').read()
s = b.decode('utf-8-sig')

old1 = ('            normal_card_data = card_data;' + NL +
        '            normal_zombie_data = zombie_data;' + NL +
        '            firstcd = card_data.初始冷却时间;' + NL)
new1 = ('            normal_card_data = card_data;' + NL +
        '            normal_zombie_data = zombie_data;' + NL +
        '            //is_no_cd 的卡（比如 BOSS 不夜城掉下来的卡）已经在 setting() 里把 firstcd/cd 清零，' + NL +
        '            //这里不能再覆盖回初始冷却，否则卡片刚被点起来、放置预览就会因为 firstcd>0 立刻 unplant()' + NL +
        '            if (!is_no_cd)' + NL +
        '                firstcd = card_data.初始冷却时间;' + NL)
assert s.count(old1) == 1, ('start card', s.count(old1))
s = s.replace(old1, new1)

old2 = ('            normal_zombie_data = zombie_data;' + NL +
        '            firstcd = zombie_data.初始冷却时间;' + NL)
new2 = ('            normal_zombie_data = zombie_data;' + NL +
        '            if (!is_no_cd)' + NL +
        '                firstcd = zombie_data.初始冷却时间;' + NL)
assert s.count(old2) == 1, ('start zombie', s.count(old2))
s = s.replace(old2, new2)
open(p, 'wb').write(s.encode('utf-8-sig'))
print('patched cardfightparent Start firstcd')

# ---------- 2) 掉落的卡：被点起来后不再继续下落 ----------
p2 = r'Assets\Resources\物体\卡片\Event_cardfight_down.cs'
b2 = open(p2, 'rb').read()
s2 = b2.decode('gb18030')
old3 = ('        else' + NL +
        '        {' + NL +
        '            transform.position -= new Vector3(0,down_speed) * Time.deltaTime;' + NL +
        '        }' + NL)
new3 = ('        else if (!is_click)' + NL +
        '        {' + NL +
        '            //被点起来（拿在手上）时停止下落，倒计时也会在基类里暂停' + NL +
        '            transform.position -= new Vector3(0,down_speed) * Time.deltaTime;' + NL +
        '        }' + NL)
assert s2.count(old3) == 1, ('fall', s2.count(old3))
s2 = s2.replace(old3, new3)
open(p2, 'wb').write(s2.encode('gb18030'))
print('patched Event_cardfight_down fall gate')

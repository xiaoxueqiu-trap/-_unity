NL = chr(13) + chr(10)

# ---------- 1) 召唤蕾咪时把血量设为 -1（无限血），否则 hp<=0 会立刻进 rank2 消失 ----------
p = r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10.cs'
b = open(p, 'rb').read()
s = b.decode('gb18030')

old = ('                leimi_obj = global.instance_create(obj_boss10_leimi, new Vector3(global.main_camera_pos.x - 5 + 0.7f, grass_script.scr_grass(0, 3).y), Quaternion.identity, "layer_boss", 0).GetComponent<Event_boss10_leimi>();' + NL)
new = (old +
       '                //召唤物要一直留在场上：血量设成 -1，bossparent.Start 会因此把 infinity_hp 置 true，' + NL +
       '                //否则 prefab 里的 hp=0 会让它在 rank1 的第一帧就判定 hp<=0 → rank2 消失' + NL +
       '                leimi_obj.hp = -1;' + NL +
       '                leimi_obj.flag_persistent = -1;' + NL +
       '                leimi_obj.time_persistent = -1;' + NL)
assert s.count(old) == 1, ('leimi spawn', s.count(old))
s = s.replace(old, new)
open(p, 'wb').write(s.encode('gb18030'))
print('patched Event_boss10 leimi hp')

# ---------- 2) Event_boss10_leimi.Awake 的 boxcollider 空引用保护 ----------
p2 = r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10_leimi.cs'
b2 = open(p2, 'rb').read()
s2 = b2.decode('gb18030')
old2 = '        boxcollider.enabled = true;' + NL
new2 = ('        if (boxcollider != null)' + NL +
        '            boxcollider.enabled = true;' + NL)
assert s2.count(old2) == 1, ('leimi boxcollider', s2.count(old2))
s2 = s2.replace(old2, new2)
open(p2, 'wb').write(s2.encode('gb18030'))
print('patched Event_boss10_leimi boxcollider guard')

import re

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e, b[:3] == b'\xef\xbb\xbf'
        except Exception:
            pass
    raise RuntimeError('decode ' + p)

def write(p, s, enc, bom):
    d = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
    if bom and enc == 'utf-8-sig':
        d = b'\xef\xbb\xbf' + d
    open(p, 'wb').write(d)

# ============ 1) global.cs：tombstone_num + 重置 ============
p = r'Assets\Resources\物体\world\global.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = ('    //睡觉中的植物数量 - 已经给出的咖啡豆卡片数量（>0 说明还需要咖啡豆）' + nl +
       '    public static int plant_sleep_num = 0;' + nl)
new = (old +
       '    //场上的墓碑数量 - 已经给出的墓碑吞噬者卡片数量（>0 说明还需要吞噬者）' + nl +
       '    public static int tombstone_num = 0;' + nl)
assert s.count(old) == 1, 'global field'
s = s.replace(old, new, 1)

old2 = '        plant_sleep_num = 0;' + nl
new2 = old2 + '        tombstone_num = 0;' + nl
assert s.count(old2) == 1, 'global reset'
s = s.replace(old2, new2, 1)
write(p, s, enc, bom)
print('global patched')

# ============ 2) Event_controller.cs：墓碑生成 +1 ============
p = r'Assets\Resources\物体\控制\Event_controller.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = ('                            var tombstone = Instantiate(obj_tombstone, pos[i], Quaternion.identity).GetComponent<Event_tombstone>();' + nl +
       '                            tombstone.pos = new Vector2Int(pos2.x, pos2.y);' + nl)
new = ('                            var tombstone = Instantiate(obj_tombstone, pos[i], Quaternion.identity).GetComponent<Event_tombstone>();' + nl +
       '                            tombstone.pos = new Vector2Int(pos2.x, pos2.y);' + nl +
       '                            //墓碑生成：需要吞噬者的数量 +1' + nl +
       '                            global.tombstone_num += 1;' + nl)
assert s.count(old) == 1, 'controller spawn'
s = s.replace(old, new, 1)
write(p, s, enc, bom)
print('Event_controller patched')

# ============ 3) Event_tombstone.cs：销毁 -1 ============
p = r'Assets\Resources\物体\杂项\Event_tombstone.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
# 在类末尾（最后一个 } 之前）插入 OnDestroy
idx = s.rstrip().rfind('}')
assert idx > 0
insert = (nl +
          '    protected override void OnDestroy()' + nl +
          '    {' + nl +
          '        base.OnDestroy();' + nl +
          '        //墓碑被吞噬者吃掉 / 被清掉：需求 -1' + nl +
          '        if (global.tombstone_num > 0)' + nl +
          '            global.tombstone_num -= 1;' + nl +
          '    }' + nl)
s = s[:idx] + insert + s[idx:]
write(p, s, enc, bom)
print('Event_tombstone patched; braces', s.count('{'), s.count('}'))

# ============ 4) cardfightparent.cs：卡片离开手牌时还名额 ============
p = r'Assets\Resources\物体\卡片\cardfightparent.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = ('        if (is_once && card_data != null && card_data.植物名字 == "咖啡豆")' + nl +
       '            global.plant_sleep_num += 1;' + nl)
new = ('        if (is_once && card_data != null)' + nl +
       '        {' + nl +
       '            if (card_data.植物名字 == "咖啡豆")' + nl +
       '                global.plant_sleep_num += 1;' + nl +
       '            else if (card_data.植物名字 == "墓碑吞噬者")' + nl +
       '                global.tombstone_num += 1;' + nl +
       '        }' + nl)
assert s.count(old) == 1, 'card ondestroy'
s = s.replace(old, new, 1)
write(p, s, enc, bom)
print('cardfightparent patched')

# ============ 5) Event_conveyorbelt.cs：墓碑吞噬者卡 ============
p = r'Assets\Resources\物体\杂项\Event_conveyorbelt.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = ('    [Range(0f, 1f)] public float kafeidou_chance = 0.6f;' + nl)
new = (old +
       nl +
       '    [Header("墓碑吞噬者")]' + nl +
       '    //场上有墓碑时，额外概率刷出的一次性墓碑吞噬者卡' + nl +
       '    public Card_data mubei_card;' + nl +
       '    [Range(0f, 1f)] public float mubei_chance = 0.6f;' + nl)
assert s.count(old) == 1, 'belt fields'
s = s.replace(old, new, 1)

old2 = ('                    //场上还有没被唤醒的植物：按概率额外补一张一次性咖啡豆卡' + nl +
        '                    if (kafeidou_card != null && global.plant_sleep_num > 0 && global.choose_nownum < 10 &&' + nl +
        '                        UnityEngine.Random.value < kafeidou_chance)' + nl +
        '                    {' + nl +
        '                        var c = create_card(kafeidou_card, true);' + nl +
        '                        if (c != null && c.is_once)' + nl +
        '                            global.plant_sleep_num = Mathf.Max(global.plant_sleep_num - 1, 0);' + nl +
        '                    }' + nl)
new2 = (old2 +
        nl +
        '                    //场上还有墓碑：按概率额外补一张一次性墓碑吞噬者卡' + nl +
        '                    if (mubei_card != null && global.tombstone_num > 0 && global.choose_nownum < 10 &&' + nl +
        '                        UnityEngine.Random.value < mubei_chance)' + nl +
        '                    {' + nl +
        '                        var m = create_card(mubei_card, true);' + nl +
        '                        if (m != null && m.is_once)' + nl +
        '                            global.tombstone_num = Mathf.Max(global.tombstone_num - 1, 0);' + nl +
        '                    }' + nl)
assert s.count(old2) == 1, 'belt spawn'
s = s.replace(old2, new2, 1)
write(p, s, enc, bom)
print('Event_conveyorbelt patched; braces', s.count('{'), s.count('}'))

# ============ 6) obj_conveyorbelt.prefab：接线 ============
p = r'Assets\Resources\物体\杂项\obj_conveyorbelt.prefab'
s = open(p, encoding='utf-8', errors='ignore').read()
if 'mubei_card' in s:
    print('prefab already wired')
else:
    old = '  kafeidou_chance: 0.6'
    assert s.count(old) == 1, ('prefab anchor', s.count(old))
    s = s.replace(old, old + '\n  mubei_card: {fileID: 11400000, guid: c4c289131df0245409b75e835c82d6da, type: 2}\n  mubei_chance: 0.6', 1)
    open(p, 'w', encoding='utf-8', newline='').write(s)
    print('prefab wired')

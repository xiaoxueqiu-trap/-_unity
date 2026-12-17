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

# ============ 1) Card_data：加权重 ============
p = r'Assets\Resources\文件ass\卡片数据\Card_data.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = ('    [Header("占格偏移（相对种植格，如加农炮填 (1,0) 表示占本格 + 右格）")]' + nl)
new = ('    [Header("传送带权重（同一场战斗里越大越容易出）")]' + nl +
       '    public int 权重 = 1;' + nl +
       nl +
       old)
assert s.count(old) == 1, 'card data anchor'
s = s.replace(old, new, 1)
write(p, s, enc, bom)
print('Card_data patched')

# ============ 2) Event_conveyorbelt：单卡 + 30% 补位 + 权重 ============
p = r'Assets\Resources\物体\杂项\Event_conveyorbelt.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'

old_fields = ('    [Header("咖啡豆")]' + nl +
              '    //场上有睡觉植物时，额外概率刷出的一次性咖啡豆卡' + nl +
              '    public Card_data kafeidou_card;' + nl +
              '    [Range(0f, 1f)] public float kafeidou_chance = 0.6f;' + nl +
              nl +
              '    [Header("墓碑吞噬者")]' + nl +
              '    //场上有墓碑时，额外概率刷出的一次性墓碑吞噬者卡' + nl +
              '    public Card_data mubei_card;' + nl +
              '    [Range(0f, 1f)] public float mubei_chance = 0.6f;' + nl)
new_fields = ('    [Header("补位卡（咖啡豆 / 墓碑吞噬者）")]' + nl +
              '    //场上有睡觉植物时可能刷出的一次性咖啡豆卡' + nl +
              '    public Card_data kafeidou_card;' + nl +
              '    //场上有墓碑时可能刷出的一次性墓碑吞噬者卡' + nl +
              '    public Card_data mubei_card;' + nl +
              '    //补位卡出卡概率：30% 出补位卡，没中则按权重抽本场植物' + nl +
              '    [Range(0f, 1f)] public float fix_card_chance = 0.3f;' + nl)
assert s.count(old_fields) == 1, 'belt fields'
s = s.replace(old_fields, new_fields, 1)

old_spawn = ('                if (global.choose_nownum < 10)' + nl +
             '                {' + nl +
             '                    create_card(global.fight_data.出场植物[UnityEngine.Random.Range(0, global.fight_data.出场植物.Length)], false);' + nl +
             nl +
             '                    //场上还有没被唤醒的植物：按概率额外补一张一次性咖啡豆卡' + nl +
             '                    if (kafeidou_card != null && global.plant_sleep_num > 0 && global.choose_nownum < 10 &&' + nl +
             '                        UnityEngine.Random.value < kafeidou_chance)' + nl +
             '                    {' + nl +
             '                        var c = create_card(kafeidou_card, true);' + nl +
             '                        if (c != null && c.is_once)' + nl +
             '                            global.plant_sleep_num = Mathf.Max(global.plant_sleep_num - 1, 0);' + nl +
             '                    }' + nl +
             nl +
             '                    //场上还有墓碑：按概率额外补一张一次性墓碑吞噬者卡' + nl +
             '                    if (mubei_card != null && global.tombstone_num > 0 && global.choose_nownum < 10 &&' + nl +
             '                        UnityEngine.Random.value < mubei_chance)' + nl +
             '                    {' + nl +
             '                        var m = create_card(mubei_card, true);' + nl +
             '                        if (m != null && m.is_once)' + nl +
             '                            global.tombstone_num = Mathf.Max(global.tombstone_num - 1, 0);' + nl +
             '                    }' + nl +
             '                }' + nl)
new_spawn = ('                if (global.choose_nownum < 10)' + nl +
             '                {' + nl +
             '                    var card = pick_card();' + nl +
             '                    if (card != null)' + nl +
             '                    {' + nl +
             '                        bool is_fix_card = card == kafeidou_card || card == mubei_card;' + nl +
             '                        var c = create_card(card, is_fix_card);' + nl +
             '                        if (c != null && c.is_once)' + nl +
             '                        {' + nl +
             '                            if (card == kafeidou_card)' + nl +
             '                                global.plant_sleep_num = Mathf.Max(global.plant_sleep_num - 1, 0);' + nl +
             '                            else if (card == mubei_card)' + nl +
             '                                global.tombstone_num = Mathf.Max(global.tombstone_num - 1, 0);' + nl +
             '                        }' + nl +
             '                    }' + nl +
             '                }' + nl)
assert s.count(old_spawn) == 1, 'belt spawn'
s = s.replace(old_spawn, new_spawn, 1)

# 插入抽卡方法（放在 create_card 前面）
anchor = '    //生成一张传送带卡片（is_once: 一次性卡，用掉就没了）' + nl
methods = ('    //每次只出一张卡：先判定 30% 的补位卡（咖啡豆 / 墓碑吞噬者），没中再按权重抽本场植物' + nl +
           '    private Card_data pick_card()' + nl +
           '    {' + nl +
           '        bool has_kafeidou = kafeidou_card != null && global.plant_sleep_num > 0;' + nl +
           '        bool has_mubei = mubei_card != null && global.tombstone_num > 0;' + nl +
           nl +
           '        if (has_kafeidou || has_mubei)' + nl +
           '        {' + nl +
           '            if (UnityEngine.Random.value < fix_card_chance)' + nl +
           '            {' + nl +
           '                //两个都符合就各占 50%，只有一个符合就必出它' + nl +
           '                if (has_kafeidou && has_mubei)' + nl +
           '                    return UnityEngine.Random.value < 0.5f ? kafeidou_card : mubei_card;' + nl +
           '                return has_kafeidou ? kafeidou_card : mubei_card;' + nl +
           '            }' + nl +
           '        }' + nl +
           '        return pick_weighted_card();' + nl +
           '    }' + nl +
           nl +
           '    //按 Card_data.权重 抽本场配置的植物（权重全为 0 时退回均匀随机）' + nl +
           '    private Card_data pick_weighted_card()' + nl +
           '    {' + nl +
           '        var pool = global.fight_data != null ? global.fight_data.出场植物 : null;' + nl +
           '        if (pool == null || pool.Length == 0)' + nl +
           '            return null;' + nl +
           nl +
           '        int total = 0;' + nl +
           '        for (int i = 0; i < pool.Length; i++)' + nl +
           '            if (pool[i] != null)' + nl +
           '                total += Mathf.Max(pool[i].权重, 0);' + nl +
           nl +
           '        if (total <= 0)' + nl +
           '            return pool[UnityEngine.Random.Range(0, pool.Length)];' + nl +
           nl +
           '        int r = UnityEngine.Random.Range(0, total);' + nl +
           '        for (int i = 0; i < pool.Length; i++)' + nl +
           '        {' + nl +
           '            if (pool[i] == null)' + nl +
           '                continue;' + nl +
           '            int w = Mathf.Max(pool[i].权重, 0);' + nl +
           '            if (r < w)' + nl +
           '                return pool[i];' + nl +
           '            r -= w;' + nl +
           '        }' + nl +
           '        return pool[pool.Length - 1];' + nl +
           '    }' + nl +
           nl)
assert s.count(anchor) == 1, 'belt method anchor'
s = s.replace(anchor, methods + anchor, 1)
write(p, s, enc, bom)
print('Event_conveyorbelt patched; braces', s.count('{'), s.count('}'))

# ============ 3) prefab：kafeidou_chance/mubei_chance -> fix_card_chance ============
p = r'Assets\Resources\物体\杂项\obj_conveyorbelt.prefab'
s = open(p, encoding='utf-8', errors='ignore').read()
s2 = s.replace('  kafeidou_chance: 0.6\n', '').replace('  mubei_chance: 0.6\n', '')
if 'fix_card_chance' not in s2:
    old = '  mubei_card: {fileID: 11400000, guid: c4c289131df0245409b75e835c82d6da, type: 2}'
    assert s2.count(old) == 1, 'prefab anchor'
    s2 = s2.replace(old, old + '\n  fix_card_chance: 0.3', 1)
open(p, 'w', encoding='utf-8', newline='').write(s2)
print('prefab updated')

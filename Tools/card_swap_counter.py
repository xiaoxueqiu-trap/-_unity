P = r'Assets\Resources\物体\卡片\cardfightparent.cs'
raw = open(P, 'rb').read()
s = raw.decode('utf-8-sig')
bom = raw[:3] == b'\xef\xbb\xbf'
nl = '\r\n' if '\r\n' in s else '\n'

# 1) 新增换卡同步计数的方法（放在 random_card_set 前面）
anchor = '    public void random_card_set(bool chongzhi_card_data = true)' + nl
helper = ('    //一次性补位卡换卡时同步计数：换卡前这张卡占着名额就先还回去，换卡后又占名额再扣掉' + nl +
          '    public void card_data_change_count(Card_data old_data, Card_data new_data)' + nl +
          '    {' + nl +
          '        if (!is_once)' + nl +
          '            return;' + nl +
          nl +
          '        if (old_data != null)' + nl +
          '        {' + nl +
          '            if (old_data.植物名字 == "咖啡豆")' + nl +
          '                global.plant_sleep_num += 1;' + nl +
          '            else if (old_data.植物名字 == "墓碑吞噬者")' + nl +
          '                global.tombstone_num += 1;' + nl +
          '        }' + nl +
          nl +
          '        if (new_data != null)' + nl +
          '        {' + nl +
          '            if (new_data.植物名字 == "咖啡豆")' + nl +
          '                global.plant_sleep_num -= 1;' + nl +
          '            else if (new_data.植物名字 == "墓碑吞噬者")' + nl +
          '                global.tombstone_num -= 1;' + nl +
          '        }' + nl +
          '    }' + nl +
          nl)
assert s.count(anchor) == 1, 'random_card_set anchor'
s = s.replace(anchor, helper + anchor, 1)

# 2) random_card_set 里换卡前调用
old = ('            var _card_data = cards[Random.Range(0, cards.Count)];' + nl +
       '            cards.Clear();' + nl +
       '            default_carddata(_card_data,null);' + nl)
new = ('            var _card_data = cards[Random.Range(0, cards.Count)];' + nl +
       '            cards.Clear();' + nl +
       '            //一次性卡换卡：把旧卡占的补位名额还回去，再按新卡扣（咖啡豆 / 墓碑吞噬者）' + nl +
       '            card_data_change_count(card_data, _card_data);' + nl +
       '            default_carddata(_card_data,null);' + nl)
assert s.count(old) == 1, 'random_card_set body'
s = s.replace(old, new, 1)

# 3) return_normal_card 里还原前调用
old2 = ('    public void return_normal_card()' + nl +
        '    {' + nl +
        '        default_carddata(normal_card_data, normal_zombie_data);' + nl)
new2 = ('    public void return_normal_card()' + nl +
        '    {' + nl +
        '        //一次性卡还原：同样同步补位计数' + nl +
        '        card_data_change_count(card_data, normal_card_data);' + nl +
        '        default_carddata(normal_card_data, normal_zombie_data);' + nl)
assert s.count(old2) == 1, 'return_normal_card'
s = s.replace(old2, new2, 1)

d = s.encode('utf-8')
if bom:
    d = b'\xef\xbb\xbf' + d
open(P, 'wb').write(d)
print('cardfightparent patched; braces', s.count('{'), s.count('}'), 'lines', len(s.split(nl)))

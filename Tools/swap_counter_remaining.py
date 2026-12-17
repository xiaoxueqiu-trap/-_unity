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

# 1) cardfightparent：僵尸分支补同步
p = r'Assets\Resources\物体\卡片\cardfightparent.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = ('            var _zombie_data = zombie_cards[Random.Range(0, zombie_cards.Count)];' + nl +
       '            zombie_cards.Clear();' + nl +
       '            default_carddata(null,_zombie_data);' + nl)
new = ('            var _zombie_data = zombie_cards[Random.Range(0, zombie_cards.Count)];' + nl +
       '            zombie_cards.Clear();' + nl +
       '            //一次性卡换成僵尸卡：旧卡占的补位名额还回去' + nl +
       '            card_data_change_count(card_data, null);' + nl +
       '            default_carddata(null,_zombie_data);' + nl)
assert s.count(old) == 1, 'zombie branch'
s = s.replace(old, new, 1)
write(p, s, enc, bom)
print('cardfightparent zombie branch patched; braces', s.count('{'), s.count('}'))

# 2) Event_boss6：换卡前同步
p = r'Assets\Resources\物体\boss\第4期\莉莉白\Event_boss6.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = ('            var data = change_card[UnityEngine.Random.Range(0, change_card.Length)];' + nl +
       '            card.default_carddata(data, null);' + nl)
new = ('            var data = change_card[UnityEngine.Random.Range(0, change_card.Length)];' + nl +
       '            //一次性卡换卡：把旧卡占的补位名额还回去，再按新卡扣（咖啡豆 / 墓碑吞噬者）' + nl +
       '            card.card_data_change_count(card.card_data, data);' + nl +
       '            card.default_carddata(data, null);' + nl)
assert s.count(old) == 1, 'boss6 swap'
s = s.replace(old, new, 1)
write(p, s, enc, bom)
print('Event_boss6 patched; braces', s.count('{'), s.count('}'))

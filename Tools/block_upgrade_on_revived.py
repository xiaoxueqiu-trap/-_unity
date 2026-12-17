import os

def read(p):
    b = open(p, 'rb').read()
    bom = b[:3] == b'\xef\xbb\xbf'
    try:
        s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
    except Exception:
        s = b.decode('gb18030'); enc = 'gb18030'
    sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
    return s.replace(sep, '\n'), enc, bom, sep

def write(p, t, enc, bom, sep):
    out = t.replace('\n', sep)
    data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
    if bom and enc == 'utf-8-sig':
        data = b'\xef\xbb\xbf' + data
    open(p, 'wb').write(data)

# ---------- Event_plantwillset.cs ----------
p = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'Event_plantwillset.cs' in fs:
        p = os.path.join(dp, 'Event_plantwillset.cs')
        break
t, enc, bom, sep = read(p)
b0 = (t.count('{'), t.count('}'))

old1 = '''                                    if (fuhuoplant[i].carddata.植物类型 == card_data.植物类型)
                                    {
                                        longqiujun_plant = fuhuoplant[i];
                                        haveplant = -1;
                                        break;
                                    }'''
new1 = '''                                    if (fuhuoplant[i].carddata.植物类型 == card_data.植物类型)
                                    {
                                        //紫卡（有前提更换的植物）不能种在复活状态的植物上升级
                                        if (!string.IsNullOrEmpty(card_data.前提更换的植物) &&
                                            fuhuoplant[i].carddata.植物名字 != card_data.植物名字)
                                            continue;

                                        longqiujun_plant = fuhuoplant[i];
                                        haveplant = -1;
                                        break;
                                    }'''
assert t.count(old1) == 1, ('willset fuhuo loop', t.count(old1))
t = t.replace(old1, new1, 1)

old2 = '''                                        if (plant_match(_cell_list[_pi], card_data.前提更换的植物, card_data.前提更换的类型))
                                        {
                                            _found = _cell_list[_pi];
                                            break;
                                        }'''
new2 = '''                                        //紫卡（有前提更换的植物）不能把复活状态的植物当作升级目标
                                        if (!string.IsNullOrEmpty(card_data.前提更换的植物) &&
                                            _cell_list[_pi].longqiujun_skill)
                                            continue;
                                        if (plant_match(_cell_list[_pi], card_data.前提更换的植物, card_data.前提更换的类型))
                                        {
                                            _found = _cell_list[_pi];
                                            break;
                                        }'''
assert t.count(old2) == 1, ('willset upgrade target', t.count(old2))
t = t.replace(old2, new2, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
write(p, t, enc, bom, sep)
print('Event_plantwillset patched', b0, '->', b1)

# ---------- cardfightparent.cs ----------
p2 = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'cardfightparent.cs' in fs:
        p2 = os.path.join(dp, 'cardfightparent.cs')
        break
t2, enc2, bom2, sep2 = read(p2)
b2 = (t2.count('{'), t2.count('}'))

old3 = '''    private bool is_pre_plant(plantparent q)
    {
        if (q == null || q.carddata == null)
            return false;
        if (card_data == null)
            return false;'''
new3 = '''    private bool is_pre_plant(plantparent q)
    {
        if (q == null || q.carddata == null)
            return false;
        if (card_data == null)
            return false;
        //紫卡（有前提更换的植物）不能把复活状态的植物当作升级目标
        if (q.longqiujun_skill && !string.IsNullOrEmpty(card_data.前提更换的植物))
            return false;'''
assert t2.count(old3) == 1, ('is_pre_plant', t2.count(old3))
t2 = t2.replace(old3, new3, 1)

b3 = (t2.count('{'), t2.count('}'))
assert b3[0] - b2[0] == b3[1] - b2[1], (b2, b3)
write(p2, t2, enc2, bom2, sep2)
print('cardfightparent patched', b2, '->', b3)

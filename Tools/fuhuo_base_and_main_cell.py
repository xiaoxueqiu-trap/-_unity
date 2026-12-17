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

def find_file(name):
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if name in fs:
            return os.path.join(dp, name)
    raise Exception('not found: ' + name)

# ---------- 1) Event_terrain.cs: 底座复活前先看格子上有没有其他活植物 ----------
p = find_file('Event_terrain.cs')
t, enc, bom, sep = read(p)
b0 = (t.count('{'), t.count('}'))

old = '''            else if (layer == FUHUO_零类)
            {
                if (has_base)
                    return false;
                //水上若有特殊地形植物梦魂，先复活它而不是底座
                if (obs == mood.水 && info.fuhuo_obj[cell.x - 1][FUHUO_特殊地形] != null)
                    return false;
            }'''
new = '''            else if (layer == FUHUO_零类)
            {
                if (has_base)
                    return false;
                //底座上面已有其他活着的植物（猫尾草等特殊地形植物、本体植物等）时，底座不能复活
                if (info.plants[cell.x - 1].Count > 0 || info.teshu_plant[cell.x - 1].Count > 0)
                    return false;
                //水上若有特殊地形植物梦魂，先复活它而不是底座
                if (obs == mood.水 && info.fuhuo_obj[cell.x - 1][FUHUO_特殊地形] != null)
                    return false;
            }'''
assert t.count(old) == 1, ('terrain 零类', t.count(old))
t = t.replace(old, new, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
write(p, t, enc, bom, sep)
print('Event_terrain patched', b0, '->', b1)

# ---------- 2) Event_plantwillset.cs: 多格梦魂种植复活只认主格 ----------
p = find_file('Event_plantwillset.cs')
t, enc, bom, sep = read(p)
b0 = (t.count('{'), t.count('}'))

old = '''                                        //紫卡（有前提更换的植物）不能种在复活状态的植物上升级
                                        if (!string.IsNullOrEmpty(card_data.前提更换的植物) &&
                                            fuhuoplant[i].carddata.植物名字 != card_data.植物名字)
                                            continue;

                                        longqiujun_plant = fuhuoplant[i];'''
new = '''                                        //紫卡（有前提更换的植物）不能种在复活状态的植物上升级
                                        if (!string.IsNullOrEmpty(card_data.前提更换的植物) &&
                                            fuhuoplant[i].carddata.植物名字 != card_data.植物名字)
                                            continue;

                                        //多格梦魂（如玉米加农炮）种植复活只认主格，副格不能种
                                        if (fuhuoplant[i].fuhuo_pos != temp_grasspos)
                                            continue;

                                        longqiujun_plant = fuhuoplant[i];'''
assert t.count(old) == 1, ('willset lookup', t.count(old))
t = t.replace(old, new, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
write(p, t, enc, bom, sep)
print('Event_plantwillset patched', b0, '->', b1)

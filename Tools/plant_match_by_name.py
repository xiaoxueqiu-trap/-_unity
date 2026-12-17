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

# ---------- 1) plantwillset：plant_match 优先按名字 ----------
p = r'Assets\Resources\物体\控制\Event_plantwillset.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = ('    private bool plant_match(plantparent plant, string name, Card_data.plant_zhonglei type)' + nl +
       '    {' + nl +
       '        if (plant == null || plant.carddata == null)' + nl +
       '            return false;' + nl +
       '        return plant.carddata.植物名字 == name || plant.carddata.植物类型 == type;' + nl +
       '    }' + nl)
new = ('    private bool plant_match(plantparent plant, string name, Card_data.plant_zhonglei type)' + nl +
       '    {' + nl +
       '        if (plant == null || plant.carddata == null)' + nl +
       '            return false;' + nl +
       '        //填了名字就只认名字（避免"类型"匹配把别的植物也算进来），没填名字才按类型' + nl +
       '        if (!string.IsNullOrEmpty(name))' + nl +
       '            return plant.carddata.植物名字 == name;' + nl +
       '        return type != Card_data.plant_zhonglei.无 && plant.carddata.植物类型 == type;' + nl +
       '    }' + nl)
assert s.count(old) == 1, ('plant_match', s.count(old))
s = s.replace(old, new, 1)
write(p, s, enc, bom)
print('plant_match patched')

# ---------- 2) cardfightparent ----------
p = r'Assets\Resources\物体\卡片\cardfightparent.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'

# 2.1 occupy_ready 里的匹配：优先名字
old1 = ('            bool has = false;' + nl +
        '            var info = global.terrain.terrain_infos[c.y - 1];' + nl +
        '            for (int j = 0; j < info.plants[c.x - 1].Count && !has; j++)' + nl +
        '            {' + nl +
        '                var q = info.plants[c.x - 1][j];' + nl +
        '                if (q != null && q.carddata != null &&' + nl +
        '                    (q.carddata.植物名字 == card_data.前提更换的植物 || q.carddata.植物类型 == card_data.前提更换的类型))' + nl +
        '                    has = true;' + nl +
        '            }' + nl +
        '            for (int j = 0; j < info.teshu_plant[c.x - 1].Count && !has; j++)' + nl +
        '            {' + nl +
        '                var q = info.teshu_plant[c.x - 1][j];' + nl +
        '                if (q != null && q.carddata != null &&' + nl +
        '                    (q.carddata.植物名字 == card_data.前提更换的植物 || q.carddata.植物类型 == card_data.前提更换的类型))' + nl +
        '                    has = true;' + nl +
        '            }' + nl)
new1 = ('            bool has = false;' + nl +
        '            var info = global.terrain.terrain_infos[c.y - 1];' + nl +
        '            for (int j = 0; j < info.plants[c.x - 1].Count && !has; j++)' + nl +
        '                has = is_pre_plant(info.plants[c.x - 1][j]);' + nl +
        '            for (int j = 0; j < info.teshu_plant[c.x - 1].Count && !has; j++)' + nl +
        '                has = is_pre_plant(info.teshu_plant[c.x - 1][j]);' + nl)
assert s.count(old1) == 1, ('occupy_ready body', s.count(old1))
s = s.replace(old1, new1, 1)

# 2.2 加 is_pre_plant 判定，并替换 is_huan 里的 || 匹配
old2 = ('    //多格升级卡：以植物所在主格为起点，检查每一格是否都有前提植物（如玉米加农炮要两格都是玉米投手）' + nl)
new2 = ('    //这张卡的前提植物判定：填了名字只认名字，没填名字才按类型' + nl +
        '    private bool is_pre_plant(plantparent q)' + nl +
        '    {' + nl +
        '        if (q == null || q.carddata == null)' + nl +
        '            return false;' + nl +
        '        if (card_data == null)' + nl +
        '            return false;' + nl +
        '        if (!string.IsNullOrEmpty(card_data.前提更换的植物))' + nl +
        '            return q.carddata.植物名字 == card_data.前提更换的植物;' + nl +
        '        return card_data.前提更换的类型 != Card_data.plant_zhonglei.无 &&' + nl +
        '               q.carddata.植物类型 == card_data.前提更换的类型;' + nl +
        '    }' + nl +
        nl +
        '    //多格升级卡：以植物所在主格为起点，检查每一格是否都有前提植物（如玉米加农炮要两格都是玉米投手）' + nl)
assert s.count(old2) == 1
s = s.replace(old2, new2, 1)

old3 = ('                                if (p.carddata.植物名字 == card_data.前提更换的植物 || p.carddata.植物类型 == card_data.前提更换的类型)' + nl +
        '                                    is_huan = true;' + nl)
new3 = ('                                if (is_pre_plant(p))' + nl +
        '                                    is_huan = true;' + nl)
assert s.count(old3) == 1, ('is_huan', s.count(old3))
s = s.replace(old3, new3, 1)

write(p, s, enc, bom)
print('cardfightparent patched; braces', s.count('{'), s.count('}'))

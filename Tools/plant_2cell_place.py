import os, re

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

# ================= 1) Card_data =================
p = r'Assets\Resources\文件ass\卡片数据\Card_data.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = '    public bool 瓦片上植物;' + nl
new = ('    public bool 瓦片上植物;' + nl +
       '    [Header("占格偏移（相对种植格，如加农炮填 (1,0) 表示占本格 + 右格）")]' + nl +
       '    public Vector2Int[] 占用格偏移 = new Vector2Int[0];' + nl)
assert s.count(old) == 1, (p, 'anchor')
s = s.replace(old, new, 1)
write(p, s, enc, bom)
print('Card_data patched')

# ================= 2) Event_plantwillset =================
p = r'Assets\Resources\物体\控制\Event_plantwillset.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'

# 2.1 字段
old = '    private Vector3Int temp_grasspos;' + nl
new = ('    private Vector3Int temp_grasspos;' + nl +
       '    //本次升级要替换掉的植物（多格升级卡，比如玉米加农炮要吃两棵玉米投手）' + nl +
       '    private List<plantparent> replace_plants = new List<plantparent>();' + nl)
assert s.count(old) == 1, 'field'
s = s.replace(old, new, 1)

# 2.2 辅助方法（插到 set_plant 前面）
helpers = (
    '    //卡牌占的格子：主格 + 偏移' + nl +
    '    private List<Vector3Int> occupy_cells(Vector3Int main_pos)' + nl +
    '    {' + nl +
    '        var cells = new List<Vector3Int>();' + nl +
    '        cells.Add(main_pos);' + nl +
    '        if (card_data != null && card_data.占用格偏移 != null)' + nl +
    '        {' + nl +
    '            for (int i = 0; i < card_data.占用格偏移.Length; i++)' + nl +
    '                cells.Add(new Vector3Int(main_pos.x + card_data.占用格偏移[i].x,' + nl +
    '                                         main_pos.y + card_data.占用格偏移[i].y, 0));' + nl +
    '        }' + nl +
    '        return cells;' + nl +
    '    }' + nl +
    nl +
    '    private static bool cell_valid(Vector3Int p)' + nl +
    '    {' + nl +
    '        return p.x >= 1 && p.x <= 9 && p.y >= 1 && p.y <= global.本关行数;' + nl +
    '    }' + nl +
    nl +
    '    //某格里的植物（普通 + 水上/瓦片），过滤空' + nl +
    '    private static void cell_plants(Vector3Int p, List<plantparent> out_list)' + nl +
    '    {' + nl +
    '        if (!cell_valid(p))' + nl +
    '            return;' + nl +
    '        var info = global.terrain.terrain_infos[p.y - 1];' + nl +
    '        for (int i = 0; i < info.plants[p.x - 1].Count; i++)' + nl +
    '        {' + nl +
    '            var plant = info.plants[p.x - 1][i];' + nl +
    '            if (plant != null)' + nl +
    '                out_list.Add(plant);' + nl +
    '        }' + nl +
    '        for (int i = 0; i < info.teshu_plant[p.x - 1].Count; i++)' + nl +
    '        {' + nl +
    '            var plant = info.teshu_plant[p.x - 1][i];' + nl +
    '            if (plant != null)' + nl +
    '                out_list.Add(plant);' + nl +
    '        }' + nl +
    '    }' + nl +
    nl +
    '    private bool plant_match(plantparent plant, string name, Card_data.plant_zhonglei type)' + nl +
    '    {' + nl +
    '        if (plant == null || plant.carddata == null)' + nl +
    '            return false;' + nl +
    '        return plant.carddata.植物名字 == name || plant.carddata.植物类型 == type;' + nl +
    '    }' + nl +
    nl)
anchor = '    private plantparent set_plant(Vector3 real_pos, bool is_in_water, bool is_sleep = false, bool use_sleep = false)' + nl
assert anchor in s, 'set_plant anchor'
s = s.replace(anchor, helpers + anchor, 1)

# 2.3 升级卡判定：改成按格判定
old_up = ('                            // 2) 升级卡：找目标，找到算成功，找不到才算失败' + nl +
          '                            else if (card_data.前提更换的类型 != Card_data.plant_zhonglei.无)' + nl +
          '                            {' + nl +
          '                                haveplant = 1;' + nl +
          '                                foreach (var plant in plants)' + nl +
          '                                {' + nl +
          '                                    if (plant == null)' + nl +
          '                                        continue;' + nl +
          '                                    if (card_data.前提更换的植物 == plant.carddata.植物名字 ||' + nl +
          '                                        card_data.前提更换的类型 == plant.carddata.植物类型)' + nl +
          '                                    {' + nl +
          '                                        if (plant is Event_yumitoushou y && !y.other_yumi)' + nl +
          '                                            continue;' + nl +
          '                                        haveplant = -1;' + nl +
          '                                        mainplant = plant;' + nl +
          '                                        break;' + nl +
          '                                    }' + nl +
          '                                }' + nl +
          '                            }' + nl)
new_up = ('                            // 2) 升级卡：按"占格"逐格找目标，每一格都要有才能升级（如玉米加农炮要两格都是玉米投手）' + nl +
          '                            else if (card_data.前提更换的类型 != Card_data.plant_zhonglei.无)' + nl +
          '                            {' + nl +
          '                                haveplant = 1;' + nl +
          '                                replace_plants.Clear();' + nl +
          nl +
          '                                var _cells = occupy_cells(temp_grasspos);' + nl +
          '                                bool _all_ok = true;' + nl +
          '                                for (int _ci = 0; _ci < _cells.Count; _ci++)' + nl +
          '                                {' + nl +
          '                                    var _cell = _cells[_ci];' + nl +
          '                                    if (!cell_valid(_cell))' + nl +
          '                                    {' + nl +
          '                                        _all_ok = false;' + nl +
          '                                        break;' + nl +
          '                                    }' + nl +
          nl +
          '                                    var _cell_list = new List<plantparent>();' + nl +
          '                                    cell_plants(_cell, _cell_list);' + nl +
          nl +
          '                                    plantparent _found = null;' + nl +
          '                                    for (int _pi = 0; _pi < _cell_list.Count; _pi++)' + nl +
          '                                    {' + nl +
          '                                        if (plant_match(_cell_list[_pi], card_data.前提更换的植物, card_data.前提更换的类型))' + nl +
          '                                        {' + nl +
          '                                            _found = _cell_list[_pi];' + nl +
          '                                            break;' + nl +
          '                                        }' + nl +
          '                                    }' + nl +
          nl +
          '                                    if (_found == null)' + nl +
          '                                    {' + nl +
          '                                        _all_ok = false;' + nl +
          '                                        break;' + nl +
          '                                    }' + nl +
          '                                    replace_plants.Add(_found);' + nl +
          '                                }' + nl +
          nl +
          '                                if (_all_ok && replace_plants.Count > 0)' + nl +
          '                                {' + nl +
          '                                    haveplant = -1;' + nl +
          '                                    mainplant = replace_plants[0];' + nl +
          '                                }' + nl +
          '                                else' + nl +
          '                                    replace_plants.Clear();' + nl +
          '                            }' + nl)
assert s.count(old_up) == 1, ('upgrade branch', s.count(old_up))
s = s.replace(old_up, new_up, 1)

# 2.4 多格普通卡：其余格子必须空
old_chk = ('                        //透明' + nl)
new_chk = ('                        //多格卡（非升级卡）：其余占格必须空着' + nl +
           '                        if (card_data.占用格偏移 != null && card_data.占用格偏移.Length > 0 &&' + nl +
           '                            card_data.前提更换的类型 == Card_data.plant_zhonglei.无)' + nl +
           '                        {' + nl +
           '                            for (int _ci = 1; _ci < occupy_cells(temp_grasspos).Count; _ci++)' + nl +
           '                            {' + nl +
           '                                var _cell = occupy_cells(temp_grasspos)[_ci];' + nl +
           '                                if (!cell_valid(_cell))' + nl +
           '                                {' + nl +
           '                                    obstancle_text = "这里放不下";' + nl +
           '                                    haveplant = 1;' + nl +
           '                                    break;' + nl +
           '                                }' + nl +
           '                                var _cinfo = global.terrain.terrain_infos[_cell.y - 1];' + nl +
           '                                if (_cinfo.plants[_cell.x - 1].Count > 0 || _cinfo.teshu_plant[_cell.x - 1].Count > 0 ||' + nl +
           '                                    _cinfo.heye[_cell.x - 1].Count > 0 || _cinfo.huapen[_cell.x - 1].Count > 0)' + nl +
           '                                {' + nl +
           '                                    obstancle_text = "旁边那格已经有植物了";' + nl +
           '                                    haveplant = 1;' + nl +
           '                                    break;' + nl +
           '                                }' + nl +
           '                            }' + nl +
           '                            if (haveplant != 0)' + nl +
           '                                break;' + nl +
           '                        }' + nl +
           nl +
           '                        //透明' + nl)
assert s.count(old_chk) == 1, ('check anchor', s.count(old_chk))
s = s.replace(old_chk, new_chk, 1)

# 2.5 两处销毁逻辑：改成销毁所有匹配到的植物
old_destroy = ('                                    if (card_data.更换的植物是否消失)' + nl +
               '                                    {' + nl +
               '                                        if (mainplant is Event_yumitoushou y)' + nl +
               '                                        {' + nl +
               '                                            if (y.other_yumi)' + nl +
               '                                            {' + nl +
               '                                                Destroy(y.other_yumi);' + nl +
               '                                            }' + nl +
               '                                        }' + nl +
               nl +
               '                                        Destroy(mainplant.gameObject);' + nl +
               '                                    }' + nl)
new_destroy = ('                                    if (card_data.更换的植物是否消失)' + nl +
               '                                    {' + nl +
               '                                        //多格升级卡：把每一格里匹配到的植物都清掉（如两棵玉米投手一起消失）' + nl +
               '                                        for (int _ri = 0; _ri < replace_plants.Count; _ri++)' + nl +
               '                                        {' + nl +
               '                                            if (replace_plants[_ri] != null)' + nl +
               '                                                Destroy(replace_plants[_ri].gameObject);' + nl +
               '                                        }' + nl +
               '                                        replace_plants.Clear();' + nl +
               '                                    }' + nl)
n = s.count(old_destroy)
print('destroy blocks found:', n)
assert n >= 1, 'destroy block'
s = s.replace(old_destroy, new_destroy)

write(p, s, enc, bom)
print('Event_plantwillset patched; braces', s.count('{'), s.count('}'))

# ================= 3) cardfightparent =================
p = r'Assets\Resources\物体\卡片\cardfightparent.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'

# 3.1 helper：多格升级卡是否凑齐
helper = (
    '    //多格升级卡：以植物所在主格为起点，检查每一格是否都有前提植物（如玉米加农炮要两格都是玉米投手）' + nl +
    '    private bool occupy_ready(plantparent p)' + nl +
    '    {' + nl +
    '        if (card_data == null || card_data.占用格偏移 == null || card_data.占用格偏移.Length == 0)' + nl +
    '            return true;' + nl +
    nl +
    '        var main_pos = p.temp_grasspos;' + nl +
    '        for (int i = 0; i < card_data.占用格偏移.Length; i++)' + nl +
    '        {' + nl +
    '            var c = new Vector3Int(main_pos.x + card_data.占用格偏移[i].x,' + nl +
    '                                   main_pos.y + card_data.占用格偏移[i].y, 0);' + nl +
    '            if (c.x < 1 || c.x > 9 || c.y < 1 || c.y > global.本关行数)' + nl +
    '                return false;' + nl +
    nl +
    '            bool has = false;' + nl +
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
    '            }' + nl +
    '            if (!has)' + nl +
    '                return false;' + nl +
    '        }' + nl +
    '        return true;' + nl +
    '    }' + nl +
    nl)
anchor = '    // Update is called once per frame' + nl
assert anchor in s, 'update anchor'
s = s.replace(anchor, helper + anchor, 1)

# 3.2 替换玉米特判
old_blk = ('                            if(is_huan)' + nl +
           '                            {' + nl +
           '                                if (p is Event_yumitoushou y)' + nl +
           '                                {' + nl +
           '                                    if (y.other_yumi)' + nl +
           '                                    {' + nl +
           '                                        is_black = false;' + nl +
           '                                        break;' + nl +
           '                                    }' + nl +
           '                                }' + nl +
           '                                else' + nl +
           '                                {' + nl +
           '                                    is_black = false;' + nl +
           '                                    break;' + nl +
           '                                }' + nl +
           '                            }' + nl)
new_blk = ('                            if (is_huan)' + nl +
           '                            {' + nl +
           '                                //多格升级卡（如玉米加农炮）：每一格都要有前提植物才算可用' + nl +
           '                                if (occupy_ready(p))' + nl +
           '                                {' + nl +
           '                                    is_black = false;' + nl +
           '                                    break;' + nl +
           '                                }' + nl +
           '                            }' + nl)
assert s.count(old_blk) == 1, ('black block', s.count(old_blk))
s = s.replace(old_blk, new_blk, 1)

write(p, s, enc, bom)
print('cardfightparent patched; braces', s.count('{'), s.count('}'))

import re

P = r'Assets\Resources\物体\控制\Event_plantwillset.cs'
raw = open(P, 'rb').read()
s = raw.decode('gb18030')
NL = '\r\n'

lines = s.split(NL)
old_block = NL.join(lines[319:384])   # 320..384 (1-based) -> indexes 319..383

new_lines = [
'                        if (plants.Count > 0)',
'                        {',
'                            // 1) 咖啡豆：只能种在睡觉中的一类植物上；同格已有咖啡豆则不能种',
'                            if (card_data.植物名字 == "咖啡豆")',
'                            {',
'                                haveplant = 1;',
'                                bool blocked = false;',
'                                foreach (var plant in plants)',
'                                {',
'                                    if (plant == null)',
'                                        continue;',
'                                    if (plant.carddata.植物名字 == "咖啡豆" ||',
'                                        card_data.不能种在某种植物上 == plant.carddata.植物名字 ||',
'                                        card_data.不能种在某种类型上 == plant.carddata.植物类型)',
'                                    {',
'                                        blocked = true;',
'                                        break;',
'                                    }',
'                                }',
'                                if (!blocked)',
'                                {',
'                                    foreach (var plant in plants)',
'                                    {',
'                                        if (plant == null)',
'                                            continue;',
'                                        if (plant.sleep && plant.carddata.植物类型 == card_data.前提更换的类型)',
'                                        {',
'                                            haveplant = -1;',
'                                            mainplant = plant;',
'                                            break;',
'                                        }',
'                                    }',
'                                }',
'                            }',
'                            // 2) 升级卡：找目标，找到算成功，找不到才算失败',
'                            else if (card_data.前提更换的类型 != Card_data.plant_zhonglei.无)',
'                            {',
'                                haveplant = 1;',
'                                foreach (var plant in plants)',
'                                {',
'                                    if (plant == null)',
'                                        continue;',
'                                    if (card_data.前提更换的植物 == plant.carddata.植物名字 ||',
'                                        card_data.前提更换的类型 == plant.carddata.植物类型)',
'                                    {',
'                                        if (plant is Event_yumitoushou y && !y.other_yumi)',
'                                            continue;',
'                                        haveplant = -1;',
'                                        mainplant = plant;',
'                                        break;',
'                                    }',
'                                }',
'                            }',
'                            // 3) 普通卡：只看卡面的不能种在某种植物/类型上',
'                            else',
'                            {',
'                                foreach (var plant in plants)',
'                                {',
'                                    if (plant == null)',
'                                        continue;',
'                                    if (card_data.不能种在某种植物上 == plant.carddata.植物名字)',
'                                    {',
'                                        haveplant = 1;',
'                                        break;',
'                                    }',
'                                    if (card_data.不能种在某种类型上 == plant.carddata.植物类型)',
'                                    {',
'                                        haveplant = 1;',
'                                        break;',
'                                    }',
'                                }',
'                            }',
'                        }',
]
new_block = NL.join(new_lines)

assert s.count(old_block) == 1, s.count(old_block)
s2 = s.replace(old_block, new_block)
open(P, 'wb').write(s2.encode('gb18030'))
print('patched, lines', len(s2.split(NL)))

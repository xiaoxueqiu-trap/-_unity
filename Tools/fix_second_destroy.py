P = r'Assets\Resources\物体\控制\Event_plantwillset.cs'
raw = open(P, 'rb').read()
enc = None
for e in ('utf-8-sig', 'gb18030'):
    try:
        s = raw.decode(e); enc = e; break
    except Exception:
        pass
bom = raw[:3] == b'\xef\xbb\xbf'
nl = '\r\n' if '\r\n' in s else '\n'

old = ('                                if (card_data.更换的植物是否消失)' + nl +
       '                                {' + nl +
       '                                    if (mainplant is Event_yumitoushou y)' + nl +
       '                                    {' + nl +
       '                                        if (y.other_yumi)' + nl +
       '                                        {' + nl +
       '                                            Destroy(y.other_yumi);' + nl +
       '                                        }' + nl +
       '                                    }' + nl +
       nl +
       '                                    Destroy(mainplant.gameObject);' + nl +
       '                                }' + nl)
new = ('                                if (card_data.更换的植物是否消失)' + nl +
       '                                {' + nl +
       '                                    //多格升级卡：把每一格里匹配到的植物都清掉（如两棵玉米投手一起消失）' + nl +
       '                                    for (int _ri = 0; _ri < replace_plants.Count; _ri++)' + nl +
       '                                    {' + nl +
       '                                        if (replace_plants[_ri] != null)' + nl +
       '                                            Destroy(replace_plants[_ri].gameObject);' + nl +
       '                                    }' + nl +
       '                                    replace_plants.Clear();' + nl +
       '                                }' + nl)
assert s.count(old) == 1, s.count(old)
s = s.replace(old, new, 1)

d = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
if bom and enc == 'utf-8-sig':
    d = b'\xef\xbb\xbf' + d
open(P, 'wb').write(d)
print('second destroy block patched; braces', s.count('{'), s.count('}'))

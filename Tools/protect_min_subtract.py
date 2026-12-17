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

p = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'Event_fightcontrol.cs' in fs:
        p = os.path.join(dp, 'Event_fightcontrol.cs')
        break
t, enc, bom, sep = read(p)
b0 = (t.count('{'), t.count('}'))

old = '''            //所有路都在丢车保护里：所有路的保护剩余波数一直 -1，直到有路可出
            int protect_guard = 0;
            while (save_z.Count == 0 && protect_guard < 8)
            {
                protect_guard++;
                mower_protect_tick();
                for (var i = 0; i < global.zombie_data_all.Count; i++)
                {
                    var _data = global.zombie_data_all[i];
                    if (global.comes >= _data.出怪等级 && global.flag >= _data.出现旗帜 && zombie_has_lane(_data))
                        save_z.Add(_data);
                }
            }

            if (save_z.Count == 0)
                break;   //真的没有能出的僵尸，跳过这一波'''

new = '''            //所有路都在丢车保护里：直接减去所有行里"剩余保护波数的最小值"，
            //一次性跳到至少有一条路解禁的那一波（减最小值等价于连续 -1 到解禁，但不用一格格减）
            int protect_guard = 0;
            while (save_z.Count == 0 && protect_guard < 4)
            {
                protect_guard++;

                int min_protect = int.MaxValue;
                if (mower_protect != null)
                {
                    for (int i = 0; i < mower_protect.Length; i++)
                        if (mower_protect[i] > 0 && mower_protect[i] < min_protect)
                            min_protect = mower_protect[i];
                }

                //没有在保护中的路：说明是地形/僵尸类型不匹配，减保护也没用
                if (min_protect == int.MaxValue)
                    break;

                for (int i = 0; i < mower_protect.Length; i++)
                    if (mower_protect[i] > 0)
                        mower_protect[i] -= min_protect;

                //重新收集抽取池
                for (var i = 0; i < global.zombie_data_all.Count; i++)
                {
                    var _data = global.zombie_data_all[i];
                    if (global.comes >= _data.出怪等级 && global.flag >= _data.出现旗帜 && zombie_has_lane(_data))
                        save_z.Add(_data);
                }
            }

            if (save_z.Count == 0)
                break;   //真的没有能出的僵尸，跳过这一波'''

assert t.count(old) == 1, t.count(old)
t = t.replace(old, new, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
write(p, t, enc, bom, sep)
print('min-protect subtraction applied; braces', b0, '->', b1)

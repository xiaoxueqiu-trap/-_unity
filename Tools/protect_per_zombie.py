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

# ---------- 1) 保护值读写小工具（插在 lane_protected 后） ----------
anchor = '''    //所有路的保护剩余波数 -1（只减到 0）'''
assert t.count(anchor) == 1, ('anchor tick', t.count(anchor))
helpers = '''    //这条路当前剩余的保护波数（没有保护返回 0）
    private int protect_value(int row)
    {
        if (mower_protect == null || row < 1 || row > mower_protect.Length)
            return 0;
        return mower_protect[row - 1];
    }

    private void set_protect_value(int row, int value)
    {
        if (mower_protect == null || row < 1 || row > mower_protect.Length)
            return;
        mower_protect[row - 1] = value < 0 ? 0 : value;
    }

''' + anchor
t = t.replace(anchor, helpers, 1)

# ---------- 2) 抽取池恢复成只看等级/旗帜 ----------
old_pool = '''            //抽取池：等级/旗帜满足，并且还有没被丢车保护的路可走
            for (var i = 0; i < global.zombie_data_all.Count; i++)
            {
                var _data = global.zombie_data_all[i];
                if (global.comes >= _data.出怪等级 && global.flag >= _data.出现旗帜 && zombie_has_lane(_data))
                {
                    save_z.Add(_data);
                }
            }'''
new_pool = '''            //抽取池：只看等级/旗帜（能不能出由随到之后的挑路逻辑决定）
            for (var i = 0; i < global.zombie_data_all.Count; i++)
            {
                var _data = global.zombie_data_all[i];
                if (global.comes >= _data.出怪等级 && global.flag >= _data.出现旗帜)
                {
                    save_z.Add(_data);
                }
            }'''
assert t.count(old_pool) == 1, ('pool', t.count(old_pool))
t = t.replace(old_pool, new_pool, 1)

# ---------- 3) 去掉"全保护时减所有行最小值"的循环 ----------
old_loop = '''            //所有路都在丢车保护里：直接减去所有行里"剩余保护波数的最小值"，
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
                break;   //真的没有能出的僵尸，跳过这一波
'''
new_loop = '''            if (save_z.Count == 0)
            {
                Debug.Log("出怪等级有减不掉的");
                break;   //没有能出的僵尸，跳过这一波
            }
'''
assert t.count(old_loop) == 1, ('loop', t.count(old_loop))
t = t.replace(old_loop, new_loop, 1)

# ---------- 4) 重写 pick_zombie_lane ----------
old_pick_start = '''    //给一只僵尸挑路：先按"每条路都排一次"的顺序找，实在没有就随机，最后兜底任意一行
    private int pick_zombie_lane(Zombie_data data, List<int> line, ref int cursor, bool ignore_protect = false)
    {'''
idx = t.find(old_pick_start)
assert idx >= 0
# 找到该方法的结束（匹配大括号）
start = t.index('{', idx)
depth = 0
end = -1
for k in range(start, len(t)):
    if t[k] == '{':
        depth += 1
    elif t[k] == '}':
        depth -= 1
        if depth == 0:
            end = k + 1
            break
assert end > 0

new_pick = '''    //给一只僵尸挑路：
    //先随僵尸 -> 再看它能走哪几种路 -> 这些路全在丢车保护里时，只减这些路里"保护波数的最小值"，再重试
    private int pick_zombie_lane(Zombie_data data, List<int> line, ref int cursor, bool ignore_protect = false)
    {
        var rows = global.本关行数;

        get_allow(data, out var allow_normal, out var allow_water);

        //这条僵尸按地形能走的所有路
        var allowed = new List<int>();
        for (var row = 1; row <= rows; row++)
            if (lane_allowed(row, allow_normal, allow_water))
                allowed.Add(row);

        //一条都不符合地形（比如只有水路僵尸但本关没水路）：兜底随机一行
        if (allowed.Count == 0)
            return UnityEngine.Random.Range(1, rows + 1);

        //它能走的路全被保护：只减这些路里保护波数的最小值（不动其它路）
        if (!ignore_protect)
        {
            for (int guard = 0; guard < 4; guard++)
            {
                bool has_free = false;
                for (int i = 0; i < allowed.Count; i++)
                {
                    if (!lane_protected(allowed[i]))
                    {
                        has_free = true;
                        break;
                    }
                }
                if (has_free)
                    break;

                int min_protect = int.MaxValue;
                for (int i = 0; i < allowed.Count; i++)
                {
                    var v = protect_value(allowed[i]);
                    if (v > 0 && v < min_protect)
                        min_protect = v;
                }
                if (min_protect == int.MaxValue)
                    break;

                for (int i = 0; i < allowed.Count; i++)
                {
                    var v = protect_value(allowed[i]);
                    if (v > 0)
                        set_protect_value(allowed[i], v - min_protect);
                }
            }
        }

        //先按顺序取一条还没排过、且可走的路（"每条路至少一个僵尸"）
        for (var i = cursor; i < line.Count; i++)
        {
            var row = line[i];
            var ok = ignore_protect
                ? lane_allowed(row, allow_normal, allow_water)
                : lane_available(row, allow_normal, allow_water);
            if (!ok)
                continue;

            var tmp = line[cursor];
            line[cursor] = line[i];
            line[i] = tmp;
            cursor++;
            return row;
        }

        //都排过了：从它能走的路里随机，优先没被保护的
        var candidates = new List<int>();
        for (int i = 0; i < allowed.Count; i++)
            if (ignore_protect || !lane_protected(allowed[i]))
                candidates.Add(allowed[i]);

        if (candidates.Count == 0)
            candidates = allowed;

        return candidates[UnityEngine.Random.Range(0, candidates.Count)];
    }'''

t = t[:idx] + new_pick + t[end:]

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
write(p, t, enc, bom, sep)
print('per-zombie protection logic applied; braces', b0, '->', b1)

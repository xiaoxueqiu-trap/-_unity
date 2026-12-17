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

# ================= Event_fightcontrol =================
p = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'Event_fightcontrol.cs' in fs:
        p = os.path.join(dp, 'Event_fightcontrol.cs')
        break
t, enc, bom, sep = read(p)
b0 = (t.count('{'), t.count('}'))

# 1) 字段
old = '    [SerializeField] private Zombie_data 旗帜僵尸数据;'
new = (old + '\n\n'
       '    //丢车保护：每条路剩余保护的波数（>0 表示这条接下来的波次不刷僵尸）\n'
       '    private int[] mower_protect;')
assert t.count(old) == 1, ('field', t.count(old))
t = t.replace(old, new, 1)

# 2) 丢车保护相关方法（插在 lane_allowed 前）
anchor = '    //这一行当前允不允许这只僵尸出现'
assert t.count(anchor) == 1, ('anchor lane_allowed', t.count(anchor))
methods = '''    //小推车被触发时调用：这条路接下来两波不刷僵尸
    public void mower_used(int row)
    {
        if (global.本关行数 <= 0)
            return;

        if (mower_protect == null || mower_protect.Length != global.本关行数)
            mower_protect = new int[global.本关行数];

        if (row >= 1 && row <= mower_protect.Length)
            mower_protect[row - 1] = 2;
    }

    //这条路是不是还在丢车保护中
    private bool lane_protected(int row)
    {
        if (mower_protect == null)
            return false;
        if (row < 1 || row > mower_protect.Length)
            return false;
        return mower_protect[row - 1] > 0;
    }

    //所有路的保护剩余波数 -1（只减到 0）
    private void mower_protect_tick()
    {
        if (mower_protect == null)
            return;

        for (int i = 0; i < mower_protect.Length; i++)
            if (mower_protect[i] > 0)
                mower_protect[i]--;
    }

    //这条路现在能不能出怪：地形允许 + 不在丢车保护中
    private bool lane_available(int row, bool allow_normal, bool allow_water)
    {
        return lane_allowed(row, allow_normal, allow_water) && !lane_protected(row);
    }

    //这只僵尸还有没有路可出（从源头上过滤抽取池）
    private bool zombie_has_lane(Zombie_data data)
    {
        get_allow(data, out var allow_normal, out var allow_water);
        for (var row = 1; row <= global.本关行数; row++)
            if (lane_available(row, allow_normal, allow_water))
                return true;
        return false;
    }

''' + anchor
t = t.replace(anchor, methods, 1)

# 3) 抽出 get_allow，pick_zombie_lane 使用它
old_allow_block = '''        var rows = global.本关行数;

        //这条僵尸本身能走哪些路（两个都不勾时按正常路处理，免得出不来）
        var can_normal = data.是否从正常路出现;
        var can_water = data.是否从水路出现;
        if (!can_normal && !can_water)
            can_normal = true;

        bool allow_normal;
        bool allow_water;

        if (!can_normal)
        {
            //只会走水路：不管第几波都只能上水路（特殊路）
            allow_normal = false;
            allow_water = true;
        }
        else if (!can_water)
        {
            //只会走正常路
            allow_normal = true;
            allow_water = false;
        }
        else if (global.flag < water_start_wave)
        {
            //水陆两栖，但还没到第七波：先走正常路
            allow_normal = true;
            allow_water = false;
        }
        else
        {
            //水陆两栖，第七波之后：正常路和水路都算，每条路概率相同
            allow_normal = true;
            allow_water = true;
        }'''
new_allow_block = '''        var rows = global.本关行数;

        get_allow(data, out var allow_normal, out var allow_water);'''
assert t.count(old_allow_block) == 1, ('allow block', t.count(old_allow_block))
t = t.replace(old_allow_block, new_allow_block, 1)

# 4) 新增 get_allow 方法（插在 pick_zombie_lane 之前）
anchor2 = '    //给一只僵尸挑路：先按"每条路都排一次"的顺序找，实在没有就随机，最后兜底任意一行'
assert t.count(anchor2) == 1, ('anchor pick', t.count(anchor2))
get_allow = '''    //这只僵尸能走哪些路
    private void get_allow(Zombie_data data, out bool allow_normal, out bool allow_water)
    {
        //这条僵尸本身能走哪些路（两个都不勾时按正常路处理，免得出不来）
        var can_normal = data.是否从正常路出现;
        var can_water = data.是否从水路出现;
        if (!can_normal && !can_water)
            can_normal = true;

        if (!can_normal)
        {
            //只会走水路：不管第几波都只能上水路（特殊路）
            allow_normal = false;
            allow_water = true;
        }
        else if (!can_water)
        {
            //只会走正常路
            allow_normal = true;
            allow_water = false;
        }
        else if (global.flag < water_start_wave)
        {
            //水陆两栖，但还没到第七波：先走正常路
            allow_normal = true;
            allow_water = false;
        }
        else
        {
            //水陆两栖，第七波之后：正常路和水路都算，每条路概率相同
            allow_normal = true;
            allow_water = true;
        }
    }

''' + anchor2
t = t.replace(anchor2, get_allow, 1)

# 5) pick_zombie_lane 内部：lane_allowed -> lane_available
old_pick_loop = '''        //先按顺序取一条还没排过、且符合条件的路
        for (var i = cursor; i < line.Count; i++)
        {
            var row = line[i];
            if (!lane_allowed(row, allow_normal, allow_water))
                continue;'''
new_pick_loop = '''        //先按顺序取一条还没排过、且符合条件（不在丢车保护中）的路
        for (var i = cursor; i < line.Count; i++)
        {
            var row = line[i];
            if (!lane_available(row, allow_normal, allow_water))
                continue;'''
assert t.count(old_pick_loop) == 1, ('pick loop', t.count(old_pick_loop))
t = t.replace(old_pick_loop, new_pick_loop, 1)

old_pick_cand = '''        var candidates = new List<int>();
        for (var row = 1; row <= rows; row++)
            if (lane_allowed(row, allow_normal, allow_water))
                candidates.Add(row);'''
new_pick_cand = '''        var candidates = new List<int>();
        for (var row = 1; row <= rows; row++)
            if (lane_available(row, allow_normal, allow_water))
                candidates.Add(row);'''
assert t.count(old_pick_cand) == 1, ('pick cand', t.count(old_pick_cand))
t = t.replace(old_pick_cand, new_pick_cand, 1)

# 6) zombiecount_calculate：抽取池过滤 + 保护递减重试
old_pool = '''            for (var i = 0; i < global.zombie_data_all.Count; i++)
            {
                var _data = global.zombie_data_all[i];
                if (global.comes >= _data.出怪等级 && global.flag >= _data.出现旗帜)
                {
                    save_z.Add(_data);
                }
            }
            if (save_z.Count == 0)
            {
                Debug.Log("出怪等级有减不掉的");
                Application.Quit();
            }'''
new_pool = '''            //抽取池：等级/旗帜满足，并且还有没被丢车保护的路可走
            for (var i = 0; i < global.zombie_data_all.Count; i++)
            {
                var _data = global.zombie_data_all[i];
                if (global.comes >= _data.出怪等级 && global.flag >= _data.出现旗帜 && zombie_has_lane(_data))
                {
                    save_z.Add(_data);
                }
            }

            //所有路都在丢车保护里：所有路的保护剩余波数一直 -1，直到有路可出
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
assert t.count(old_pool) == 1, ('pool', t.count(old_pool))
t = t.replace(old_pool, new_pool, 1)

# 7) 每波结束，保护波数 -1
old_end = '''        random_edge_hp = UnityEngine.Random.Range(0.5f, 0.65f);
    }

    private void zombiecount_calculate()'''
new_end = '''        random_edge_hp = UnityEngine.Random.Range(0.5f, 0.65f);

        //这一波已经放完，丢车保护的剩余波数 -1
        mower_protect_tick();
    }

    private void zombiecount_calculate()'''
assert t.count(old_end) == 1, ('wave end', t.count(old_end))
t = t.replace(old_end, new_end, 1)

# 8) 水路突袭跳过被保护的行
old_tuxi = '''            var cell = cells[i];
            var zombiedata = data[UnityEngine.Random.Range(0, data.Length)];'''
new_tuxi = '''            var cell = cells[i];
            //这一行在丢车保护中：不从这条水路突袭
            if (lane_protected(cell.y))
                continue;
            var zombiedata = data[UnityEngine.Random.Range(0, data.Length)];'''
assert t.count(old_tuxi) == 1, ('tuxi', t.count(old_tuxi))
t = t.replace(old_tuxi, new_tuxi, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
write(p, t, enc, bom, sep)
print('fightcontrol mower protect ok, braces', b0, '->', b1)

# ================= Event_lawncarcreate：通知丢车 =================
p2 = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'Event_lawncarcreate.cs' in fs:
        p2 = os.path.join(dp, 'Event_lawncarcreate.cs')
        break
t2, enc2, bom2, sep2 = read(p2)
old_notify = '''                    Destroy(gameObject);'''
new_notify = '''                    //通知战斗控制：这条路丢车了，接下来两波不刷僵尸
                    if (global.ui != null && global.ui.fightcontrol != null)
                        global.ui.fightcontrol.mower_used(i);

                    Destroy(gameObject);'''
assert t2.count(old_notify) == 1, ('notify', t2.count(old_notify))
t2 = t2.replace(old_notify, new_notify, 1)
write(p2, t2, enc2, bom2, sep2)
print('lawncarcreate notify ok')

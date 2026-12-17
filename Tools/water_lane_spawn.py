import os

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

# ================= 1) Fight_data：每行特殊类型 =================
p = r'Assets\Resources\文件ass\战斗全局数据\Fight_data.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = '    public bool 是否有水地形;' + nl
new = (old +
       nl +
       '    [Header("每行的特殊类型（0无特殊 / 1水路 / 2岩浆），数组大小 = 本关行数")]' + nl +
       '    //下标 0 对应第 1 行；后面新增特殊类型继续往后加数字就行' + nl +
       '    public int[] 每行特殊类型 = new int[0];' + nl)
assert s.count(old) == 1, 'Fight_data anchor'
s = s.replace(old, new, 1)
write(p, s, enc, bom)
print('Fight_data patched; braces', s.count('{'), s.count('}'))

# ================= 2) Zombie_data：两条路的出现开关 =================
p = r'Assets\Resources\文件ass\僵尸数据\Zombie_data.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = ('	public bool 是否受异变影响;' + nl +
       '	public GameObject 僵尸实例;' + nl)
new = ('	public bool 是否受异变影响;' + nl +
       '	public GameObject 僵尸实例;' + nl +
       nl +
       '	[Header("出怪路线")]' + nl +
       '	//两个值互相独立：水陆两栖的僵尸两个都勾上' + nl +
       '	public bool 是否从正常路出现 = true;' + nl +
       '	public bool 是否从水路出现 = false;' + nl)
assert s.count(old) == 1, 'Zombie_data anchor'
s = s.replace(old, new, 1)
write(p, s, enc, bom)
print('Zombie_data patched; braces', s.count('{'), s.count('}'))

# ================= 3) Event_fightcontrol：出怪路线判定 =================
p = r'Assets\Resources\物体\控制\Event_fightcontrol.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'

# 3.1 新字段
old = ('    private bool is_no_music = false;' + nl)
new = ('    private bool is_no_music = false;' + nl +
       nl +
       '    [Header("水路出怪")]' + nl +
       '    //第几波之后僵尸开始可能走水路' + nl +
       '    [SerializeField] private int water_start_wave = 7;' + nl +
       '    //水陆两栖的僵尸，到水路的概率' + nl +
       '    [Range(0f, 1f)] [SerializeField] private float water_spawn_chance = 0.35f;' + nl)
assert s.count(old) == 1, 'fields anchor'
s = s.replace(old, new, 1)

# 3.2 行的列表按本关行数生成
old = ('        var line = new List<int> { 1,2,3,4,5 }' + nl +
       '            .OrderBy(x => UnityEngine.Random.value)' + nl +
       '            .ToList();' + nl)
new = ('        //每一行都会尽量排到一次（"每条路至少一个僵尸"）' + nl +
       '        var line = new List<int>();' + nl +
       '        for (var r = 1; r <= global.本关行数; r++)' + nl +
       '            line.Add(r);' + nl +
       '        line = line.OrderBy(x => UnityEngine.Random.value).ToList();' + nl)
assert s.count(old) == 1, 'line init'
s = s.replace(old, new, 1)

# 3.3 选路
old = ('            if (_line < line.Count)' + nl +
       '            {' + nl +
       '                line_now = line[_line++];' + nl +
       '            }' + nl +
       '            else' + nl +
       '            {' + nl +
       '                line_now = UnityEngine.Random.Range(1, global.本关行数 + 1);' + nl +
       '            }' + nl)
new = ('            line_now = pick_zombie_lane(zombiedata, line, ref _line);' + nl)
assert s.count(old) == 1, 'lane pick'
s = s.replace(old, new, 1)

# 3.4 辅助方法插到 hete_calculate 前面
anchor = '    private Heterotactic_data hete_calculate(Zombie_data zombiedata)' + nl
helpers = (
    '    //第 row 行（从 1 开始）的特殊类型：0 无特殊 / 1 水路 / 2 岩浆' + nl +
    '    private int lane_type(int row)' + nl +
    '    {' + nl +
    '        var types = global.fight_data != null ? global.fight_data.每行特殊类型 : null;' + nl +
    '        if (types == null || row - 1 < 0 || row - 1 >= types.Length)' + nl +
    '            return 0;' + nl +
    '        return types[row - 1];' + nl +
    '    }' + nl +
    nl +
    '    //这一行当前允不允许这只僵尸出现' + nl +
    '    private bool lane_allowed(int row, bool allow_normal, bool allow_water)' + nl +
    '    {' + nl +
    '        switch (lane_type(row))' + nl +
    '        {' + nl +
    '            case 0: return allow_normal;' + nl +
    '            case 1: return allow_water;' + nl +
    '            default: return false;      //2 岩浆等特殊地形：目前没有僵尸能走，后面加类型时再开' + nl +
    '        }' + nl +
    '    }' + nl +
    nl +
    '    //给一只僵尸挑路：先按"每条路都排一次"的顺序找，实在没有就随机，最后兜底任意一行' + nl +
    '    private int pick_zombie_lane(Zombie_data data, List<int> line, ref int cursor)' + nl +
    '    {' + nl +
    '        var rows = global.本关行数;' + nl +
    nl +
    '        //这条僵尸本身能走哪些路（两个都不勾时按正常路处理，免得出不来）' + nl +
    '        var can_normal = data.是否从正常路出现;' + nl +
    '        var can_water = data.是否从水路出现;' + nl +
    '        if (!can_normal && !can_water)' + nl +
    '            can_normal = true;' + nl +
    nl +
    '        bool allow_normal;' + nl +
    '        bool allow_water;' + nl +
    nl +
    '        if (!can_normal)' + nl +
    '        {' + nl +
    '            //只会走水路：不管第几波都只能上水路（特殊路）' + nl +
    '            allow_normal = false;' + nl +
    '            allow_water = true;' + nl +
    '        }' + nl +
    '        else if (!can_water)' + nl +
    '        {' + nl +
    '            //只会走正常路' + nl +
    '            allow_normal = true;' + nl +
    '            allow_water = false;' + nl +
    '        }' + nl +
    '        else if (global.flag < water_start_wave)' + nl +
    '        {' + nl +
    '            //水陆两栖，但还没到第七波：先走正常路' + nl +
    '            allow_normal = true;' + nl +
    '            allow_water = false;' + nl +
    '        }' + nl +
    '        else' + nl +
    '        {' + nl +
    '            //水陆两栖，第七波之后：按概率决定这次走水路还是正常路' + nl +
    '            if (UnityEngine.Random.value < water_spawn_chance)' + nl +
    '            {' + nl +
    '                allow_normal = false;' + nl +
    '                allow_water = true;' + nl +
    '            }' + nl +
    '            else' + nl +
    '            {' + nl +
    '                allow_normal = true;' + nl +
    '                allow_water = false;' + nl +
    '            }' + nl +
    '        }' + nl +
    nl +
    '        //先按顺序取一条还没排过、且符合条件的路' + nl +
    '        for (var i = cursor; i < line.Count; i++)' + nl +
    '        {' + nl +
    '            var row = line[i];' + nl +
    '            if (!lane_allowed(row, allow_normal, allow_water))' + nl +
    '                continue;' + nl +
    nl +
    '            var tmp = line[cursor];' + nl +
    '            line[cursor] = line[i];' + nl +
    '            line[i] = tmp;' + nl +
    '            cursor++;' + nl +
    '            return row;' + nl +
    '        }' + nl +
    nl +
    '        //剩下的路都不符合：从所有符合条件（包括已经排过的）里随机' + nl +
    '        var candidates = new List<int>();' + nl +
    '        for (var row = 1; row <= rows; row++)' + nl +
    '            if (lane_allowed(row, allow_normal, allow_water))' + nl +
    '                candidates.Add(row);' + nl +
    nl +
    '        if (candidates.Count > 0)' + nl +
    '            return candidates[UnityEngine.Random.Range(0, candidates.Count)];' + nl +
    nl +
    '        //一条都不符合（比如只有水路僵尸但本关没有水路）：兜底随机一行' + nl +
    '        return UnityEngine.Random.Range(1, rows + 1);' + nl +
    '    }' + nl +
    nl)
assert s.count(anchor) == 1, 'helper anchor'
s = s.replace(anchor, helpers + anchor, 1)

write(p, s, enc, bom)
print('Event_fightcontrol patched; braces', s.count('{'), s.count('}'), 'lines', len(s.split(nl)))

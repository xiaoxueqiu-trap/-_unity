import os

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e, b[:3] == b'\xef\xbb\xbf'
        except Exception:
            pass
    return None, None, False

def write(p, s, enc, bom):
    d = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
    if bom and enc == 'utf-8-sig':
        d = b'\xef\xbb\xbf' + d
    open(p, 'wb').write(d)

def find(n):
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if n in fs:
            return os.path.join(dp, n)
    return None

# ---------- 1) Event_terrain ----------
p = find('Event_terrain.cs')
s, enc, bom = read(p)
crlf = '\r\n' in s
t = s.replace('\r\n', '\n').replace('\r', '\n')
if '普通僵尸数据' not in t:
    old = '    [SerializeField] private Zombie_data pujiang;\n'
    new = old + '    //大波额外僵尸用：普通僵尸数据\n    public Zombie_data 普通僵尸数据 => pujiang;\n'
    assert t.count(old) == 1
    t = t.replace(old, new, 1)
    assert t.count('{') == t.count('}')
    write(p, t.replace('\n', '\r\n') if crlf else t, enc, bom)
    print('terrain ok')

# ---------- 2) Event_fightcontrol ----------
p = find('Event_fightcontrol.cs')
s, enc, bom = read(p)
crlf = '\r\n' in s
t = s.replace('\r\n', '\n').replace('\r', '\n')
b0 = (t.count('{'), t.count('}'))

# 2.1 字段
if '旗帜僵尸数据' not in t:
    old = '    [SerializeField] private AudioClip[] jurengroan_sound;\n'
    new = old + '\n    [Header("大波额外僵尸")]\n    [SerializeField] private Zombie_data 旗帜僵尸数据;\n'
    assert t.count(old) == 1
    t = t.replace(old, new, 1)

# 2.2 生成时机：一大波僵尸真正刷出的那一刻
old = '''        if (wavetime <= 0 && wavestream)
        {
            zombie_create();
            wavestream = false;'''
new = '''        if (wavetime <= 0 && wavestream)
        {
            zombie_create();
            //一大波：额外固定 1 旗帜 + 6~8 普通僵尸（独立计算，不消耗出怪点数）
            big_wave_extra_create();
            wavestream = false;'''
assert t.count(old) == 1, ('wave block', t.count(old))
t = t.replace(old, new, 1)

# 2.3 抽出发怪方法
old_loop = '''            var hete_data = hete_calculate(zombiedata);

            line_now = pick_zombie_lane(zombiedata, line, ref _line);
            var zombie1 = p_and_z_script.scr_zombie_create(zombiedata, hete_data, grass_pos.x, line_now,
                action: a =>
                {
                    a.flag = global.flag;
                    if (global.terrain != null && global.terrain.terrain_infos != null &&
                        line_now - 1 >= 0 && line_now - 1 < global.terrain.terrain_infos.Length)
                        a.is_in_waterline = global.terrain.terrain_infos[line_now - 1].line_style == 1;
                });
            all_zombie_hp += zombie1.allhp;'''
new_loop = '''            spawn_zombie(zombiedata, line, ref _line);'''
assert t.count(old_loop) == 1, ('loop', t.count(old_loop))
t = t.replace(old_loop, new_loop, 1)

# 2.4 插入方法
anchor = '    //第 row 行（从 1 开始）的特殊类型：0 无特殊 / 1 水路 / 2 岩浆'
methods = '''    //按正常出怪算法生成一只僵尸（选行、水路标记、异变都一致），但不扣出怪点数
    private zombie_normal spawn_zombie(Zombie_data zombiedata, List<int> line, ref int _line)
    {
        var _grass_x = UnityEngine.Random.Range(10.7f, 11.2f);
        var grass_pos = grass_script.scr_grass(_grass_x, 0, false);
        var hete_data = hete_calculate(zombiedata);
        int line_now = pick_zombie_lane(zombiedata, line, ref _line);
        var zombie1 = p_and_z_script.scr_zombie_create(zombiedata, hete_data, grass_pos.x, line_now,
            action: a =>
            {
                a.flag = global.flag;
                if (global.terrain != null && global.terrain.terrain_infos != null &&
                    line_now - 1 >= 0 && line_now - 1 < global.terrain.terrain_infos.Length)
                    a.is_in_waterline = global.terrain.terrain_infos[line_now - 1].line_style == 1;
            });
        all_zombie_hp += zombie1.allhp;
        return zombie1;
    }

    //一大波僵尸：额外固定 1 个旗帜 + 6~8 个普通僵尸，和正常出怪算法一致但独立计算
    private void big_wave_extra_create()
    {
        var line = new List<int>();
        for (var r = 1; r <= global.本关行数; r++)
            line.Add(r);
        line = line.OrderBy(x => UnityEngine.Random.value).ToList();
        var _line = 0;

        //旗帜僵尸：优先用面板指定的数据，否则在关卡僵尸表里按名字找
        var flag = 旗帜僵尸数据;
        if (flag == null)
        {
            for (int i = 0; i < global.zombie_data_all.Count; i++)
            {
                var d = global.zombie_data_all[i];
                if (d != null && !string.IsNullOrEmpty(d.僵尸名称) && d.僵尸名称.Contains("旗帜"))
                {
                    flag = d;
                    break;
                }
            }
        }
        if (flag != null)
            spawn_zombie(flag, line, ref _line);

        //6~8 个普通僵尸
        var normal = global.terrain != null ? global.terrain.普通僵尸数据 : null;
        if (normal == null)
            return;
        int num = UnityEngine.Random.Range(6, 9);
        for (int i = 0; i < num; i++)
            spawn_zombie(normal, line, ref _line);
    }

''' + anchor
assert t.count(anchor) == 1
t = t.replace(anchor, methods, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
write(p, t.replace('\n', '\r\n') if crlf else t, enc, bom)
print('fightcontrol ok, braces', b0, '->', b1)

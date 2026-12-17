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

# ---------------- 1) Fight_data：突袭僵尸列表 ----------------
p = find('Fight_data.cs')
s, enc, bom = read(p)
crlf = '\r\n' in s
t = s.replace('\r\n', '\n').replace('\r', '\n')
if '突袭僵尸' not in t:
    old = '    public bool 是否有水地形;\n'
    new = (old +
           '    [Header("水路突袭僵尸（最后一波从随机水格刷新，随机取其中一个）")]\n'
           '    public Zombie_data[] 突袭僵尸 = new Zombie_data[0];\n')
    assert t.count(old) == 1
    t = t.replace(old, new, 1)
    write(p, t.replace('\n', '\r\n') if crlf else t, enc, bom)
    print('Fight_data ok')

# ---------------- 2) Event_fightcontrol ----------------
p = find('Event_fightcontrol.cs')
s, enc, bom = read(p)
crlf = '\r\n' in s
t = s.replace('\r\n', '\n').replace('\r', '\n')
b0 = (t.count('{'), t.count('}'))

# 2.1 字段
if '水突袭延迟' not in t:
    old = '    [SerializeField] private Zombie_data 旗帜僵尸数据;\n'
    new = (old +
           '\n    [Header("水路突袭")]\n'
           '    [SerializeField] private float 水突袭延迟 = 5f;\n'
           '    private bool water_tuxi_start;\n'
           '    private bool water_tuxi_done;\n'
           '    private float water_tuxi_time;\n')
    assert t.count(old) == 1
    t = t.replace(old, new, 1)

# 2.2 最后一波开始时启动计时
old = '''        if (global.flag >= global.allflag && global.infinity_flag == 0)
        {
            if (is_last_wave && is_last_wave_active)'''
new = '''        if (global.flag >= global.allflag && global.infinity_flag == 0)
        {
            //最后一波：开始水路突袭计时（只开始一次）
            if (!water_tuxi_start && !water_tuxi_done && global.fight_data != null && global.fight_data.是否有水地形)
            {
                water_tuxi_start = true;
                water_tuxi_time = 水突袭延迟;
            }

            if (is_last_wave && is_last_wave_active)'''
assert t.count(old) == 1, ('last wave block', t.count(old))
t = t.replace(old, new, 1)

# 2.3 计时并触发
old = '''                is_zombie_last_appear = 2;
            }
        }
        if (global.is_win == 2 && global.fight_data.is_end_no_music)'''
new = '''                is_zombie_last_appear = 2;
            }
        }

        //水路突袭：最后一波经过一定时间后，从随机水格刷新突袭僵尸
        if (water_tuxi_start && !water_tuxi_done)
        {
            water_tuxi_time -= Time.deltaTime;
            if (water_tuxi_time <= 0)
            {
                water_tuxi_done = true;
                water_tuxi_create();
            }
        }

        if (global.is_win == 2 && global.fight_data.is_end_no_music)'''
assert t.count(old) == 1, ('win block', t.count(old))
t = t.replace(old, new, 1)

# 2.4 突袭生成方法
anchor = '    //按正常出怪算法生成一只僵尸（选行、水路标记、异变都一致），但不扣出怪点数'
method = '''    //水路突袭：从随机水格刷新，最多 3 个（水格不足 3 个就按实际数量）
    private void water_tuxi_create()
    {
        var data = global.fight_data != null ? global.fight_data.突袭僵尸 : null;
        if (data == null || data.Length == 0)
            return;

        var terrain = global.terrain;
        if (terrain == null || terrain.terrain_infos == null)
            return;

        //收集所有水格
        var cells = new List<Vector2Int>();
        for (int row = 1; row <= global.本关行数 && row - 1 < terrain.terrain_infos.Length; row++)
        {
            var info = terrain.terrain_infos[row - 1];
            if (info == null || info.terrain == null)
                continue;
            for (int col = 1; col <= 9 && col - 1 < info.terrain.Length; col++)
            {
                if (info.terrain[col - 1] == Event_terrain.mood.水)
                    cells.Add(new Vector2Int(col, row));
            }
        }
        if (cells.Count == 0)
            return;

        //随机取最多 3 个水格
        cells = cells.OrderBy(x => UnityEngine.Random.value).ToList();
        int num = Mathf.Min(3, cells.Count);
        for (int i = 0; i < num; i++)
        {
            var cell = cells[i];
            var zombiedata = data[UnityEngine.Random.Range(0, data.Length)];
            if (zombiedata == null)
                continue;

            var pos = grass_script.scr_grass(cell.x, cell.y);
            var hete_data = hete_calculate(zombiedata);
            int row = cell.y;
            p_and_z_script.scr_zombie_create(zombiedata, hete_data, pos.x, row,
                action: a =>
                {
                    a.flag = global.flag;
                    a.tuxi = true;
                    a.is_in_waterline = true;
                });
        }
    }

''' + anchor
assert t.count(anchor) == 1
t = t.replace(anchor, method, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
write(p, t.replace('\n', '\r\n') if crlf else t, enc, bom)
print('fightcontrol ok, braces', b0, '->', b1)

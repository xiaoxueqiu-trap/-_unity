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

def find_file(name):
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if name in fs:
            return os.path.join(dp, name)
    raise Exception('not found: ' + name)

# ============ Fight_data.cs ============
p = find_file('Fight_data.cs')
t, enc, bom, sep = read(p)
b0 = (t.count('{'), t.count('}'))

old = '''    [Header("水路突袭僵尸（最后一波从随机水格刷新，随机取其中一个）")]
    public Zombie_data[] 突袭僵尸 = new Zombie_data[0];'''
new = '''    [Header("水路突袭僵尸数量（0不突袭，1以上为数量）")]
    public int 突袭僵尸数量 = 0;
    [Header("水路突袭时机（-1不突袭，0最后一波突袭，1及以上每隔多少波突袭一次）")]
    public int 突袭时机 = -1;
    [Header("水路突袭僵尸种类（从随机水格刷新，随机取其中一个）")]
    public List<Zombie_data> 突袭僵尸种类 = new List<Zombie_data>();'''
assert t.count(old) == 1, ('Fight_data', t.count(old))
t = t.replace(old, new, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
write(p, t, enc, bom, sep)
print('Fight_data patched', b0, '->', b1)

# ============ Event_fightcontrol.cs ============
p = find_file('Event_fightcontrol.cs')
t, enc, bom, sep = read(p)
b0 = (t.count('{'), t.count('}'))

old = '''    private bool water_tuxi_start;
    private bool water_tuxi_done;
    private float water_tuxi_time;'''
new = '''    private bool water_tuxi_done;       //时机为0（最后一波）时只触发一次
    private bool water_tuxi_running;    //正在计时
    private float water_tuxi_time;
    private int water_tuxi_wave = -1;   //已经为哪一波开过突袭计时'''
assert t.count(old) == 1, ('fields', t.count(old))
t = t.replace(old, new, 1)

old = '''        if (global.flag >= global.allflag && global.infinity_flag == 0)
        {
            //最后一波：开始水路突袭计时（只开始一次）
            if (!water_tuxi_start && !water_tuxi_done && global.fight_data != null && global.fight_data.是否有水地形)
            {
                water_tuxi_start = true;
                water_tuxi_time = 水突袭延迟;
            }

            if (is_last_wave && is_last_wave_active)'''
new = '''        if (global.flag >= global.allflag && global.infinity_flag == 0)
        {
            if (is_last_wave && is_last_wave_active)'''
assert t.count(old) == 1, ('last wave trigger', t.count(old))
t = t.replace(old, new, 1)

old = '''        //水路突袭：最后一波经过一定时间后，从随机水格刷新突袭僵尸
        if (water_tuxi_start && !water_tuxi_done)
        {
            water_tuxi_time -= Time.deltaTime;
            if (water_tuxi_time <= 0)
            {
                water_tuxi_done = true;
                water_tuxi_create();
            }
        }'''
new = '''        //水路突袭：按 Fight_data 设置触发（突袭时机 0=最后一波，N=每隔 N 波）
        if (global.fight_data != null && global.fight_data.是否有水地形 &&
            global.fight_data.突袭僵尸数量 > 0 && global.fight_data.突袭时机 >= 0)
        {
            bool tuxi_trigger = false;

            if (global.fight_data.突袭时机 == 0)
            {
                //最后一波：只触发一次
                if (global.infinity_flag == 0 && global.flag >= global.allflag && !water_tuxi_done)
                    tuxi_trigger = true;
            }
            else
            {
                //每隔 N 波触发一次
                if (global.flag > 0 && global.flag % global.fight_data.突袭时机 == 0)
                    tuxi_trigger = true;
            }

            if (tuxi_trigger && water_tuxi_wave != global.flag)
            {
                water_tuxi_wave = global.flag;
                water_tuxi_running = true;
                water_tuxi_time = 水突袭延迟;
            }
        }

        if (water_tuxi_running)
        {
            water_tuxi_time -= Time.deltaTime;
            if (water_tuxi_time <= 0)
            {
                water_tuxi_running = false;
                if (global.fight_data != null && global.fight_data.突袭时机 == 0)
                    water_tuxi_done = true;
                water_tuxi_create();
            }
        }'''
assert t.count(old) == 1, ('timer', t.count(old))
t = t.replace(old, new, 1)

old = '''    //水路突袭：从随机水格刷新，最多 3 个（水格不足 3 个就按实际数量）
    private void water_tuxi_create()
    {
        var data = global.fight_data != null ? global.fight_data.突袭僵尸 : null;
        if (data == null || data.Length == 0)
            return;'''
new = '''    //水路突袭：从随机水格刷新，数量取 Fight_data.突袭僵尸数量（水格不足时按实际水格数）
    private void water_tuxi_create()
    {
        if (global.fight_data == null)
            return;
        int tuxi_count = global.fight_data.突袭僵尸数量;
        var data = global.fight_data.突袭僵尸种类;
        if (tuxi_count <= 0 || data == null || data.Count == 0)
            return;'''
assert t.count(old) == 1, ('create head', t.count(old))
t = t.replace(old, new, 1)

old = '''        //随机取最多 3 个水格
        cells = cells.OrderBy(x => UnityEngine.Random.value).ToList();
        int num = Mathf.Min(3, cells.Count);
        for (int i = 0; i < num; i++)
        {
            var cell = cells[i];
            var zombiedata = data[UnityEngine.Random.Range(0, data.Length)];'''
new = '''        //随机取最多 tuxi_count 个水格
        cells = cells.OrderBy(x => UnityEngine.Random.value).ToList();
        int num = Mathf.Min(tuxi_count, cells.Count);
        for (int i = 0; i < num; i++)
        {
            var cell = cells[i];
            var zombiedata = data[UnityEngine.Random.Range(0, data.Count)];'''
assert t.count(old) == 1, ('create loop', t.count(old))
t = t.replace(old, new, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
write(p, t, enc, bom, sep)
print('Event_fightcontrol patched', b0, '->', b1)

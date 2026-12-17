import os

BASE = r'Assets\Resources\物体\僵尸\小丑'
F = 'Event_xiaochou.cs'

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

p = os.path.join(BASE, F)
t, enc, bom, sep = read(p)
b0 = (t.count('{'), t.count('}'))

# 1) 字段注释：改成两阶段
old = '    private float boom_alltime = 20f;'
new = '''    //开盒倒计时（秒）：早爆 5% 4.4~7.54s，晚爆 95% 13.22~22.68s，生成时随机
    private float boom_alltime = 20f;
    [Header("早爆概率")]
    public float early_boom_rate = 0.05f;
    [Header("早爆开盒时间区间（秒）")]
    public Vector2 early_boom_range = new Vector2(4.4f, 7.54f);
    [Header("晚爆开盒时间区间（秒）")]
    public Vector2 late_boom_range = new Vector2(13.22f, 22.68f);'''
assert t.count(old) == 1, ('field', t.count(old))
t = t.replace(old, new, 1)

# 2) 生成时随机两阶段倒计时
old2 = '''        base.On_Start_Init();
        
'''
new2 = '''        base.On_Start_Init();

        //开盒倒计时：早爆丑（低概率，短时间） / 晚爆丑（高概率，长时间）
        if (UnityEngine.Random.value < early_boom_rate)
            boom_alltime = UnityEngine.Random.Range(early_boom_range.x, early_boom_range.y);
        else
            boom_alltime = UnityEngine.Random.Range(late_boom_range.x, late_boom_range.y);
        
'''
assert t.count(old2) == 1, ('init', t.count(old2))
t = t.replace(old2, new2, 1)

# 3) 倒计时按真实秒走，且只扣一次
old3 = '''                //是否在啃植物
                boom_alltime -= Time.deltaTime * currentEntry.TimeScale;

                if (phy_hp > head_throw_hp && ani_action != 3 && ciligu_fangju[0].is_null == 0)
                {
                    boom_alltime -= Time.deltaTime * currentEntry.TimeScale;
                    if (boom_alltime <= 0)'''
new3 = '''                //是否在啃植物
                //按真实秒倒计时（不乘动画速度，否则冻结/减速会改变开盒时间）
                boom_alltime -= Time.deltaTime;

                if (phy_hp > head_throw_hp && ani_action != 3 && ciligu_fangju[0].is_null == 0)
                {
                    if (boom_alltime <= 0)'''
assert t.count(old3) == 1, ('countdown', t.count(old3))
t = t.replace(old3, new3, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
write(p, t, enc, bom, sep)
print('patched', F, b0, '->', b1)

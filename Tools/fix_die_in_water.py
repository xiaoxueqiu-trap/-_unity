import os

BASE = r'Assets\Resources\物体\僵尸\普僵'
FILES = ['Event_pujiang.cs', 'Event_qizhi.cs']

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

for f in FILES:
    p = os.path.join(BASE, f)
    t, enc, bom, sep = read(p)
    b0 = (t.count('{'), t.count('}'))

    # 1) 字段：记录"死在水里"
    old = '    private int anim_is_swim = 0;'
    new = '''    private int anim_is_swim = 0;
    //死亡那一刻是否在水里（死亡动画期间地形状态可能变化，用这个记住）
    private bool die_in_water = false;'''
    assert t.count(old) == 1, (f, 'field', t.count(old))
    t = t.replace(old, new, 1)

    # 2) 死亡瞬间记录
    old2 = '''                    //入水死亡时确保走水中死亡表现（is_water 为准，避免 anim_is_swim 未及时同步）
                    if (is_water)
                        anim_is_swim = 1;'''
    new2 = '''                    //记录死亡时的水域状态：死亡动画播放期间地形/水域状态可能变化
                    die_in_water = is_water || anim_is_swim == 1;
                    //入水死亡时确保走水中死亡表现（is_water 为准，避免 anim_is_swim 未及时同步）
                    if (is_water)
                        anim_is_swim = 1;'''
    assert t.count(old2) == 1, (f, 'death mark', t.count(old2))
    t = t.replace(old2, new2, 1)

    # 3) 尸体判定用记录值
    old3 = '                if (anim_is_swim == 1 || is_water)'
    new3 = '                if (die_in_water || anim_is_swim == 1 || is_water)'
    assert t.count(old3) == 1, (f, 'check', t.count(old3))
    t = t.replace(old3, new3, 1)

    b1 = (t.count('{'), t.count('}'))
    assert b1[0] - b0[0] == b1[1] - b0[1], (f, b0, b1)
    write(p, t, enc, bom, sep)
    print('patched', f, b0, '->', b1)

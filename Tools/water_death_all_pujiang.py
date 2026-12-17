import os, re

BASE = r'Assets\Resources\物体\僵尸\普僵'
FILES = ['Event_pujiang.cs', 'Event_luzhang.cs', 'Event_qizhi.cs', 'Event_tiemen.cs',
         'Event_tiemenluzhang.cs', 'Event_tietong.cs', 'Event_tietongtiemen.cs']

DEATH_RE = re.compile(r'^([ \t]+)animation_script\.animation_play\(spineAnimationState,\s*0,\s*ani_death\[anim_is_swim\], false, anim_speed\[ani_action\]\);$', re.M)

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
    orig = t
    b0 = (t.count('{'), t.count('}'))
    actions = []

    # 1) 字段
    if 'die_in_water' not in orig:
        old = '    private int anim_is_swim = 0;'
        new = '''    private int anim_is_swim = 0;
    //死亡那一刻是否在水里（死亡动画期间地形状态可能变化，用这个记住）
    private bool die_in_water = false;'''
        assert t.count(old) == 1, (f, 'field', t.count(old))
        t = t.replace(old, new, 1)
        actions.append('field')

    # 2) 死亡瞬间：记录 + 下沉
    if 'die_in_water = is_water' not in t:
        m = DEATH_RE.search(t)
        assert m, (f, 'death play')
        indent = m.group(1)
        block = (indent + '//记录死亡时的水域状态：死亡动画播放期间地形/水域状态可能变化\n'
                 + indent + 'die_in_water = is_water || anim_is_swim == 1;\n'
                 + indent + '//入水死亡时确保走水中死亡表现，并让尸体下沉 water_depth\n'
                 + indent + 'if (die_in_water)\n'
                 + indent + '{\n'
                 + indent + '    anim_is_swim = 1;\n'
                 + indent + '    main_end_pos[0][1] = new Vector3(0, -water_depth, 0);\n'
                 + indent + '}\n')
        t = t[:m.start()] + block + t[m.start():]
        actions.append('death-mark')
    elif 'main_end_pos[0][1] = new Vector3(0, -water_depth, 0);' not in t:
        old2 = '''                    if (is_water)
                        anim_is_swim = 1;'''
        new2 = '''                    if (die_in_water)
                    {
                        anim_is_swim = 1;
                        main_end_pos[0][1] = new Vector3(0, -water_depth, 0);
                    }'''
        assert t.count(old2) == 1, (f, 'sink patch', t.count(old2))
        t = t.replace(old2, new2, 1)
        actions.append('sink')

    # 3) 尸体判定
    if 'if (die_in_water' not in orig:
        old3 = '''            if (currentEntry.IsComplete)
            {
                if (!is_die_stop)'''
        new3 = '''            if (currentEntry.IsComplete)
            {
                //水中死亡：播完死亡动画直接销毁，不生成尸体
                if (die_in_water || anim_is_swim == 1 || is_water)
                {
                    Destroy(gameObject);
                    return;
                }

                if (!is_die_stop)'''
        assert t.count(old3) == 1, (f, 'corpse block', t.count(old3))
        t = t.replace(old3, new3, 1)
        actions.append('corpse')

    # 4) exit_water 死亡期间不要复位
    old4 = '''    protected override void exit_water()
    {
'''
    new4 = '''    protected override void exit_water()
    {
        //死亡过程中不再复位水域状态（否则尸体会浮回水面）
        if (is_die)
            return;
'''
    if t.count(old4) == 1 and '死亡过程中不再复位水域状态' not in t:
        t = t.replace(old4, new4, 1)
        actions.append('exit-guard')

    b1 = (t.count('{'), t.count('}'))
    assert b1[0] - b0[0] == b1[1] - b0[1], (f, b0, b1)
    if t != orig:
        write(p, t, enc, bom, sep)
    print('%-26s %-40s braces %s->%s' % (f, ','.join(actions) or 'no-change', b0, b1))

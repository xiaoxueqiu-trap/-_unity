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

    # 1) 死亡动画前：以 is_water 为准，确保入水死亡走水中死亡动画
    old1 = '''                    animation_script.animation_play(spineAnimationState,0,ani_death[anim_is_swim], false, anim_speed[ani_action]);'''
    new1 = '''                    //入水死亡时确保走水中死亡表现（is_water 为准，避免 anim_is_swim 未及时同步）
                    if (is_water)
                        anim_is_swim = 1;
                    animation_script.animation_play(spineAnimationState,0,ani_death[anim_is_swim], false, anim_speed[ani_action]);'''
    assert t.count(old1) == 1, (f, 'death anim', t.count(old1))
    t = t.replace(old1, new1, 1)

    # 2) 尸体判定：只要有水就直接销毁
    old2 = '''                if (anim_is_swim == 1)
                {
                    Destroy(gameObject);
                    return;
                }'''
    new2 = '''                if (anim_is_swim == 1 || is_water)
                {
                    Destroy(gameObject);
                    return;
                }'''
    assert t.count(old2) == 1, (f, 'corpse check', t.count(old2))
    t = t.replace(old2, new2, 1)

    b1 = (t.count('{'), t.count('}'))
    assert b1[0] - b0[0] == b1[1] - b0[1], (f, b0, b1)
    write(p, t, enc, bom, sep)
    print('patched', f, b0, '->', b1)

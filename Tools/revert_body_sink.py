import os, re, shutil

BASE = r'Assets\Resources\物体\僵尸\普僵'
PJ_FILES = ['Event_pujiang.cs', 'Event_luzhang.cs', 'Event_qizhi.cs', 'Event_tiemen.cs',
            'Event_tiemenluzhang.cs', 'Event_tietong.cs', 'Event_tietongtiemen.cs']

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

# ---------- 0) 还原 zombie_normal（撤销本体下沉的两处改动） ----------
src = r'Tools\BeforeWaterDeathGlobal\zombie_normal.cs'
dst = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'zombie_normal.cs' in fs:
        dst = os.path.join(dp, 'zombie_normal.cs')
        break
if os.path.exists(src):
    shutil.copy2(src, dst)
    print('zombie_normal reverted from backup')

# ---------- 1) 普僵 7 个：去掉本体下沉 + exit_water 守卫 ----------
for f in PJ_FILES:
    p = os.path.join(BASE, f)
    t, enc, bom, sep = read(p)
    orig = t
    b0 = (t.count('{'), t.count('}'))

    old = '''                    //入水死亡时确保走水中死亡表现，并让尸体下沉 water_depth
                    if (die_in_water)
                    {
                        anim_is_swim = 1;
                        main_end_pos[0][1] = new Vector3(0, -water_depth, 0);
                    }'''
    new = '''                    //入水死亡时确保走水中死亡表现
                    if (die_in_water)
                        anim_is_swim = 1;'''
    if t.count(old) == 1:
        t = t.replace(old, new, 1)

    guard = '''        //死亡过程中不再复位水域状态（否则尸体会浮回水面）
        if (is_die)
            return;
'''
    if t.count(guard) == 1:
        t = t.replace(guard, '', 1)

    b1 = (t.count('{'), t.count('}'))
    assert b1[0] - b0[0] == b1[1] - b0[1], (f, b0, b1)
    if t != orig:
        write(p, t, enc, bom, sep)
    print('%-26s body-sink removed=%s braces %s->%s' % (f, t.count('main_end_pos[0][1] = new Vector3(0, -water_depth, 0);'), b0, b1))

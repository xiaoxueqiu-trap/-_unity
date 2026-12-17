import os, re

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

# ---------- 1) zombie_normal：加通用"死亡时在水里"记录 ----------
p = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'zombie_normal.cs' in fs:
        p = os.path.join(dp, 'zombie_normal.cs')
        break
t, enc, bom, sep = read(p)
b0 = (t.count('{'), t.count('}'))
if 'dead_in_water' not in t:
    old = '''    //是否在水里
    [HideInInspector] public bool is_water = false;'''
    new = '''    //是否在水里
    [HideInInspector] public bool is_water = false;
    //死亡那一刻是否在水里（供尸体/复活粒子定位用，只记录不改本体）
    [HideInInspector] public bool dead_in_water = false;'''
    assert t.count(old) == 1, ('field', t.count(old))
    t = t.replace(old, new, 1)

    old2 = '''            terrain_justify();

            //计算位置和大小'''
    new2 = '''            //记录"死亡在水里"（只做记录，不影响本体表现）
            if (is_die && is_water)
                dead_in_water = true;

            terrain_justify();

            //计算位置和大小'''
    assert t.count(old2) == 1, ('update', t.count(old2))
    t = t.replace(old2, new2, 1)

    b1 = (t.count('{'), t.count('}'))
    assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
    write(p, t, enc, bom, sep)
    print('zombie_normal: dead_in_water added', b0, '->', b1)

# ---------- 2) 19 个文件：条件换成 is_water || dead_in_water ----------
n_files = 0
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p2 = os.path.join(dp, f)
        t2, enc2, bom2, sep2 = read(p2)
        if 'if (is_water || anim_is_swim == 1)' not in t2:
            continue
        n = t2.count('if (is_water || anim_is_swim == 1)')
        t2 = t2.replace('if (is_water || anim_is_swim == 1)', 'if (is_water || dead_in_water)')
        write(p2, t2, enc2, bom2, sep2)
        n_files += n
        print('fixed', f, n)
print('total conditions fixed', n_files)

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

p = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'zombie_normal.cs' in fs:
        p = os.path.join(dp, 'zombie_normal.cs')
        break

t, enc, bom, sep = read(p)
b0 = (t.count('{'), t.count('}'))

# 1) 死亡期间不再刷新水域状态（否则会调 exit_water 把下沉量复位成 0）
old = '''    protected virtual void terrain_justify()
    {
        var grasspos = grass_script.scr_grass_reversal(self_transform.position.x, self_transform.position.y,false);'''
new = '''    protected virtual void terrain_justify()
    {
        //死亡后不再刷新水域状态：否则会触发 exit_water()，把下沉量/main_end_pos 复位导致尸体浮在水面
        if (is_die)
            return;

        var grasspos = grass_script.scr_grass_reversal(self_transform.position.x, self_transform.position.y,false);'''
assert t.count(old) == 1, ('terrain_justify', t.count(old))
t = t.replace(old, new, 1)

# 2) 死亡时若在水里，保证尸体下沉 water_depth
old2 = '''            terrain_justify();

            //计算位置和大小'''
new2 = '''            terrain_justify();

            //死亡且在水里：保持下沉量，避免尸体停在水面
            if (is_die && is_water)
                main_end_pos[0][1] = new Vector3(0, -water_depth, 0);

            //计算位置和大小'''
assert t.count(old2) == 1, ('update sink', t.count(old2))
t = t.replace(old2, new2, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
write(p, t, enc, bom, sep)
print('zombie_normal patched', b0, '->', b1)

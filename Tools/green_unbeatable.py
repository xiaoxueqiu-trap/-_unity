import os, io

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

# ============ plantparent.cs ============
p = find_file('plantparent.cs')
t, enc, bom, sep = read(p)
b0 = (t.count('{'), t.count('}'))

old = '''        if (green > 0)
            hp -= 10 * Time.deltaTime;'''
new = '''        if (green > 0 && !temp_unbeatable)
            hp -= 10 * Time.deltaTime;'''
assert t.count(old) == 1, ('plant green', t.count(old))
t = t.replace(old, new, 1)

old = '''        if (unbeatable_time > 0)
            temp_unbeatable = true;
        else
        {
            if (now_speed <= 0)
                temp_unbeatable = false;
            else
                temp_unbeatable = unbeatable;
        }'''
new = '''        //无敌：now_speed == 0 时不生效，now_speed != 0 时恢复
        temp_unbeatable = now_speed != 0 && (unbeatable || unbeatable_time > 0);'''
assert t.count(old) == 1, ('plant invincible', t.count(old))
t = t.replace(old, new, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
write(p, t, enc, bom, sep)
print('plantparent patched', b0, '->', b1)

# ============ zombie_normal.cs ============
p = find_file('zombie_normal.cs')
t, enc, bom, sep = read(p)
b0 = (t.count('{'), t.count('}'))

old = '''                if (green > 0)
                    phy_hp -= 10 * Time.deltaTime;'''
new = '''                if (green > 0 && !temp_unbeatable)
                    phy_hp -= 10 * Time.deltaTime;'''
assert t.count(old) == 1, ('zombie green', t.count(old))
t = t.replace(old, new, 1)

old = '''                if (global.boss_unbeatable > 0 || unbeatable)
                {
                    temp_unbeatable = true;
                }
                else
                    temp_unbeatable = false;'''
new = '''                //无敌：now_speed == 0 时不生效，now_speed != 0 时恢复
                temp_unbeatable = now_speed != 0 && (global.boss_unbeatable > 0 || unbeatable);'''
assert t.count(old) == 1, ('zombie invincible', t.count(old))
t = t.replace(old, new, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
write(p, t, enc, bom, sep)
print('zombie_normal patched', b0, '->', b1)

# ============ bossparent.cs ============
p = find_file('bossparent.cs')
t, enc, bom, sep = read(p)
b0 = (t.count('{'), t.count('}'))

old = '''            if (green > 0)
                hp -= 10 * Time.deltaTime;'''
new = '''            if (green > 0 && !temp_unbeatable)
                hp -= 10 * Time.deltaTime;'''
assert t.count(old) == 1, ('boss green', t.count(old))
t = t.replace(old, new, 1)

old = '''        if (unbeatable)
        {
            temp_unbeatable = true;
        }
        else
            temp_unbeatable = false;'''
new = '''        //无敌：now_speed == 0 时不生效，now_speed != 0 时恢复
        temp_unbeatable = now_speed != 0 && unbeatable;'''
assert t.count(old) == 1, ('boss invincible', t.count(old))
t = t.replace(old, new, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
write(p, t, enc, bom, sep)
print('bossparent patched', b0, '->', b1)

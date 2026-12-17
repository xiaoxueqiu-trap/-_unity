import os, re

CALL_RE = re.compile(r'^([ \t]*)global\.instance_create<Event_zombie_death>\(zombie_prefab_use\.zombie_death, main_child\.position, Quaternion\.identity, item =>', re.M)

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

count = 0
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        t, enc, bom, sep = read(p)
        if 'zombie_prefab_use.zombie_death, main_child.position' not in t:
            continue
        b0 = (t.count('{'), t.count('}'))

        def repl(m):
            indent = m.group(1)
            head = (indent + '//水中死亡：尸体也要下沉 water_depth\n'
                    + indent + 'var corpse_pos = main_child.position;\n'
                    + indent + 'if (is_water || anim_is_swim == 1)\n'
                    + indent + '    corpse_pos.y = grass_script.scr_grass(0, layer_num).y - water_depth;\n')
            call = (indent + 'global.instance_create<Event_zombie_death>(zombie_prefab_use.zombie_death, corpse_pos, Quaternion.identity, item =>')
            return head + call

        t2, n = CALL_RE.subn(repl, t)
        if n == 0:
            print('!! no match', f)
            continue
        b1 = (t2.count('{'), t2.count('}'))
        if b1[0] - b0[0] != b1[1] - b0[1]:
            print('!! brace mismatch', f, b0, b1)
            continue
        write(p, t2, enc, bom, sep)
        count += n
        print('patched', f, n)
print('total', count)

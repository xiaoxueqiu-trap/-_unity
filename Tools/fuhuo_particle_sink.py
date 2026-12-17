import os, re

PAT = re.compile(r'^([ \t]*)global\.instance_create<Event_boss8fuhuopartical>\(zombie_prefab_use\.obj_boss8fuhuopartical, (transform\.position|main_child\.position|view_pos), Quaternion\.identity', re.M)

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

total = 0
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        t, enc, bom, sep = read(p)
        if 'obj_boss8fuhuopartical' not in t:
            continue
        b0 = (t.count('{'), t.count('}'))

        def repl(m):
            indent, expr = m.group(1), m.group(2)
            head = (indent + '//水中死亡：复活粒子也要下沉 water_depth\n'
                    + indent + 'var fuhuo_pos = ' + expr + ';\n'
                    + indent + 'if (is_water || anim_is_swim == 1)\n'
                    + indent + '    fuhuo_pos.y = grass_script.scr_grass(0, layer_num).y - water_depth;\n')
            call = (indent + 'global.instance_create<Event_boss8fuhuopartical>(zombie_prefab_use.obj_boss8fuhuopartical, fuhuo_pos, Quaternion.identity')
            return head + call

        t2, n = PAT.subn(repl, t)
        if n == 0:
            print('!! no match', f)
            continue
        b1 = (t2.count('{'), t2.count('}'))
        if b1[0] - b0[0] != b1[1] - b0[1]:
            print('!! brace mismatch', f, b0, b1)
            continue
        write(p, t2, enc, bom, sep)
        total += n
        print('patched', f, n)
print('total', total)

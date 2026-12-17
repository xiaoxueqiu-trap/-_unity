import os, re

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e, b[:3] == b'\xef\xbb\xbf'
        except Exception:
            pass
    return None, None, False

def write(p, s, enc, bom):
    d = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
    if bom and enc == 'utf-8-sig':
        d = b'\xef\xbb\xbf' + d
    open(p, 'wb').write(d)

font_re = re.compile(r'^(\s*)global\.instance_create\((.*)\)\.GetComponent<Event_boss_font>\(\)\.(\w+)\.(\w+)\s*=\s*(.+);\s*$')
fight_re = re.compile(r'^(\s*global\.ui\.fightcontrol\s*=\s*)global\.instance_create\((.*)\)\.GetComponent<Event_fightcontrol>\(\);\s*$')

count = 0
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s, enc, bom = read(p)
        if s is None or 'global.instance_create(' not in s:
            continue
        nl = '\r\n' if '\r\n' in s else '\n'
        L = s.split(nl)
        changed = False
        for i, l in enumerate(L):
            m = font_re.match(l)
            if m:
                indent, args, a1, a2, val = m.groups()
                L[i] = (indent + 'global.instance_create_t<Event_boss_font>(' + args + ', item =>' + nl +
                        indent + '{' + nl +
                        indent + '    item.' + a1 + '.' + a2 + ' = ' + val + ';' + nl +
                        indent + '});')
                changed = True
                count += 1
                continue
            m2 = fight_re.match(l)
            if m2:
                indent, prefix, args = m2.groups()
                L[i] = (indent + prefix + 'global.instance_create_t<Event_fightcontrol>(' + args + ', null);')
                changed = True
                count += 1
        if changed:
            out = nl.join(L)
            if out.count('{') != out.count('}'):
                print('!! brace', f)
                continue
            write(p, out, enc, bom)
            print('converted', f)
print('converted sites:', count)

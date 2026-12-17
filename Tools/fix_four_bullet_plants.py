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

FILES = ['Event_boss2.cs', 'Event_hete_wandou.cs', 'Event_yangtao.cs', 'Event_xianrenzhang.cs']

for name in FILES:
    p = None
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if name in fs:
            p = os.path.join(dp, name)
            break
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    L = s.split(nl)
    i = 0
    while i < len(L):
        m = re.match(r'^(\s*)var\s+bullet\s*=\s*global\.instance_create\((.*)\);\s*$', L[i])
        if not m:
            i += 1
            continue
        indent, args = m.group(1), m.group(2)
        g = re.match(r'^\s*var\s+bulletmask\s*=\s*bullet\.transform\.GetComponent<([\w\.]+)>\(\);\s*$', L[i + 1])
        if not g:
            i += 1
            continue
        typ = g.group(1)
        # 收集从 i+2 到 Start_Init 行（含）的所有行
        j = i + 2
        body_lines = []
        found_end = False
        while j < len(L):
            st = L[j].strip()
            if st == 'bulletmask.Start_Init();':
                found_end = True
                j += 1
                break
            if st.startswith('}'):
                break
            body_lines.append(L[j])
            j += 1
        if not found_end:
            i += 1
            continue
        body = []
        for l in body_lines:
            l2 = re.sub(r'\bbulletmask\.', 'item.', l)
            l2 = re.sub(r'(?<![\w\.])bullet\.', 'item.', l2)
            body.append('    ' + l2 if l.strip() else '')
        new = [indent + 'var bulletmask = global.instance_create_t<' + typ + '>(' + args + ', item =>',
               indent + '{'] + body + [indent + '});']
        L[i:j] = new
        i += len(new)
    out = nl.join(L)
    if out.count('{') != out.count('}'):
        print('!! brace', name, out.count('{'), out.count('}'))
        continue
    write(p, out, enc, bom)
    print('converted', name)

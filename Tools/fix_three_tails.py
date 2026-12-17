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

FILES = ['Event_xigua.cs', 'Event_toulan.cs', 'Event_juanxincaitoushou.cs']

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
    changed = False
    while i < len(L):
        if 'global.instance_create_t<' not in L[i]:
            i += 1
            continue
        close = None
        for k in range(i, len(L)):
            if L[k].strip() == '});':
                close = k
                break
        if close is None:
            i += 1
            continue
        end = None
        for k in range(close + 1, len(L)):
            if L[k].rstrip() == '    }':
                end = k
                break
        if end is None:
            i += 1
            continue
        tail = L[close + 1:end]
        if not tail or not any('item.' in x for x in tail):
            i += 1
            continue
        moved = [('    ' + l) if l.strip() else '' for l in tail]
        L[close + 1:end] = ['']
        L[close:close] = moved
        changed = True
        i = close + len(moved) + 2
    if changed:
        out = nl.join(L)
        if out.count('{') != out.count('}'):
            print('!! brace', name, out.count('{'), out.count('}'))
            continue
        write(p, out, enc, bom)
        print('fixed', name)

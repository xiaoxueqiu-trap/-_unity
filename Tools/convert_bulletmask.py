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

converted = 0
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s, enc, bom = read(p)
        if s is None or 'bulletmask' not in s:
            continue
        nl = '\r\n' if '\r\n' in s else '\n'
        L = s.split(nl)
        i = 0
        changed = False
        while i < len(L) - 1:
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
            # 收集后续同缩进 bulletmask 赋值
            assigns = []
            k = i + 2
            while k < len(L):
                ln = L[k]
                if re.match(r'^' + re.escape(indent) + r'bulletmask\.\w+\s*=(?!=).*;\s*$', ln):
                    assigns.append(k); k += 1
                    continue
                if re.match(r'^' + re.escape(indent) + r'bulletmask\.Start_Init\(\);\s*$', ln):
                    k += 1
                    continue
                if ln.strip() == '':
                    k += 1
                    continue
                break
            body = [indent + '    item' + L[k][len(indent) + len('bulletmask'):] for k in assigns]
            new = [indent + 'var bulletmask = global.instance_create_t<' + typ + '>(' + args + ', item =>',
                   indent + '{'] + body + [indent + '});']
            for k in sorted(assigns, reverse=True):
                del L[k]
            L[i:i + 2] = new
            changed = True
            converted += 1
            i += len(new)
        if changed:
            out = nl.join(L)
            assert out.count('{') == out.count('}'), (f, out.count('{'), out.count('}'))
            write(p, out, enc, bom)
            print('converted', f)
print('total', converted)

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
        if s is None or 'global.instance_create(' not in s:
            continue
        nl = '\r\n' if '\r\n' in s else '\n'
        L = s.split(nl)
        changed = False
        i = 0
        while i < len(L):
            m = re.match(r'^(\s*)var\s+(\w+)\s*=\s*global\.instance_create\((.*)\);\s*$', L[i])
            if not m:
                i += 1
                continue
            indent, var, args = m.group(1), m.group(2), m.group(3)
            # 下一行必须是 "<compvar> = <var>.transform.GetComponent<T>()" 或 "var <compvar> = ..."
            found = None
            for k in range(i + 1, min(len(L), i + 6)):
                gm = re.match(r'^\s*(?:var\s+)?(\w+)\s*=\s*' + re.escape(var) + r'\.(?:transform\.)?GetComponent<([\w\.]+)>\(\);\s*$', L[k])
                if gm:
                    found = (k, gm.group(1), gm.group(2))
                    break
            if not found:
                i += 1
                continue
            k, compvar, typ = found
            # 收集 compvar 的赋值
            assigns = []
            j = k + 1
            while j < len(L):
                ln = L[j]
                if re.match(r'^' + re.escape(indent) + re.escape(compvar) + r'\.\w+\s*=(?!=).*;\s*$', ln):
                    assigns.append(j); j += 1; continue
                if re.match(r'^' + re.escape(indent) + re.escape(compvar) + r'\.Start_Init\(\);\s*$', ln):
                    j += 1; continue
                if ln.strip() == '':
                    j += 1; continue
                break
            body = [indent + '    item' + L[x][len(indent) + len(compvar):] for x in assigns]
            new = [indent + 'var ' + compvar + ' = global.instance_create_t<' + typ + '>(' + args + ', item =>',
                   indent + '{'] + body + [indent + '});']
            for x in sorted(assigns, reverse=True):
                del L[x]
            L[i:k + 1] = new
            changed = True
            converted += 1
            i += len(new)
        if changed:
            out = nl.join(L)
            if out.count('{') != out.count('}'):
                print('!! brace', f)
                continue
            write(p, out, enc, bom)
            print('converted', f)
print('files converted:', converted)

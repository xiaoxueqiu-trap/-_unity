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
report = []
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
        i = len(L) - 1
        while i >= 0:
            m = re.match(r'^(\s*)var\s+(\w+)\s*=\s*global\.instance_create\((.*)\);\s*$', L[i])
            if not m:
                i -= 1
                continue
            indent, var, args = m.group(1), m.group(2), m.group(3)
            if args.count('(') != args.count(')'):
                i -= 1
                continue
            # 收集紧随其后的 x. 语句
            assigns = []
            k = i + 1
            while k < len(L):
                ln = L[k]
                if re.match(r'^' + re.escape(indent) + re.escape(var) + r'\.', ln) and ln.rstrip().endswith(';'):
                    assigns.append(k); k += 1
                else:
                    break
            if not assigns:
                i -= 1
                continue
            body = [indent + '    item' + L[x][len(indent) + len(var):] for x in assigns]
            new = [indent + 'var ' + var + ' = global.instance_create(' + args + ', null, item =>',
                   indent + '{'] + body + [indent + '});']
            for x in sorted(assigns, reverse=True):
                del L[x]
            L[i:i + 1] = new
            changed = True
            converted += 1
            report.append((f, i + 1, len(assigns)))
            i -= 1
        if changed:
            out = nl.join(L)
            if out.count('{') != out.count('}'):
                print('!! brace', f, out.count('{'), out.count('}'))
                continue
            write(p, out, enc, bom)

print('转换处数:', converted)
for r in report[:30]:
    print('   %-34s line %-4d assigns=%d' % r)

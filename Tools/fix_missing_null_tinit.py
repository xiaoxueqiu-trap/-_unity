import os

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

def split_args(a):
    out = []
    depth = 0
    cur = ''
    instr = False
    i = 0
    while i < len(a):
        ch = a[i]
        if instr:
            cur += ch
            if ch == '\\' and i + 1 < len(a):
                cur += a[i + 1]
                i += 2
                continue
            if ch == '"':
                instr = False
            i += 1
            continue
        if ch == '"':
            instr = True
            cur += ch
        elif ch in '([{':
            depth += 1
            cur += ch
        elif ch in ')]}':
            depth -= 1
            cur += ch
        elif ch == ',' and depth == 0:
            out.append(cur.strip())
            cur = ''
        else:
            cur += ch
        i += 1
    if cur.strip():
        out.append(cur.strip())
    return out

def call_span(text, start):
    j = text.index('(', start)
    depth = 0
    k = j
    instr = False
    while k < len(text):
        ch = text[k]
        if instr:
            if ch == '\\':
                k += 2
                continue
            if ch == '"':
                instr = False
        else:
            if ch == '"':
                instr = True
            elif ch == '(':
                depth += 1
            elif ch == ')':
                depth -= 1
                if depth == 0:
                    return j, k + 1
        k += 1
    return -1, -1

total = 0
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s, enc, bom = read(p)
        if s is None or 'instance_create<' not in s or 'sorting_set' not in s:
            continue
        crlf = '\r\n' in s
        t = s.replace('\r\n', '\n').replace('\r', '\n')
        edits = []
        pos_i = 0
        while True:
            i = t.find('global.instance_create<', pos_i)
            if i < 0:
                break
            a = t.index('(', i)
            b = call_span(t, a)[1]
            pos_i = b
            call = t[i:b]
            if 'sorting_set' not in call:
                continue
            args = split_args(call[call.index('(') + 1:-1])
            if len(args) == 4 and args[3].startswith('o =>'):
                typ = call[call.index('<') + 1:call.index('>')]
                newcall = 'global.instance_create<' + typ + '>(' + ', '.join(args[:3] + ['null'] + args[3:]) + ')'
                edits.append((i, b, newcall))
        if not edits:
            continue
        new = t
        for (i, b, newcall) in reversed(edits):
            new = new[:i] + newcall + new[b:]
        if new.count('{') != new.count('}'):
            print('!! brace', f)
            continue
        write(p, new.replace('\n', '\r\n') if crlf else new, enc, bom)
        total += len(edits)
        print('fixed', f, len(edits))
print('total', total)

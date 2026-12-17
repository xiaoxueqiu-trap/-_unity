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

def tail(x):
    return x.split('.')[-1].strip()

def collect_old(path):
    s, enc, bom = read(path)
    if s is None:
        return []
    t = s.replace('\r\n', '\n').replace('\r', '\n')
    lst = []
    for m in re.finditer(r'global\.instance_create', t):
        try:
            a = t.index('(', m.start())
        except ValueError:
            continue
        b = call_span(t, a)[1]
        if b < 0:
            continue
        args = split_args(t[a + 1:b - 1])
        if len(args) >= 5:
            lst.append((args[0], args[1], args[3], args[4]))
    return lst

OLD_DIRS = [r'Tools\BeforeUnifyCreate']
old_by_file = {}
for d in OLD_DIRS:
    if not os.path.isdir(d):
        continue
    for f in os.listdir(d):
        if f.endswith('.cs'):
            old_by_file.setdefault(f, []).extend(collect_old(os.path.join(d, f)))

total = 0
miss = []
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s, enc, bom = read(p)
        if s is None or 'global.instance_create<' not in s:
            continue
        olds = list(old_by_file.get(f, []))
        if not olds:
            continue
        crlf = '\r\n' in s
        t = s.replace('\r\n', '\n').replace('\r', '\n')
        cur = []
        pos_i = 0
        while True:
            i = t.find('global.instance_create<', pos_i)
            if i < 0:
                break
            a = t.index('(', i)
            b = call_span(t, a)[1]
            pos_i = b
            call = t[i:b]
            args = split_args(call[call.index('(') + 1:-1])
            if len(args) < 3:
                continue
            cur.append((i, b, call, args))
        used = [False] * len(olds)
        edits = []
        for (i, b, call, args) in cur:
            if 'sorting_set' in call:
                continue
            prefab, posx = args[0].strip(), args[1].strip()
            idx = -1
            for k, (op, opp, ol, od) in enumerate(olds):
                if not used[k] and tail(op) == tail(prefab) and opp == posx:
                    idx = k
                    break
            if idx < 0:
                for k, (op, opp, ol, od) in enumerate(olds):
                    if not used[k] and tail(op) == tail(prefab):
                        idx = k
                        break
            if idx < 0:
                miss.append((f, prefab, 'no-old'))
                continue
            used[idx] = True
            layer, depth = olds[idx][2], olds[idx][3]
            sort = 'global.sorting_set(o, ' + layer + ', ' + depth + ')'
            args2 = list(args)
            merged = False
            for q in range(3, len(args2)):
                if args2[q].startswith('o =>'):
                    body = args2[q][args2[q].index('=>') + 2:].strip()
                    if body.startswith('{'):
                        body = body[1:]
                        if body.rstrip().endswith('}'):
                            body = body.rstrip()[:-1]
                        body = body.strip()
                    args2[q] = 'o => { ' + (body + '; ' if body else '') + sort + '; }'
                    merged = True
                    break
            if not merged:
                args2.append('o => { ' + sort + '; }')
            typ = call[call.index('<') + 1:call.index('>')]
            newcall = 'global.instance_create<' + typ + '>(' + ', '.join(args2) + ')'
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
        print('patched', f, len(edits))
print('total', total)
print('unmatched:', len(miss))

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

# 1) 老版本：文件 -> [(prefab, pos, layer, depth)]
OLD = r'Tools\BeforeUnifyCreate'
old_map = {}
for f in os.listdir(OLD):
    if not f.endswith('.cs'):
        continue
    s, enc, bom = read(os.path.join(OLD, f))
    if s is None:
        continue
    t = s.replace('\r\n', '\n').replace('\r', '\n')
    lst = []
    pos_i = 0
    while True:
        i = t.find('global.instance_create(', pos_i)
        if i < 0:
            break
        a, b = call_span(t, i)
        args = split_args(t[a + 1:b - 1])
        pos_i = b
        if len(args) >= 5:
            lst.append((args[0], args[1], args[3], args[4]))
    old_map[f] = lst

# 2) 新版本：逐文件匹配
SORTKEY = 'sorting_set'
total = 0
report = []
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s, enc, bom = read(p)
        if s is None or 'global.instance_create<' not in s:
            continue
        olds = old_map.get(f, [])
        if not olds:
            continue
        crlf = '\r\n' in s
        t = s.replace('\r\n', '\n').replace('\r', '\n')
        used = [False] * len(olds)
        new = t
        off = 0
        pos_i = 0
        changed = 0
        while True:
            i = t.find('global.instance_create<', pos_i)
            if i < 0:
                break
            a, b = call_span(t, i)
            pos_i = b
            call = t[i:b]
            args = split_args(call[call.index('(') + 1:-1])
            if len(args) < 3:
                continue
            prefab, posx = args[0].strip(), args[1].strip()
            if SORTKEY in call:
                continue
            # 匹配老调用
            idx = -1
            for k, (op, opp, ol, od) in enumerate(olds):
                if used[k]:
                    continue
                if op == prefab and opp == posx:
                    idx = k
                    break
            if idx < 0:
                for k, (op, opp, ol, od) in enumerate(olds):
                    if used[k]:
                        continue
                    if op == prefab:
                        idx = k
                        break
            if idx < 0:
                continue
            used[idx] = True
            _, _, layer, depth = olds[idx]
            sort = 'global.sorting_set(o, ' + layer + ', ' + depth + ')'
            # 合并到已有 o => 或追加
            merged = False
            for q in range(3, len(args)):
                if args[q].startswith('o =>'):
                    body = args[q][args[q].index('=>') + 2:].strip()
                    if body.startswith('{'):
                        body = body[1:]
                        if body.rstrip().endswith('}'):
                            body = body.rstrip()[:-1]
                        body = body.strip()
                    args[q] = 'o => { ' + (body + '; ' if body else '') + sort + '; }'
                    merged = True
                    break
            if not merged:
                args.append('o => { ' + sort + '; }')
            typ = call[call.index('<') + 1:call.index('>')]
            newcall = 'global.instance_create<' + typ + '>(' + ', '.join(args) + ')'
            new = new[:i + off] + newcall + new[b + off:]
            off += len(newcall) - len(call)
            changed += 1
            total += 1
            report.append((f, layer, depth))
        if changed:
            if new.count('{') != new.count('}'):
                print('!! brace', f)
                continue
            write(p, new.replace('\n', '\r\n') if crlf else new, enc, bom)
            print('patched', f, changed)

print('total', total)
for r in report[:15]:
    print('   ', r)

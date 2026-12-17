import os, re, sys

DRY = os.environ.get('DRY', '1') == '1'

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

def split_args(s):
    out, depth, cur = [], 0, ''
    for ch in s:
        if ch in '([{<':
            depth += 1
        elif ch in ')]}>':
            depth -= 1
        if ch == ',' and depth == 0:
            out.append(cur.strip()); cur = ''
        else:
            cur += ch
    if cur.strip():
        out.append(cur.strip())
    return out

STAT = {'converted': 0, 'extra_ref': 0, 'skip': 0}
samples = []
extra = []

for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s, enc, bom = read(p)
        if s is None:
            continue
        nl = '\r\n' if '\r\n' in s else '\n'
        L = s.split(nl)
        out, i, changed = [], 0, False
        while i < len(L):
            line = L[i]
            m = re.match(r'^(\s*)(var\s+)?(\w+)\s*=\s*global\.instance_create\((.*)\)\.GetComponent<([\w\.]+)>\(\);\s*$', line)
            if not m:
                out.append(line); i += 1; continue
            indent, varkw, var, args, typ = m.group(1), m.group(2) or '', m.group(3), m.group(4), m.group(5)
            if args.count('(') != args.count(')'):
                out.append(line); i += 1; continue
            j = i + 1
            assigns = []
            while j < len(L):
                ln = L[j]
                if re.match(r'^' + re.escape(indent) + re.escape(var) + r'\s*\.', ln) and ln.rstrip().endswith(';'):
                    if 'Start_Init();' not in ln:
                        assigns.append(ln)
                    j += 1
                else:
                    break
            if not assigns:
                STAT['skip'] += 1
                out.append(line); i += 1; continue
            parts = split_args(args)
            if len(parts) == 5:
                head, tail = ', '.join(parts), ''
            elif len(parts) == 6:
                head, tail = ', '.join(parts[:5]), ', ' + parts[5]
            else:
                out.append(line); i += 1; continue
            out.append(indent + varkw + var + ' = global.instance_create<' + typ + '>(' + head + ', item =>')
            out.append(indent + '{')
            for a in assigns:
                # 只替换行首的 "<indent>var." -> "<indent>item."
                body = a[len(indent):]
                body = 'item' + body[len(var):]
                rest = body[len('item'):]
                if re.search(r'(?<![\w\.])' + re.escape(var) + r'(?![\w])', rest):
                    STAT['extra_ref'] += 1
                    if len(extra) < 10:
                        extra.append((f, j, a.strip()[:80]))
                out.append(indent + '    ' + body)
            out.append(indent + '}' + tail + ');')
            if len(samples) < 3:
                samples.append('\n'.join(out[-len(assigns) - 3:]))
            STAT['converted'] += 1
            changed = True
            i = j
        if changed and not DRY:
            write(p, nl.join(out), enc, bom)

print('转换:', STAT['converted'], '| 跳过:', STAT['skip'], '| 行内还引用旧变量的:', STAT['extra_ref'])
for e in extra:
    print('   !', e)
if DRY:
    for s in samples:
        print('--- sample ---')
        print(s)

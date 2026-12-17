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

# 计算 UnitScript 后代类
classes = {}
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s, enc, bom = read(p)
        if s is None:
            continue
        m = re.search(r'\bclass\s+(\w+)\s*:\s*([\w\.]+)', s)
        if m:
            classes[m.group(1)] = m.group(2)

unit = set(['UnitScript'])
ch = True
while ch:
    ch = False
    for c, b in classes.items():
        if c not in unit and b in unit:
            unit.add(c); ch = True
print('UnitScript 后代类:', len(unit) - 1)

def split_args(s):
    out, depth, cur = [], 0, ''
    for ch2 in s:
        if ch2 in '([{<':
            depth += 1
        elif ch2 in ')]}>':
            depth -= 1
        if ch2 == ',' and depth == 0:
            out.append(cur.strip()); cur = ''
        else:
            cur += ch2
    if cur.strip():
        out.append(cur.strip())
    return out

STAT = {'converted': 0, 'skip_type': 0, 'skip_assign': 0}
problems = []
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
        changed = False
        out, i = [], 0
        while i < len(L):
            line = L[i]
            m = re.match(r'^(\s*)(var\s+)?(\w+)\s*=\s*global\.instance_create\((.*)\)\.GetComponent<([\w\.]+)>\(\);\s*$', line)
            if not m:
                out.append(line); i += 1; continue
            indent, varkw, var, args, typ = m.group(1), m.group(2) or '', m.group(3), m.group(4), m.group(5)
            short = typ.split('.')[-1]
            if False:
                STAT['skip_type'] += 1
                problems.append((f, i + 1, 'not unit: ' + typ, line.strip()[:70]))
                out.append(line); i += 1; continue
            if args.count('(') != args.count(')'):
                out.append(line); i += 1; continue
            j = i + 1
            assigns = []
            while j < len(L):
                ln = L[j]
                if re.match(r'^' + re.escape(indent) + re.escape(var) + r'\s*\.', ln) and ln.rstrip().endswith(';'):
                    # 旧的显式 Start_Init 由自动调用取代，不再放进 lambda
                    if 'Start_Init();' not in ln:
                        assigns.append(ln)
                    j += 1
                else:
                    break
            if not assigns:
                STAT['skip_assign'] += 1
                out.append(line); i += 1; continue
            parts = split_args(args)
            if len(parts) == 5:
                head = ', '.join(parts); tail = ''
            elif len(parts) == 6:
                head = ', '.join(parts[:5]); tail = ', ' + parts[5]
            else:
                out.append(line); i += 1; continue
            out.append(indent + varkw + var + ' = global.instance_create<' + typ + '>(' + head + ', ' + var + ' =>')
            out.append(indent + '{')
            for a in assigns:
                out.append('    ' + a)
            out.append(indent + '}' + tail + ');')
            STAT['converted'] += 1
            if os.environ.get('SAMPLE') and STAT['converted'] <= 3:
                print('--- sample', f, i+1)
                for x in out[-6:]: print('   ', x)
            changed = True
            i = j
        if changed and not DRY:
            write(p, nl.join(out), enc, bom)

print('转换:', STAT['converted'], '| 类型不是 UnitScript 跳过:', STAT['skip_type'], '| 无赋值跳过:', STAT['skip_assign'])
for pr in problems[:10]:
    print('  !', pr)

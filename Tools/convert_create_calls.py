import os, re, sys

DRY = os.environ.get('DRY', '1') == '1'
TARGET = os.environ.get('TARGET')  # 可选：只处理某目录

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
    """按顶层逗号切分"""
    out, depth, cur = [], 0, ''
    for ch in s:
        if ch in '([{<':
            depth += 1
        elif ch in ')]}>':
            depth -= 1
        if ch == ',' and depth == 0:
            out.append(cur.strip())
            cur = ''
        else:
            cur += ch
    if cur.strip():
        out.append(cur.strip())
    return out

STAT = {'converted': 0, 'multiline': 0, 'noassign': 0, 'files': set()}
problems = []

for dp, dn, fs in os.walk(r'Assets\Resources'):
    if TARGET and TARGET not in dp:
        continue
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
        i = 0
        out = []
        while i < len(L):
            line = L[i]
            m = re.match(r'^(\s*)(?:var\s+)?(\w+)\s*=\s*global\.instance_create\((.*)\)\.GetComponent<([\w\.]+)>\(\);\s*$', line)
            if not m:
                out.append(line)
                i += 1
                continue
            indent, var, args, typ = m.group(1), m.group(2), m.group(3), m.group(4)
            # 括号必须平衡（防止多行调用被误判）
            if args.count('(') != args.count(')'):
                STAT['multiline'] += 1
                problems.append((f, i + 1, 'multiline', line.strip()[:80]))
                out.append(line)
                i += 1
                continue
            # 收集后续赋值
            j = i + 1
            assigns = []
            while j < len(L):
                ln = L[j]
                if re.match(r'^' + re.escape(indent) + re.escape(var) + r'\s*\.', ln) and ln.rstrip().endswith(';'):
                    assigns.append(ln)
                    j += 1
                else:
                    break
            if not assigns:
                STAT['noassign'] += 1
                out.append(line)
                i += 1
                continue
            parts = split_args(args)
            # 原始参数：obj,pos,rot,layer,depth[,parent]
            if len(parts) == 5:
                head = ', '.join(parts)
                tail = ''
            elif len(parts) == 6:
                head = ', '.join(parts[:5])
                tail = ', ' + parts[5]
            else:
                problems.append((f, i + 1, 'args=%d' % len(parts), line.strip()[:80]))
                out.append(line)
                i += 1
                continue
            new = [indent + var + ' = global.instance_create<' + typ + '>(' + head + ', ' + var + ' =>',
                   indent + '{']
            for a in assigns:
                new.append('    ' + a)
            new.append(indent + '}' + tail + ');')
            out.extend(new)
            STAT['converted'] += 1
            STAT['files'].add(p)
            changed = True
            i = j
        if changed and not DRY:
            write(p, nl.join(out), enc, bom)

print('转换:', STAT['converted'], '| 多行跳过:', STAT['multiline'], '| 无赋值跳过:', STAT['noassign'], '| 涉及文件:', len(STAT['files']))
for pr in problems[:15]:
    print('  !', pr)

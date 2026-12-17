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

def call_end(text, start):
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
                    return k + 1
        k += 1
    return -1

def process(p):
    s, enc, bom = read(p)
    t = s.replace('\r\n', '\n').replace('\r', '\n')
    nl = '\r\n' if '\r\n' in s else ('\r' if ('\r' in s and '\n' not in s) else '\n')
    changed = 0
    pos = 0
    while True:
        i = t.find('global.instance_create<', pos)
        if i < 0:
            break
        end = call_end(t, i)
        call = t[i:end]
        m = re.match(r'global\.instance_create<([\w\.]+)>', call)
        typ = m.group(1) if m else ''
        pos = end
        if typ == 'UnitScript':
            continue
        # 变量名（前一行以 "var x = " 或 "x = " 结尾）
        pre = t[:i]
        mv = re.search(r'(?:var\s+(\w+)|(\w+))\s*=\s*$', pre)
        if not mv:
            continue
        var = mv.group(1) or mv.group(2)
        # 后续连续的 var. 赋值行
        k = end
        assigns = []
        while True:
            m2 = re.match(r'[ \t]*' + re.escape(var) + r'\.([^\n]*);\n', t[k:])
            if not m2:
                break
            assigns.append(m2.group(0).rstrip('\n'))
            k += len(m2.group(0))
        if not assigns:
            continue
        # 删掉这些行，改为 lambda
        body = []
        for a in assigns:
            line = a.strip()
            line = line.replace(var + '.', 'item.', 1)
            body.append(' ' * 24 + line)
        lam = ' item =>\n' + ' ' * 24 + '{\n' + '\n'.join(body) + '\n' + ' ' * 24 + '}'
        # 在调用里把 ", null" 替换成 ", " + lam
        if ', null,' in call:
            newcall = call.replace(', null,', ',' + lam + ',', 1)
        elif call.rstrip().endswith(', null)'):
            newcall = call.rstrip()[:-len(', null)')] + ',' + lam + ')'
        else:
            continue
        t = t[:i] + newcall + t[end + len(assigns) * 0:]
        # 注意：需要先删除 assignments 区段
        t2 = t[:i] + newcall + t[i + len(newcall) + 0:]
        # 重新构造：用原始前段 + newcall + 去掉 assigns 后的后段
        tail_start = end
        t = t[:i] + newcall + t[tail_start:]
        # 现在删除紧随 newcall 后的 assigns 行
        after = t[i + len(newcall):]
        removed = 0
        for a in assigns:
            pat = a + '\n'
            if after.startswith(pat):
                after = after[len(pat):]
                removed += 1
        t = t[i + len(newcall):][len('[X]'):]  # placeholder
        break  # 简化：一次只改一处，靠多次调用

    return s, enc, bom

# 简化实现：逐文件、逐处替换，用字符串操作而非复杂索引
def process_file(p):
    s, enc, bom = read(p)
    cr = '\r' in s and '\n' not in s
    t = s.replace('\r\n', '\n').replace('\r', '\n')
    changed = 0
    while True:
        found = False
        for m in re.finditer(r'global\.instance_create<([\w\.]+)>\(', t):
            typ = m.group(1)
            if typ == 'UnitScript':
                continue
            i = m.start()
            end = call_end(t, i)
            call = t[i:end]
            pre = t[:i]
            mv = re.search(r'(?:var\s+(\w+)|(\w+))\s*=\s*$', pre)
            if not mv:
                continue
            var = mv.group(1) or mv.group(2)
            # 后续 var. 行
            k = end
            assigns = []
            while True:
                m2 = re.match(r'[ \t]*' + re.escape(var) + r'\.([^\n]*);\n', t[k:])
                if not m2:
                    break
                line = t[k:k + len(m2.group(0))].strip()
                assigns.append(line)
                k += len(m2.group(0))
            if not assigns:
                continue
            body = []
            for a in assigns:
                body.append(' ' * 20 + a.replace(var + '.', 'item.', 1))
            lam = ' item =>\n' + ' ' * 16 + '{\n' + '\n'.join(body) + '\n' + ' ' * 16 + '}'
            if ', null,' in call:
                newcall = call.replace(', null,', ',' + lam + ',', 1)
            elif call.rstrip().endswith(', null)'):
                newcall = call.rstrip()[:-len(', null)')] + ',' + lam + ')'
            else:
                continue
            t = t[:i] + newcall + t[k:]
            changed += 1
            found = True
            break
        if not found:
            break
    if changed:
        assert t.count('{') == t.count('}'), (p, t.count('{'), t.count('}'))
        out = t.replace('\n', '\r') if cr else t
        if '\r\n' in s:
            out = t.replace('\n', '\r\n')
        write(p, out, enc, bom)
    return changed

total = 0
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        n = process_file(p)
        if n:
            print('changed', f, n)
            total += n
print('total', total)

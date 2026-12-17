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

def method_end(text, start):
    # 从调用位置向前找方法签名，再向后配对花括号
    i = text.rfind('\n    ', 0, start)
    sig = None
    for m in re.finditer(r'^    [^\n]*\([^\n]*\)\s*$', text[max(0, start - 4000):start], re.M):
        sig = m
    base = max(0, start - 4000)
    j = text.find('{', start)
    depth = 0
    for k in range(j, len(text)):
        if text[k] == '{':
            depth += 1
        elif text[k] == '}':
            depth -= 1
            if depth == 0:
                return k
    return len(text)

total = 0
report = []
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s, enc, bom = read(p)
        if s is None or 'instance_create<' not in s:
            continue
        crlf = '\r\n' in s
        t = s.replace('\r\n', '\n').replace('\r', '\n')
        changed = False
        pos = 0
        while True:
            m = re.search(r'var\s+(?:\(\s*(\w+)\s*,\s*_\s*\)|(\w+))\s*=\s*(global\.instance_create<)', t[pos:])
            if not m:
                break
            var = m.group(1) or m.group(2)
            start = pos + m.start()
            call_start = pos + m.start() + m.group(0).index('global.instance_create<')
            end = call_end(t, call_start)
            if end < 0:
                break
            call = t[call_start:end]
            mend = method_end(t, end)
            body = t[end:mend]
            # 找后续 X. 使用（同一方法内）
            uses = []
            for mm in re.finditer(r'^[ \t]*' + re.escape(var) + r'\.([^\n]*);\s*$', body, re.M):
                line = mm.group(0).strip()
                if line in (var + '.Start_Init();',):
                    uses.append((mm.start(), mm.end(), None))  # 删除
                else:
                    uses.append((mm.start(), mm.end(), line))
            if not uses:
                pos = end
                continue
            body_lines = []
            obj_lines = []
            for _, _, line in uses:
                if line is None:
                    continue
                if 'GetComponent<' in line:
                    body_lines.append(None)
                    obj_lines.append(line.replace(var + '.', 'o.', 1))
                else:
                    body_lines.append(line.replace(var + '.', 'item.', 1))
            # 重建调用
            call_args_new = call
            lam_t = ''
            if any(x for x in body_lines if x):
                lam_t = ' item =>\n' + ' ' * 8 + '{\n' + '\n'.join(' ' * 12 + x for x in body_lines if x) + '\n' + ' ' * 8 + '}'
            lam_o = ''
            if obj_lines:
                lam_o = ' o =>\n' + ' ' * 8 + '{\n' + '\n'.join(' ' * 12 + x for x in obj_lines) + '\n' + ' ' * 8 + '}'
            # 在原调用参数中：把 ", null" 或已有 lambda 合并
            inner = call[call.index('(') + 1:-1]
            args = [a.strip() for a in re.split(r',(?![^()]*\))', inner)]
            # 去掉已有的 item => / o => 参数（简单处理：若已存在则跳过）
            if '=>' in inner:
                pos = end
                continue
            newcall = call[:call.index('(') + 1] + inner + (',' + lam_t if lam_t else '') + (',' + lam_o if lam_o else '') + ')'
            # 删除原调用后的使用行
            newbody = body
            for st, en, _ in reversed(uses):
                newbody = newbody[:st] + newbody[en:]
                # 去掉空行
            t = t[:call_start] + newcall + t[end:mend] 
            # 重新构造：用 newbody 替换
            t = t[:call_start] + newcall + newbody + t[mend:]
            changed = True
            total += 1
            report.append((f, call_start, var))
            pos = call_start + len(newcall)
            break
        if changed:
            if t.count('{') != t.count('}'):
                print('!! brace', f)
                continue
            out = t.replace('\n', '\r\n') if crlf else t
            write(p, out, enc, bom)
print('total', total)
for r in report[:30]:
    print('  ', r[0], r[2])

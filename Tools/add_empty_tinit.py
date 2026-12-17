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

TARGETS = ['白屏', 'global.obj_partical', 'obj_partical', 'obj_fightcontrol', 'obj_sun']

fixed = 0
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s, enc, bom = read(p)
        if s is None or 'instance_create<' not in s:
            continue
        new_s = s
        off = 0
        pos = 0
        while True:
            i = s.find('global.instance_create<', pos)
            if i < 0:
                break
            end = call_end(s, i)
            call = s[i:end]
            inner = call[call.index('(') + 1:-1]
            args = split_args(inner)
            pos = end
            if len(args) < 4:
                continue
            if args[0].strip() not in TARGETS:
                continue
            if args[3].strip() != 'null':
                continue
            # 替换第 4 个参数
            # 在 call 中定位第 4 个参数
            depth = 0
            idx = call.index('(') + 1
            parts = []
            start = idx
            k = idx
            cnt = 1
            instr = False
            while k < len(call):
                ch = call[k]
                if instr:
                    if ch == '\\':
                        k += 2
                        continue
                    if ch == '"':
                        instr = False
                else:
                    if ch == '"':
                        instr = True
                    elif ch in '([{':
                        depth += 1
                    elif ch in ')]}':
                        if depth == 0:
                            parts.append((start, k))
                            break
                        depth -= 1
                    elif ch == ',' and depth == 0:
                        parts.append((start, k))
                        start = k + 1
                        cnt += 1
                k += 1
            if len(parts) < 4:
                continue
            a, b = parts[3]
            new_call = call[:a] + ' item => { } ' + call[b:]
            new_s = new_s[:i + off] + new_call + new_s[end + off:]
            off += len(new_call) - len(call)
            fixed += 1
            print('fixed', f, '->', args[0].strip())
        if new_s != s:
            if new_s.count('{') != new_s.count('}'):
                print('!! brace', f)
                continue
            write(p, new_s, enc, bom)
print('total fixed', fixed)

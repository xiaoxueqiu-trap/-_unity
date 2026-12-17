import os, re

def read(p):
    b = open(p, 'rb').read()
    bom = b[:3] == b'\xef\xbb\xbf'
    try:
        s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
    except Exception:
        s = b.decode('gb18030'); enc = 'gb18030'
    sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
    return s.replace('\r\n', '\n').replace('\r', '\n'), enc, bom, sep

def write(p, t, enc, bom, sep):
    out = t.replace('\n', sep)
    data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
    if bom and enc == 'utf-8-sig':
        data = b'\xef\xbb\xbf' + data
    open(p, 'wb').write(data)

SIG_ENABLE = re.compile(r'[ \t]*(?:protected|public)[ \t]+override[ \t]+void[ \t]+OnEnable[ \t]*\([ \t]*\)')
SIG_START = re.compile(r'[ \t]*(?:protected|public)[ \t]+override[ \t]+void[ \t]+On_Start_Init[ \t]*\([ \t]*\)')

def block(t, m):
    """返回 (匹配起点, 左花括号, 右花括号+1)"""
    ob = t.index('{', m.end())
    depth = 0
    for k in range(ob, len(t)):
        if t[k] == '{':
            depth += 1
        elif t[k] == '}':
            depth -= 1
            if depth == 0:
                return m.start(), ob, k + 1
    raise Exception('brace mismatch')

def strip_base(body):
    return re.sub(r'[ \t]*base\.OnEnable[ \t]*\([ \t]*\)[ \t]*;[ \t]*\n?', '', body)

root = r'Assets\Resources\物体\植物'
changed = []
for dp, dn, fs in os.walk(root):
    for f in sorted(fs):
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        t, enc, bom, sep = read(p)
        if f == 'plantparent.cs':
            continue
        m = SIG_ENABLE.search(t)
        if not m:
            continue

        b0 = (t.count('{'), t.count('}'))
        s0, bo, end0 = block(t, m)
        body = t[bo + 1:end0 - 1]

        ms = SIG_START.search(t)
        if ms:
            s0s, bos, end_s = block(t, ms)
            start_body = t[bos + 1:end_s - 1]
            body_no_base = strip_base(body).strip('\n')
            bs = re.search(r'[ \t]*base\.On_Start_Init[ \t]*\([ \t]*\)[ \t]*;[ \t]*\n?', start_body)
            if bs:
                new_start_body = start_body[:bs.end()] + body_no_base + '\n' + start_body[bs.end():]
            else:
                new_start_body = '\n' + body_no_base + '\n' + start_body

            if bos > s0:
                newt = t[:bos + 1] + new_start_body + t[end_s - 1:]
                newt = newt[:s0] + newt[end0:]
                t = newt
            else:
                newt = t[:s0] + t[end0:]
                ms2 = SIG_START.search(newt)
                _, bos2, end2 = block(newt, ms2)
                newt = newt[:bos2 + 1] + new_start_body + newt[end2 - 1:]
                t = newt
        else:
            new_body = re.sub(r'base\.OnEnable[ \t]*\([ \t]*\)', 'base.On_Start_Init()', body)
            # 只替换签名（保留缩进）
            head = t[s0:bo]
            head = re.sub(r'OnEnable[ \t]*\([ \t]*\)', 'On_Start_Init()', head, count=1)
            t = t[:s0] + head + '{' + new_body + '}' + t[end0:]

        b1 = (t.count('{'), t.count('}'))
        if ms:
            # 合并：删掉一个方法（少一对括号）
            assert b1 == (b0[0] - 1, b0[1] - 1), (f, b0, b1)
        else:
            assert b0 == b1, (f, b0, b1)
        write(p, t, enc, bom, sep)
        changed.append(f)

print('changed:', len(changed))
for c in changed: print('  ', c)

left = []
for dp, dn, fs in os.walk(root):
    for f in fs:
        if not f.endswith('.cs') or f == 'plantparent.cs':
            continue
        t, _, _, _ = read(os.path.join(dp, f))
        if 'override void OnEnable' in t:
            left.append(f)
print('remaining OnEnable:', left)

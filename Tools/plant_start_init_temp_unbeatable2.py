import os, shutil, re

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
    data = t.replace('\n', sep).encode('gb18030' if enc == 'gb18030' else 'utf-8')
    if bom and enc == 'utf-8-sig':
        data = b'\xef\xbb\xbf' + data
    open(p, 'wb').write(data)

def method_end_brace(t, name):
    import re
    ms = list(re.finditer(r'void\s+' + re.escape(name) + r'\s*\(', t))
    assert len(ms) == 1, ('method count', name, len(ms))
    start = ms[0].start()
    p = t.find('(', start)
    depth = 0
    i = p
    while i < len(t):
        c = t[i]
        if c == '(':
            depth += 1
        elif c == ')':
            depth -= 1
            if depth == 0:
                break
        i += 1
    j = i + 1
    while j < len(t) and t[j] in ' \t\r\n':
        j += 1
    assert j < len(t) and t[j] == '{', ('no brace', start)
    depth = 0
    k = j
    while k < len(t):
        c = t[k]
        if c == '/' and k + 1 < len(t) and t[k + 1] == '/':
            nl = t.find('\n', k); k = nl if nl >= 0 else len(t); continue
        if c == '/' and k + 1 < len(t) and t[k + 1] == '*':
            end = t.find('*/', k + 2); k = end + 2 if end >= 0 else len(t); continue
        if c == '"':
            k += 1
            while k < len(t):
                if t[k] == '\\': k += 2; continue
                if t[k] == '"': break
                k += 1
            k += 1; continue
        if c == "'":
            k += 1
            while k < len(t):
                if t[k] == '\\': k += 2; continue
                if t[k] == "'": break
                k += 1
            k += 1; continue
        if c == '{':
            depth += 1
        elif c == '}':
            depth -= 1
            if depth == 0:
                return j, k
        k += 1
    raise Exception('no matching brace')

LINE = 'temp_unbeatable = now_speed != 0 && (unbeatable || unbeatable_time > 0);'
bak = r'Tools\BeforePlantStartInitTempUnbeatable'

n = 0
for dp, dn, fs in os.walk(r'Assets\Resources\物体\植物'):
    for f in sorted(fs):
        if not f.endswith('.cs') or f in ('plantparent.cs', 'Event_plant_squash.cs'):
            continue
        p = os.path.join(dp, f)
        src = read(p)
        if 'class' not in src[0]:
            continue
        if not re.search(r'class\s+\w+\s*:\s*plantparent\b', src[0]):
            continue
        # 先从备份恢复（去掉刚才缩进错误的插入）
        bp = os.path.join(bak, f)
        assert os.path.exists(bp), f
        shutil.copy2(bp, p)
        t, enc, bom, sep = read(p)
        if LINE in t:
            print('skip (has line):', f); continue
        bstart, bend = method_end_brace(t, 'On_Start_Init')
        body = t[bstart + 1:bend]
        ind = '        '
        for ln in body.split('\n'):
            if ln.strip():
                ind = ln[:len(ln) - len(ln.lstrip())]
                break
        # 找到方法收尾 } 所在行的行首
        line_start = t.rfind('\n', 0, bend) + 1
        assert t[line_start:bend].strip() == '', (f, repr(t[line_start:bend]))
        t = t[:line_start] + ind + LINE + '\n' + t[line_start:]
        write(p, t, enc, bom, sep)
        n += 1
print('inserted into', n, 'plant scripts')

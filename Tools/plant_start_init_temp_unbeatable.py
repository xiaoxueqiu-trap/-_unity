import os, shutil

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

def find_method_brace(t, name):
    """返回 name 方法方法体的 { 位置和配对的 } 位置"""
    import re
    ms = list(re.finditer(r'void\s+' + re.escape(name) + r'\s*\(', t))
    assert len(ms) == 1, ('method count', name, len(ms))
    start = ms[0].start()
    if True:
        # 跳过参数括号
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
        # 找方法体的 {
        j = i + 1
        while j < len(t) and t[j] in ' \t\r\n':
            j += 1
        assert j < len(t) and t[j] == '{', ('no brace', start)
        # 括号匹配
        # 括号匹配
        depth = 0
        k = j
        while k < len(t):
            c = t[k]
            if c == '/' and k + 1 < len(t) and t[k + 1] == '/':
                nl = t.find('\n', k)
                k = nl if nl >= 0 else len(t)
                continue
            if c == '/' and k + 1 < len(t) and t[k + 1] == '*':
                end = t.find('*/', k + 2)
                k = end + 2 if end >= 0 else len(t)
                continue
            if c == '"':
                # 字符串（含 verbatim / 插值，按普通字符串跳过）
                k += 1
                while k < len(t):
                    if t[k] == '\\':
                        k += 2; continue
                    if t[k] == '"':
                        break
                    k += 1
                k += 1
                continue
            if c == "'":
                k += 1
                while k < len(t):
                    if t[k] == '\\':
                        k += 2; continue
                    if t[k] == "'":
                        break
                    k += 1
                k += 1
                continue
            if c == '{':
                depth += 1
            elif c == '}':
                depth -= 1
                if depth == 0:
                    return start, j, k
            k += 1
        return []

LINE = 'temp_unbeatable = now_speed != 0 && (unbeatable || unbeatable_time > 0);'

# 1) 撤销上次给 4 个植物 Awake 里加的 temp_unbeatable = true;
revert = r'Tools\BeforeImmediateUnbeatable'
for nm in ['Event_yintaozhadan.cs', 'Event_huobaolajiao.cs', 'Event_longqiujun.cs', 'Event_sanyecao.cs']:
    p = None
    for dp, dn, fs in os.walk(r'Assets\Resources\物体\植物'):
        if nm in fs:
            p = os.path.join(dp, nm); break
    t, enc, bom, sep = read(p)
    old = '        unbeatable = true;\n        temp_unbeatable = true;\n'
    new = '        unbeatable = true;\n'
    assert t.count(old) == 1, (nm, t.count(old))
    t = t.replace(old, new, 1)
    write(p, t, enc, bom, sep)
    print('reverted awake line:', nm)

# 2) 每个植物 On_Start_Init 末尾加一行
bak = r'Tools\BeforePlantStartInitTempUnbeatable'
os.makedirs(bak, exist_ok=True)
n = 0
for dp, dn, fs in os.walk(r'Assets\Resources\物体\植物'):
    for f in sorted(fs):
        if not f.endswith('.cs') or f == 'plantparent.cs' or f == 'Event_plant_squash.cs':
            continue
        p = os.path.join(dp, f)
        t, enc, bom, sep = read(p)
        if 'class' in t:
            import re
            m = re.search(r'class\s+\w+\s*:\s*plantparent\b', t)
            if not m:
                continue
        loc = find_method_brace(t, 'On_Start_Init')
        assert isinstance(loc, tuple), (f, loc)
        start, bstart, bend = loc
        # 已加过就跳过
        if LINE in t:
            print('skip (already):', f)
            continue
        # 以方法体第一条语句的缩进为准
        body = t[bstart + 1:bend]
        ind = '        '
        for ln in body.split('\n'):
            if ln.strip():
                ind = ln[:len(ln) - len(ln.lstrip())]
                break
        shutil.copy2(p, os.path.join(bak, f))
        t = t[:bend] + ind + LINE + '\n' + t[bend:]
        write(p, t, enc, bom, sep)
        n += 1
print('inserted into', n, 'plant scripts')

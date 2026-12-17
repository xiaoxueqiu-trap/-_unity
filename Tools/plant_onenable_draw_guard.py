import os, re, shutil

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

def find_block_body(body, start_key):
    """返回 (open_brace, close_brace) 相对 body 的位置"""
    m = re.search(re.escape(start_key), body)
    if not m:
        return None
    ob = body.index('{', m.end())
    depth = 0
    for k in range(ob, len(body)):
        if body[k] == '{':
            depth += 1
        elif body[k] == '}':
            depth -= 1
            if depth == 0:
                return (ob, k)
    return None

def method_span(t, sig_re):
    m = re.search(sig_re, t)
    if not m:
        return None
    ob = t.index('{', m.end())
    depth = 0
    for k in range(ob, len(t)):
        if t[k] == '{':
            depth += 1
        elif t[k] == '}':
            depth -= 1
            if depth == 0:
                return (m.start(), ob, k)
    raise Exception('brace')

def indent_block(block, n):
    return '\n'.join((' ' * n + l) if l.strip() else l for l in block.split('\n'))

root = r'Assets\Resources\物体\植物'
out = r'Tools\BeforePlantOnEnableDrawGuard'
os.makedirs(out, exist_ok=True)

n_caseA = 0
n_caseB = 0
n_skip = 0
for f in sorted(os.listdir(root)):
    if not f.endswith('.cs') or f == 'plantparent.cs':
        continue
    p = os.path.join(root, f)
    t, enc, bom, sep = read(p)
    on_en = method_span(t, r'protected\s+override\s+void\s+OnEnable\s*\(\s*\)')
    assert on_en, f
    ob, cb = on_en[1], on_en[2]
    body = t[ob + 1:cb]

    # 找绘制块
    mi = body.rfind('//绘制')
    assert mi >= 0, f
    mif = body.find('if (_renderer != null)', mi)
    assert mif >= 0, f
    ib = body.index('{', mif)
    depth = 0
    for k in range(ib, len(body)):
        if body[k] == '{':
            depth += 1
        elif body[k] == '}':
            depth -= 1
            if depth == 0:
                ie = k
                break
    block_start = body.rfind('\n', 0, mi) + 1
    block_end = ie + 1
    block = body[block_start:block_end]

    # 是否已包在 if (carddata != null) 里
    cd = find_block_body(body, 'if (carddata != null)')
    if cd and cd[0] < block_start < cd[1]:
        n_skip += 1
        continue

    shutil.copy2(p, os.path.join(out, f))

    if cd:
        # 已有 if (carddata != null)：把绘制块从末尾移进那个 if 里
        cd_open, cd_close = cd
        assert cd_close < block_start, f
        # 移除末尾块（含前面空行/换行）
        body1 = body[:block_start - 1] + body[block_end + 1:]
        # 找 carddata if 的右括号行首（原 body 中的位置，移除发生在其后不受影响）
        ls = body.rfind('\n', 0, cd_close) + 1
        body2 = body1[:ls] + '\n' + indent_block(block, 4) + '\n' + body1[ls:]
        body = body2
        n_caseA += 1
    else:
        wrapped = '        if (carddata != null)\n        {\n' + indent_block(block, 4) + '\n        }'
        body = body[:block_start] + wrapped + body[block_end:]
        n_caseB += 1

    t = t[:ob + 1] + body + t[cb:]
    assert t.count('{') == t.count('}'), (f, t.count('{'), t.count('}'))
    write(p, t, enc, bom, sep)

print('moved into existing guard:', n_caseA, ' wrapped new guard:', n_caseB, ' skipped:', n_skip)

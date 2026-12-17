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
    out = t.replace('\n', sep)
    data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
    if bom and enc == 'utf-8-sig':
        data = b'\xef\xbb\xbf' + data
    open(p, 'wb').write(data)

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
    raise Exception('brace mismatch')

def line_start(t, i):
    j = t.rfind('\n', 0, i)
    return j + 1

def extract_draw_block(t, on_start):
    ob, cb = on_start[1], on_start[2]
    body = t[ob:cb + 1]
    mi = body.rfind('//绘制')
    if mi < 0:
        raise Exception('no draw marker')
    # 找标记后面的 if (...) 的块
    mif = body.find('if (_renderer != null)', mi)
    if mif < 0:
        raise Exception('no renderer if')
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
    else:
        raise Exception('brace')
    # 从 //绘制 所在行行首到 if 块结束
    start = body.rfind('\n', 0, mi) + 1
    end = ie + 1
    block = body[start:end]
    return block

root = r'Assets\Resources\物体\植物'
out = r'Tools\BeforePlantOnEnableDraw'
os.makedirs(out, exist_ok=True)

changed = []
for f in sorted(os.listdir(root)):
    if not f.endswith('.cs') or f == 'plantparent.cs':
        continue
    p = os.path.join(root, f)
    t, enc, bom, sep = read(p)
    on_st = method_span(t, r'protected\s+override\s+void\s+On_Start_Init\s*\(\s*\)')
    if not on_st:
        print('SKIP no On_Start_Init', f)
        continue
    block = extract_draw_block(t, on_st)
    # 校验
    for need in ['_renderer.GetPropertyBlock', 'draw_event(_propBlock)', '_renderer.SetPropertyBlock(_propBlock)']:
        assert need in block, (f, need)
    on_en = method_span(t, r'protected\s+override\s+void\s+OnEnable\s*\(\s*\)')

    # 备份
    shutil.copy2(p, os.path.join(out, f))

    if on_en:
        # 已存在 OnEnable：把绘制块追加到方法结尾
        assert 'base.OnEnable()' in t[on_en[1]:on_en[2]], f
        close = on_en[2]  # '}' of OnEnable
        ls = line_start(t, close)
        # 该行缩进 + '}'
        t = t[:ls] + '\n' + block + '\n' + t[ls:]
        changed.append((f, 'append'))
    else:
        # 新建 OnEnable，插在 On_Start_Init 前
        sig_start = on_st[0]
        ls = line_start(t, sig_start)
        new_method = (
            '    protected override void OnEnable()\n'
            '    {\n'
            '        base.OnEnable();\n'
            '\n'
            + block + '\n'
            '    }\n'
            '\n'
        )
        t = t[:ls] + new_method + t[ls:]
        changed.append((f, 'new'))

    # 括号平衡
    assert t.count('{') == t.count('}'), (f, t.count('{'), t.count('}'))
    write(p, t, enc, bom, sep)

print('changed:', len(changed))
for c in changed:
    print(' ', c)

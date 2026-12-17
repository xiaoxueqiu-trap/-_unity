import os, re

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass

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

def extract_draw_block(t, on_start):
    ob, cb = on_start[1], on_start[2]
    body = t[ob:cb + 1]
    mi = body.find('//绘制')
    if mi < 0:
        return None
    mif = body.find('if (_renderer != null)', mi)
    if mif < 0:
        return None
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
    start = body.rfind('\n', 0, mi) + 1
    return body[start:ie + 1]

root = r'Assets\Resources\物体\植物'
for f in ['Event_bingua.cs', 'Event_heye.cs', 'Event_shuangzixiangrikui.cs', 'Event_longqiujun.cs', 'Event_xiangrikui.cs']:
    t = read(os.path.join(root, f)).replace('\r\n', '\n').replace('\r', '\n')
    on_st = method_span(t, r'protected\s+override\s+void\s+On_Start_Init\s*\(\s*\)')
    blk = extract_draw_block(t, on_st)
    print('=====', f, 'len', len(blk))
    print(blk)

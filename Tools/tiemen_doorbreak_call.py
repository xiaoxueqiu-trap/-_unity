import os

FILES = ['Event_tiemen.cs', 'Event_tiemenluzhang.cs', 'Event_tietongtiemen.cs']
BASE = r'Assets\Resources\物体\僵尸\普僵'

def read(p):
    b = open(p, 'rb').read()
    bom = b[:3] == b'\xef\xbb\xbf'
    try:
        s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
    except Exception:
        s = b.decode('gb18030'); enc = 'gb18030'
    return s, enc, bom

def write(p, t, enc, bom):
    data = t.encode('gb18030' if enc == 'gb18030' else 'utf-8')
    if bom and enc == 'utf-8-sig':
        data = b'\xef\xbb\xbf' + data
    open(p, 'wb').write(data)

MARK = 'skeleton.FindSlot("Zombie_screendoor1").A = 0;'

for f in FILES:
    p = os.path.join(BASE, f)
    s, enc, bom = read(p)
    crlf = '\r\n' in s
    t = s.replace('\r\n', '\n').replace('\r', '\n')
    b0 = (t.count('{'), t.count('}'))

    lines = t.split('\n')
    out = []
    added = 0
    for i, l in enumerate(lines):
        out.append(l)
        if MARK in l and '.A = 0;' in l:
            indent = l[:len(l) - len(l.lstrip())]
            # 1) 调用 waterline_set（门没了 -> 关掉水线）
            out.append(indent + 'waterline_set(false);')
            # 2) 同一块里没有 whitewater A=0 的话补上
            ctx = '\n'.join(lines[i:min(len(lines), i + 10)])
            if 'Zombie_screendoor_whitewater' not in ctx:
                out.append(indent + 'skeleton.FindSlot("Zombie_screendoor_whitewater").A = 0;')
            added += 1
    t = '\n'.join(out)

    b1 = (t.count('{'), t.count('}'))
    assert b1[0] - b0[0] == b1[1] - b0[1], (f, b0, b1)
    write(p, t.replace('\n', '\r\n') if crlf else t, enc, bom)
    print('patched', f, 'door-break sites:', added, 'braces', b0, '->', b1)

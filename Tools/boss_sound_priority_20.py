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
    d = t.replace('\n', sep).encode('gb18030' if enc == 'gb18030' else 'utf-8')
    if bom and enc == 'utf-8-sig':
        d = b'\xef\xbb\xbf' + d
    open(p, 'wb').write(d)

names = ['bossparent.cs', 'Event_boss1.cs', 'Event_boss10.cs', 'Event_boss10_leimi.cs',
         'Event_boss2.cs', 'Event_boss3.cs', 'Event_boss4.cs', 'Event_boss5.cs',
         'Event_boss6.cs', 'Event_boss7_1.cs', 'Event_boss7_2.cs', 'Event_boss7_3.cs',
         'Event_boss7_4.cs', 'Event_boss8.cs', 'Event_boss9.cs']

bak = r'Tools\BeforeBossSoundPriority20'
os.makedirs(bak, exist_ok=True)

for nm in names:
    p = None
    for dp, dn, fs in os.walk('Assets'):
        if nm in fs:
            p = os.path.join(dp, nm); break
    if not p:
        print('missing', nm); continue
    t, enc, bom, sep = read(p)
    if not os.path.exists(os.path.join(bak, nm)):
        shutil.copy2(p, os.path.join(bak, nm))
    # 从后往前处理，避免索引偏移
    inserts = []
    for m in re.finditer(r'GameWorld\.sound_play\s*\(', t):
        # 找调用开头 '('
        pstart = t.index('(', m.start())
        depth = 0
        i = pstart
        while i < len(t):
            c = t[i]
            if c == '/' and i + 1 < len(t) and t[i + 1] == '/':
                nl = t.find('\n', i); i = nl if nl >= 0 else len(t); continue
            if c == '/' and i + 1 < len(t) and t[i + 1] == '*':
                end = t.find('*/', i + 2); i = end + 2 if end >= 0 else len(t); continue
            if c == '"':
                i += 1
                while i < len(t):
                    if t[i] == '\\': i += 2; continue
                    if t[i] == '"': break
                    i += 1
                i += 1; continue
            if c == "'":
                i += 1
                while i < len(t):
                    if t[i] == '\\': i += 2; continue
                    if t[i] == "'": break
                    i += 1
                i += 1; continue
            if c == '(':
                depth += 1
            elif c == ')':
                depth -= 1
                if depth == 0:
                    break
            i += 1
        inner = t[pstart + 1:i]
        # 顶层逗号个数
        d = 0; commas = 0; j = 0
        while j < len(inner):
            c = inner[j]
            if c == '"':
                j += 1
                while j < len(inner):
                    if inner[j] == '\\': j += 2; continue
                    if inner[j] == '"': break
                    j += 1
            elif c in '([{': d += 1
            elif c in ')]}': d -= 1
            elif c == ',' and d == 0: commas += 1
            j += 1
        if commas != 0:
            print('  multi-arg call in', nm, ':', inner.strip()[:80])
            continue
        inserts.append(i)
    for i in reversed(inserts):
        t = t[:i] + ', 0' + t[i:]
    assert t.count('{') == t.count('}'), nm
    write(p, t, enc, bom, sep)
    print('%s: %d calls -> , 0' % (nm, len(inserts)))

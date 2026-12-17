import os, re

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e, b[:3] == b'\xef\xbb\xbf'
        except Exception:
            pass
    return None, None, False

def sites(cls):
    out = []
    for dp, dn, fs in os.walk('Assets'):
        for f in fs:
            if not f.endswith('.cs'):
                continue
            q = os.path.join(dp, f)
            s, enc, bom = read(q)
            if s is None:
                continue
            nl = '\r\n' if '\r\n' in s else '\n'
            L = s.split(nl)
            for i, l in enumerate(L):
                if ('GetComponent<' + cls + '>') in l:
                    m = re.match(r'\s*(?:var\s+)?([\w\.]+)\s*=[^=]', l)
                    if not m:
                        print('  !! 非赋值形式:', q.split('\\')[-1], i + 1, l.strip()[:100])
                        continue
                    out.append((q, i, m.group(1)))
    return out

def plan(cls):
    rows = []
    for q, idx, var in sites(cls):
        s, enc, bom = read(q)
        nl = '\r\n' if '\r\n' in s else '\n'
        L = s.split(nl)
        cre_indent = len(re.match(r'[ \t]*', L[idx]).group(0))
        last = idx
        k = idx + 1
        while k < len(L):
            line = L[k]
            st = line.strip()
            ind = len(re.match(r'[ \t]*', line).group(0))
            if st.startswith('}') and ind <= cre_indent:
                break
            if re.match(r'\s*' + re.escape(var) + r'\s*\.', line):
                last = k
            k += 1
        rows.append((q, idx, var, last, L))
    return rows

for cls in ['Event_zombieboom', 'Event_boss8fuhuopartical']:
    print('#' * 30, cls)
    rows = plan(cls)
    print('sites:', len(rows))
    for q, idx, var, last, L in rows:
        print('--- %s:%d var=%s insert-after=%d' % (os.path.basename(q), idx + 1, var, last + 1))
        for j in range(max(idx, last - 2), min(len(L), last + 2)):
            mark = '>>' if j == last else '  '
            print('%s %4d %s' % (mark, j + 1, L[j].strip()[:120]))

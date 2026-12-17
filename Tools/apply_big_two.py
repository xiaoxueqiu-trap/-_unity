import os, re, sys

DRY = os.environ.get('DRY', '1') == '1'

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

def class_path(cls):
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        for f in fs:
            if not f.endswith('.cs'):
                continue
            q = os.path.join(dp, f)
            st, enc, bom = read(q)
            if st and ('class ' + cls + ' : MonoBehaviour') in st:
                return q
    return None

def convert(q, cls):
    s, enc, bom = read(q)
    nl = '\r\n' if '\r\n' in s else '\n'
    assert ('class ' + cls + ' : MonoBehaviour') in s, (q, 'decl')
    s = s.replace('class ' + cls + ' : MonoBehaviour', 'class ' + cls + ' : UnitScript', 1)
    s = re.sub(r'[ \t]*private bool is_inited;' + re.escape(nl) + r'(?:' + re.escape(nl) + r')?', '', s, count=1)
    pat = re.compile(
        r'[ \t]*//创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）' + re.escape(nl) +
        r'[ \t]*public void Event_Init_Set\(\)' + re.escape(nl) +
        r'[ \t]*\{' + re.escape(nl) +
        r'[ \t]*if \(is_inited\)' + re.escape(nl) +
        r'[ \t]*return;' + re.escape(nl) +
        r'[ \t]*is_inited = true;' + re.escape(nl) +
        re.escape(nl) +
        r'[ \t]*')
    assert pat.search(s), (q, 'init')
    s = pat.sub('    public override void Start_Init()' + nl + '    {' + nl + '        ', s, count=1)
    pat_start = re.compile(
        re.escape(nl) + r'[ \t]*(?:private |public |protected )?void Start\(\)' + re.escape(nl) +
        r'[ \t]*\{' + re.escape(nl) +
        r'[ \t]*Event_Init_Set\(\);' + re.escape(nl) +
        r'[ \t]*\}' + re.escape(nl))
    assert pat_start.search(s), (q, 'start')
    s = pat_start.sub(nl, s, count=1)
    write(q, s, enc, bom)

def plan(cls):
    rows = []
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
                if ('GetComponent<' + cls + '>') not in l:
                    continue
                m = re.match(r'\s*(?:var\s+)?([\w\.]+)\s*=[^=]', l)
                if not m:
                    print('!! not assignment:', f, i + 1, l.strip()[:100])
                    continue
                var = m.group(1)
                cre = len(re.match(r'[ \t]*', l).group(0))
                last = i
                k = i + 1
                while k < len(L):
                    line = L[k]
                    st = line.strip()
                    ind = len(re.match(r'[ \t]*', line).group(0))
                    if st.startswith('}') and ind <= cre:
                        break
                    if ind == cre and re.match(r'\s*' + re.escape(var) + r'\s*\.', line):
                        last = k
                    k += 1
                rows.append((q, i, var, last, L))
    return rows

for cls in sys.argv[1:]:
    print('#' * 20, cls)
    rows = plan(cls)
    print('sites', len(rows))
    for q, i, var, last, L in rows:
        print('--- %s:%d var=%s insert-after=%d' % (os.path.basename(q), i + 1, var, last + 1))
        for j in range(max(i, last - 1), min(len(L), last + 2)):
            print('%s %4d %s' % ('>>' if j == last else '  ', j + 1, L[j].strip()[:110]))
    if DRY:
        continue
    q = class_path(cls)
    convert(q, cls)
    by = {}
    for pq, i, var, last, L in rows:
        by.setdefault(pq, []).append((last, var))
    for pq, items in by.items():
        s, enc, bom = read(pq)
        nl = '\r\n' if '\r\n' in s else '\n'
        L = s.split(nl)
        for last, var in sorted(items, reverse=True):
            indent = re.match(r'[ \t]*', L[last]).group(0)
            L.insert(last + 1, indent + var + '.Start_Init();')
        write(pq, nl.join(L), enc, bom)
    print('converted + inserted', len(rows))

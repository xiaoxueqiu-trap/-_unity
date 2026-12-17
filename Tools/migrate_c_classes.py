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

def class_file(cls):
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        for f in fs:
            if f == cls + '.cs':
                return os.path.join(dp, f)
    return None

def convert_class(q, cls):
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
    if not DRY:
        write(q, s, enc, bom)
    return s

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
                        continue  # 非 "<var> = ..." 形式，人工处理
                    out.append((q, i, m.group(1)))
    return out

def plan(all_sites):
    """对每个创建点：从下一行开始，连续属于该变量的语句之后插入"""
    plan = []
    for q, idx, var in all_sites:
        s, enc, bom = read(q)
        nl = '\r\n' if '\r\n' in s else '\n'
        L = s.split(nl)
        vpref = re.escape(var) + r'\s*\.'
        cre_indent = len(re.match(r'[ \t]*', L[idx]).group(0))
        last = idx
        k = idx + 1
        while k < len(L):
            line = L[k]
            st = line.strip()
            ind = len(re.match(r'[ \t]*', line).group(0))
            if st.startswith('}') and ind <= cre_indent:
                break
            if re.match(r'\s*' + vpref, line):
                last = k
            k += 1
        indent = re.match(r'[ \t]*', L[last]).group(0)
        plan.append((q, last, indent + var + '.Start_Init();'))
    return plan

classes = sys.argv[1:]
print('处理类:', classes)
problems = 0
for cls in classes:
    q = class_file(cls)
    if not q:
        print('!! 找不到文件', cls); problems += 1; continue
    ss = sites(cls)
    pl = plan(ss)
    print('=' * 20, cls, 'sites', len(ss))
    for (q2, idx, var), (pq, last, ins) in zip(ss, pl):
        print('   %-34s create@%d var=%-10s insert-after=%d  %s' % (os.path.basename(q2), idx + 1, var, last + 1, ins.strip()))
    if DRY:
        continue
    convert_class(q, cls)
    # 从后往前插入，避免行号偏移
    by_file = {}
    for pq, last, ins in pl:
        by_file.setdefault(pq, []).append((last, ins))
    for pq, items in by_file.items():
        s, enc, bom = read(pq)
        nl = '\r\n' if '\r\n' in s else '\n'
        L = s.split(nl)
        for last, ins in sorted(items, reverse=True):
            L.insert(last + 1, ins)
        write(pq, nl.join(L), enc, bom)
    print('   converted +', len(pl), 'calls')
print('problems', problems)

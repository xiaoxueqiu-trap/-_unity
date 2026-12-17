import re, os, glob, json

LOG = r'C:\Users\Lenovo\AppData\Local\Unity\Editor\Editor.log'

def read_file(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b, b.decode(e), e, b[:3] == b'\xef\xbb\xbf'
        except Exception:
            pass
    raise RuntimeError('decode fail ' + p)

def write_file(p, s, enc, bom):
    data = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
    if bom and enc == 'utf-8-sig':
        data = b'\xef\xbb\xbf' + data
    open(p, 'wb').write(data)

def parse_warnings():
    data = open(LOG, 'r', encoding='utf-8', errors='replace').read().split('\n')
    last = max([i for i, l in enumerate(data) if 'Csc Library/Bee' in l] or [0])
    out = []
    for l in data[last:]:
        if 'warning CS0414' not in l:
            continue
        m = re.match(r'(Assets\\[^\s]+\.cs)\((\d+),\d+\): warning CS0414: 字段“(.+?)”', l.strip())
        if m:
            out.append(dict(file=m.group(1), line=int(m.group(2)), full=m.group(3)))
            continue
        # mojibake path: 从消息里取字段名，再按文件名定位
        m2 = re.search(r'warning CS0414: 字段“(.+?)”', l)
        m3 = re.match(r'(Assets\\.*?\.cs)\((\d+),', l.strip())
        if m2 and m3:
            out.append(dict(file=m3.group(1), line=int(m3.group(2)), full=m2.group(1)))
    return out

def resolve(p):
    p = p.replace('\\', os.sep)
    if os.path.exists(p):
        return p
    # 处理日志里的乱码路径：按文件名找
    name = os.path.basename(p)
    hits = [q for q in glob.glob('Assets/**/' + name, recursive=True)]
    if len(hits) == 1:
        return hits[0].replace('/', os.sep)
    return None

def plan_field(path, line_hint, member):
    raw, s, enc, bom = read_file(path)
    nl = '\r\n' if '\r\n' in s else '\n'
    L = s.split(nl)
    # 找声明行
    idx = None
    for i in range(max(0, line_hint - 6), min(len(L), line_hint + 6)):
        if re.search(r'\b' + re.escape(member) + r'\b', L[i]) and re.search(r'(private|protected|public|internal)\s', L[i]):
            idx = i
            break
    if idx is None:
        return None, 'decl-not-found'
    remove = {idx}
    # 前置 attribute
    j = idx - 1
    while j >= 0 and L[j].strip().startswith('['):
        remove.add(j)
        j -= 1
    # 其它出现
    for i, l in enumerate(L):
        if i in remove:
            continue
        if not re.search(r'\b' + re.escape(member) + r'\b', l):
            continue
        t = l.strip()
        if re.fullmatch(re.escape(member) + r'\s*=\s*[^;]+;', t):
            rhs = t.split('=', 1)[1]
            if re.search(r'[\(\)]|\+\+|--|\bnew\b', rhs):
                return None, 'rhs-side-effect: ' + t[:60]
            remove.add(i)
        elif re.fullmatch(re.escape(member) + r'\s*(\+\+|--);', t):
            remove.add(i)
        else:
            return None, 'complex-usage: ' + t[:80]
    return dict(path=path, remove=sorted(remove), member=member, enc=enc, bom=bom), None

if __name__ == '__main__':
    ws = parse_warnings()
    seen = set()
    ok, skip = [], []
    for w in ws:
        key = (w['file'], w['full'])
        if key in seen:
            continue
        seen.add(key)
        path = resolve(w['file'])
        if not path:
            skip.append((w['file'], w['full'], 'file-not-found'))
            continue
        member = w['full'].split('.')[-1]
        plan, err = plan_field(path, w['line'], member)
        if plan:
            ok.append(plan)
        else:
            skip.append((w['file'], w['full'], err))
    print('unique fields', len(seen), 'fixable', len(ok), 'skipped', len(skip))
    for s in skip:
        print('SKIP', os.path.basename(s[0]), s[1], '->', s[2])
    json.dump(ok, open(r'Tools\cs0414_plan.json', 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    print('plan saved')

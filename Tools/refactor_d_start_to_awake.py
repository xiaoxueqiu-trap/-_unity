import os, re, json

DRY = os.environ.get("DRY", "1") == "1"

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

def span(s, name):
    m = re.search(r'[ \t]*(?:public|private|protected)?[ \t]*(?:override[ \t]+|virtual[ \t]+)?[\w<>\[\]]+[ \t]+' + name + r'[ \t]*\([^)]*\)[ \t]*\r?\n?[ \t]*\{', s)
    if not m:
        return None
    j = m.end() - 1
    depth = 0
    for k in range(j, len(s)):
        if s[k] == '{':
            depth += 1
        elif s[k] == '}':
            depth -= 1
            if depth == 0:
                return (m.start(), j, k)
    return None

files = {}
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        q = os.path.join(dp, f)
        s, enc, bom = read(q)
        if s is None:
            continue
        files[q] = (s, enc, bom)

mounted = set(l.strip() for l in open("Tools/scene_mounted_scripts.txt", encoding="utf-8") if l.strip())

targets = []
for q, (s, enc, bom) in files.items():
    sp = span(s, 'Start')
    if not sp:
        continue
    body = s[sp[1] + 1:sp[2]]
    if not body.strip():
        continue
    cm = re.search(r'class\s+(\w+)\s*:\s*(\w+)', s)
    cls, base = (cm.group(1), cm.group(2)) if cm else ('?', '?')
    if q in mounted:
        continue
    if base != 'MonoBehaviour':
        continue
    if 'base.Start()' in body:
        continue
    pub = set(re.findall(r'\bpublic\s+(?:[\w<>\[\],\s\.]+?)\s+(\w+)\s*[;=]', s))
    if any(re.search(r'\b' + re.escape(p) + r'\b', body) for p in pub):
        continue
    targets.append((q, cls))

print('D 类数量:', len(targets))
for q, cls in targets:
    print('  %-64s %s' % (q.replace('Assets\\Resources\\', ''), cls))

changed = []
for q, cls in targets:
    s, enc, bom = files[q]
    sp = span(s, 'Start')
    ds, bs, be = sp
    body = s[bs + 1:be]
    aw = span(s, 'Awake')

    if aw is not None:
        # 合并到已有 Awake 里（先插后删，注意索引）
        ads, abs_, abe = aw
        insert = '\r\n' if '\r\n' in s else '\n'
        head = body
        if not head.startswith('\n') and not head.startswith('\r'):
            head = insert + head
        s2 = s[:abe] + head.rstrip('\r\n') + insert + '    ' + s[abe:]
        # 删除 Start（位置在 Awake 之后/之前都可能，重新计算）
        sp2 = span(s2, 'Start')
        assert sp2, q
        d2s, d2b, d2e = sp2
        end = d2e + 1
        # 吃掉后面的空行
        while end < len(s2) and s2[end] in '\r\n':
            end += 1
        s2 = s2[:d2s] + s2[end:]
        changed.append((q, 'merged into Awake'))
    else:
        # 直接把 start 改名 awake
        decl = s[ds:bs]
        new_decl = re.sub(r'\bStart\b', 'Awake', decl, count=1)
        assert 'Awake' in new_decl, q
        s2 = s[:ds] + new_decl + s[bs:]
        changed.append((q, 'renamed Start -> Awake'))

    # 校验
    if s2.count('{') != s2.count('}'):
        print('!! brace mismatch, skip:', q)
        continue
    if not DRY:
        write(q, s2, enc, bom)

print()
print('已修改:', len(changed))
for q, how in changed:
    print('  %-64s %s' % (q.replace('Assets\\Resources\\', ''), how))

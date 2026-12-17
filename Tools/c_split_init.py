import os, re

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

mounted = set(l.strip() for l in open('Tools/scene_mounted_scripts.txt', encoding='utf-8') if l.strip())

targets = []
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        q = os.path.join(dp, f)
        if q in mounted:
            continue
        s, enc, bom = read(q)
        if s is None:
            continue
        sp = span(s, 'Start')
        if not sp:
            continue
        body = s[sp[1] + 1:sp[2]]
        if not body.strip():
            continue
        cm = re.search(r'class\s+(\w+)\s*:\s*(\w+)', s)
        if not cm:
            continue
        cls, base = cm.group(1), cm.group(2)
        if base != 'MonoBehaviour' or 'base.Start()' in body:
            continue
        pub = set(re.findall(r'\bpublic\s+(?:[\w<>\[\],\s\.]+?)\s+(\w+)\s*[;=]', s))
        used = sorted(p for p in pub if re.search(r'\b' + re.escape(p) + r'\b', body))
        if not used:
            continue
        targets.append(q)

print('C 类待处理:', len(targets))
if DRY:
    for q in targets:
        print('  ', q.replace('Assets\\Resources\\', ''))

changed = 0
for q in targets:
    s, enc, bom = read(q)
    sp = span(s, 'Start')
    ds, bs, be = sp
    body = s[bs + 1:be]
    nl = '\r\n' if '\r\n' in s else '\n'
    indent = '    '

    # 方法体缩进：保持原样（body 自带换行和缩进）
    decl = s[ds:bs]
    is_virtual = 'virtual' in decl
    is_protected = 'protected' in decl
    is_public = 'public' in decl
    start_mods = ('protected ' if is_protected else ('public ' if is_public else '')) + ('virtual ' if is_virtual else '')
    init_mods = 'public ' + ('virtual ' if is_virtual else '')

    new_block = (
        indent + 'private bool is_inited;' + nl +
        nl +
        indent + '//创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）' + nl +
        indent + init_mods + 'void Event_Init_Set()' + nl +
        indent + '{' + nl +
        indent + '    if (is_inited)' + nl +
        indent + '        return;' + nl +
        indent + '    is_inited = true;' + nl +
        body.rstrip('\r\n') + nl +
        indent + '}' + nl +
        nl +
        indent + start_mods + 'void Start()' + nl +
        indent + '{' + nl +
        indent + '    Event_Init_Set();' + nl +
        indent + '}'
    )
    s2 = s[:ds] + new_block + s[be + 1:]
    if s2.count('{') != s2.count('}'):
        print('!! brace mismatch:', q)
        continue
    if not DRY:
        write(q, s2, enc, bom)
    changed += 1

print('processed:', changed)

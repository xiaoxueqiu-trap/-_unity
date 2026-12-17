import os, re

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

def find_file(name, sub):
    for dp, dn, fs in os.walk(sub):
        if name in fs:
            return os.path.join(dp, name)
    return None

def block(t, m):
    ob = t.index('{', m.end())
    depth = 0
    for k in range(ob, len(t)):
        if t[k] == '{':
            depth += 1
        elif t[k] == '}':
            depth -= 1
            if depth == 0:
                return m.start(), ob, k + 1
    raise Exception('brace mismatch')

root = r'Assets\Resources\物体\僵尸'

# ---------- 1) zombie_normal.cs 字段 ----------
p = os.path.join(root, 'zombie_normal.cs')
t, enc, bom, sep = read(p)
for old, new in [
    ('    protected Transform butter_hat;', '    [SerializeField] protected Transform butter_hat;'),
    ('    protected Transform ice_shadow;', '    [SerializeField] protected Transform ice_shadow;'),
    ('    protected Transform main_child;', '    [SerializeField] protected Transform main_child;'),
    ('    [HideInInspector] public SkeletonAnimation skeletonAnimation;',
     '    [SerializeField] protected SkeletonAnimation skeletonAnimation;\n    // skeletonAnimation 改为受保护字段后，给外部脚本只读访问\n    public SkeletonAnimation SkeletonAnimation => skeletonAnimation;'),
]:
    assert t.count(old) == 1, (old, t.count(old))
    t = t.replace(old, new, 1)
write(p, t, enc, bom, sep)
print('zombie_normal.cs patched')

# ---------- 2) 外部对 skeletonAnimation 的访问 ----------
for fn, a, b in [('Event_ciligu.cs', 'component.skeletonAnimation', 'component.SkeletonAnimation'),
                 ('Event_hete_jianguo.cs', 'main.skeletonAnimation', 'main.SkeletonAnimation')]:
    q = find_file(fn, r'Assets\Resources')
    tt, e, bm, sp = read(q)
    n = tt.count(a)
    assert n > 0, fn
    tt = tt.replace(a, b)
    write(q, tt, e, bm, sp)
    print(fn, 'skeletonAnimation access replaced:', n)

# ---------- 3) zombie 子类脚本 Awake ----------
SIG = re.compile(r'[ \t]*(?:protected|public|private)[ \t]+override[ \t]+void[ \t]+Awake[ \t]*\([ \t]*\)')
REMOVE = [
    re.compile(r'^[ \t]*main = transform\.GetChild\(0\);[ \t]*\n', re.M),
    re.compile(r'^[ \t]*main_child = main\.GetChild\(0\);[ \t]*\n', re.M),
    re.compile(r'^[ \t]*sorting_group = [^\n]*;[ \t]*\n', re.M),
    re.compile(r'^[ \t]*_renderer = main_child\.GetComponent<[^>]+>\(\);[ \t]*\n', re.M),
    re.compile(r'^[ \t]*skeletonAnimation = main_child\.GetComponent<SkeletonAnimation>\(\);[ \t]*\n', re.M),
    re.compile(r'^[ \t]*butter_hat = [^\n]*;[ \t]*\n', re.M),
    re.compile(r'^[ \t]*ice_shadow = [^\n]*;[ \t]*\n', re.M),
    re.compile(r'^[ \t]*butter_hat\.gameObject\.SetActive\(false\);[ \t]*\n', re.M),
    re.compile(r'^[ \t]*ice_shadow\.gameObject\.SetActive\(false\);[ \t]*\n', re.M),
    re.compile(r'^[ \t]*var main_child2 = main_child\.GetChild\(1\);[ \t]*\n', re.M),
]

changed = []
for dp, dn, fs in os.walk(root):
    for f in sorted(fs):
        if not f.endswith('.cs') or f in ('zombie_normal.cs', 'zombieparent.cs', 'gongyuan_parent.cs'):
            continue
        q = os.path.join(dp, f)
        s, e, bm, sp = read(q)
        if ': zombie_normal' not in s:
            continue
        m = SIG.search(s)
        if not m:
            continue
        s0, ob, end = block(s, m)
        body = s[ob + 1:end - 1]
        nbody = body
        for rx in REMOVE:
            nbody = rx.sub('', nbody)
        if nbody != body:
            s = s[:ob + 1] + nbody + s[end - 1:]
        # _renderer 序列化
        s = re.sub(r'^([ \t]*)private Renderer _renderer;[ \t]*$',
                   r'\1[SerializeField] private Renderer _renderer;', s, flags=re.M)
        write(q, s, e, bm, sp)
        if nbody != body or '_renderer' in s:
            changed.append(f)
print('zombie scripts changed:', len(changed))
for c in changed:
    print('  ', c)

# ---------- 4) 残留检查 ----------
left = []
for dp, dn, fs in os.walk(root):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        s, _, _, _ = read(os.path.join(dp, f))
        if ': zombie_normal' not in s:
            continue
        m = SIG.search(s)
        if not m:
            continue
        s0, ob, end = block(s, m)
        body = s[ob + 1:end - 1]
        for pat in ['main = transform.', 'main_child = main.', 'sorting_group = ', '_renderer = main_child',
                    'skeletonAnimation = main_child', 'butter_hat = ', 'ice_shadow = ',
                    'butter_hat.gameObject.SetActive(false)', 'ice_shadow.gameObject.SetActive(false)']:
            if pat in body:
                left.append((f, pat))
print('leftover in Awake:', left)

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

root = r'Assets\Resources\物体\植物'

# 1) plantparent.cs: main_child 序列化
p = os.path.join(root, 'plantparent.cs')
t, enc, bom, sep = read(p)
old = '    protected Transform main_child;'
new = '    [SerializeField] protected Transform main_child;'
assert t.count(old) == 1, ('main_child decl', t.count(old))
t = t.replace(old, new, 1)
write(p, t, enc, bom, sep)
print('plantparent.cs: main_child serialized')

# 2) 各植物脚本
REMOVE = [
    re.compile(r'^[ \t]*main = transform\.GetChild\(0\);[ \t]*\n', re.M),
    re.compile(r'^[ \t]*main_child = main\.GetChild\(0\);[ \t]*\n', re.M),
    re.compile(r'^[ \t]*sorting_group = main[^\n]*;[ \t]*\n', re.M),
    re.compile(r'^[ \t]*_renderer = main_child\.GetComponent<\w+>\(\);[ \t]*\n', re.M),
    re.compile(r'^[ \t]*skeletonAnimation = main_child\.GetComponent<SkeletonAnimation>\(\);[ \t]*\n', re.M),
]

changed = []
for dp, dn, fs in os.walk(root):
    for f in sorted(fs):
        if not f.endswith('.cs') or f == 'plantparent.cs':
            continue
        q = os.path.join(dp, f)
        t, enc, bom, sep = read(q)
        if ': plantparent' not in t:
            continue
        b0 = (t.count('{'), t.count('}'))
        t2 = t
        for rx in REMOVE:
            t2 = rx.sub('', t2)
        # 声明加 [SerializeField]
        t2 = re.sub(r'^([ \t]*)SkeletonAnimation skeletonAnimation;[ \t]*$',
                    r'\1[SerializeField] SkeletonAnimation skeletonAnimation;', t2, flags=re.M)
        t2 = re.sub(r'^([ \t]*)private (Renderer|SpriteRenderer) _renderer;[ \t]*$',
                    r'\1[SerializeField] private \2 _renderer;', t2, flags=re.M)
        if t2 != t:
            b1 = (t2.count('{'), t2.count('}'))
            assert b0 == b1, (f, b0, b1)
            write(q, t2, enc, bom, sep)
            changed.append(f)

print('scripts changed:', len(changed))
for c in changed:
    print('  ', c)

# 3) 检查残留
left = []
for dp, dn, fs in os.walk(root):
    for f in fs:
        if not f.endswith('.cs') or f == 'plantparent.cs':
            continue
        t, _, _, _ = read(os.path.join(dp, f))
        if ': plantparent' not in t:
            continue
        for pat in ['main = transform.GetChild(0);', 'main_child = main.GetChild(0);',
                    'sorting_group = main', '_renderer = main_child.GetComponent',
                    'skeletonAnimation = main_child.GetComponent']:
            if pat in t:
                left.append((f, pat))
print('leftover assignments:', left)

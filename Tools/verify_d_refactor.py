import os, re, difflib

bak_root = r'Tools\D_backup'
files = [os.path.join(dp, f) for dp, dn, fs in os.walk(bak_root) for f in fs if f.endswith('.cs')]
print('backup files:', len(files))

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e
        except Exception:
            pass
    return None, None

bad = []
for bp in files:
    rel = os.path.relpath(bp, bak_root)
    new = os.path.join(r'Assets\Resources', rel)
    if not os.path.exists(new):
        bad.append((rel, 'missing'))
        continue
    s, enc = read(new)
    if s is None:
        bad.append((rel, 'decode'))
        continue
    if s.count('{') != s.count('}'):
        bad.append((rel, 'brace %d/%d' % (s.count('{'), s.count('}'))))
    if re.search(r'\bvoid\s+Start\s*\(', s):
        bad.append((rel, 'still has Start'))
    if not re.search(r'\bvoid\s+Awake\s*\(', s):
        bad.append((rel, 'no Awake'))

print('problems:', len(bad))
for b in bad:
    print('  ', b)

print()
print('=== 样例 diff（前 3 个）===')
for bp in files[:3]:
    rel = os.path.relpath(bp, bak_root)
    new = os.path.join(r'Assets\Resources', rel)
    a, _ = read(bp)
    b_, _ = read(new)
    d = list(difflib.unified_diff(a.replace('\r', '').split('\n'), b_.replace('\r', '').split('\n'),
                                  fromfile='old/' + rel, tofile='new/' + rel, lineterm='', n=3))
    print('\n'.join(d[:40]))
    print('-' * 60)

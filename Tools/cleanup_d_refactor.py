import os, re

bak_root = r'Tools\D_backup'
files = [os.path.join(dp, f) for dp, dn, fs in os.walk(bak_root) for f in fs if f.endswith('.cs')]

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

for bp in files:
    rel = os.path.relpath(bp, bak_root)
    p = os.path.join(r'Assets\Resources', rel)
    s, enc, bom = read(p)
    if s is None:
        continue
    nl = '\r\n' if '\r\n' in s else '\n'
    L = s.split(nl)
    out = []
    for line in L:
        st = line.strip()
        # 1) 纯空白行 → 空行
        if st == '' and line != '':
            out.append('')
            continue
        # 2) 删掉孤立的 Unity 模板注释
        if st == '// Start is called before the first frame update':
            continue
        out.append(line)
    s2 = nl.join(out)
    if s2 != s:
        write(p, s2, enc, bom)

print('cleaned', len(files), 'files')

# 重新校验
bad = 0
for bp in files:
    rel = os.path.relpath(bp, bak_root)
    p = os.path.join(r'Assets\Resources', rel)
    s, enc, bom = read(p)
    if s.count('{') != s.count('}'):
        print('brace mismatch:', rel)
        bad += 1
    if re.search(r'\bvoid\s+Start\s*\(', s):
        print('still Start:', rel)
        bad += 1
print('problems:', bad)

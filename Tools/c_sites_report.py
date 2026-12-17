import os, re, json

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e, b[:3] == b'\xef\xbb\xbf'
        except Exception:
            pass
    return None, None, False

# 剩余的 C 类（还没迁的）
done = {'Event_plant_squash', 'Event_stuff_throw', 'Event_dirt_zombiemake'}
c_files = []
for dp, dn, fs in os.walk(r'Tools\C_backup'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        rel = os.path.relpath(os.path.join(dp, f), r'Tools\C_backup')
        c_files.append(os.path.join(r'Assets\Resources', rel))

classes = {}
for q in c_files:
    s, enc, bom = read(q)
    m = re.search(r'\bclass\s+(\w+)\s*:\s*([\w\.]+)', s)
    if m:
        classes[m.group(1)] = q

# 谁被继承
all_bases = {}
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        q = os.path.join(dp, f)
        s, enc, bom = read(q)
        if s is None:
            continue
        m = re.search(r'\bclass\s+(\w+)\s*:\s*([\w\.]+)', s)
        if m:
            all_bases[m.group(2)] = all_bases.get(m.group(2), 0) + 1

print('C 类:', len(classes))
print('有子类的 C 类（先跳过）:')
for c in sorted(classes):
    if all_bases.get(c):
        print('   ', c, 'children=', all_bases[c])

# 找创建点
def sites_for(cls):
    out = []
    for dp, dn, fs in os.walk('Assets'):
        for f in fs:
            if not f.endswith('.cs'):
                continue
            q = os.path.join(dp, f)
            s, enc, bom = read(q)
            if s is None:
                continue
            L = s.replace('\r', '').split('\n')
            for i, l in enumerate(L):
                if ('GetComponent<' + cls + '>') in l:
                    out.append((q, i, l.strip()[:120]))
    return out

for c in sorted(classes):
    if all_bases.get(c):
        continue
    ss = sites_for(c)
    print('%-30s sites=%d' % (c, len(ss)))
    for q, i, l in ss[:3]:
        print('      %s:%d %s' % (os.path.basename(q), i + 1, l))

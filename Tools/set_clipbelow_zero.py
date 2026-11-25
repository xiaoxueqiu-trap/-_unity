import os, re, sys

roots = [r'Assets\Resources\精灵\僵尸', r'Assets\Resources\精灵\植物']

files = []
for root in roots:
    for dp, dn, fs in os.walk(root):
        for f in fs:
            if f.endswith('.mat'):
                files.append(os.path.join(dp, f))
files.sort()

changed = []
inserted = []
already = 0
errors = []

for p in files:
    raw = open(p, 'rb').read()
    s = raw.decode('utf-8')
    m = re.search(r'^    - _ClipBelow: ([\d.\-]+)$', s, re.M)
    if m:
        if m.group(1) == '0':
            already += 1
            continue
        s2 = s[:m.start()] + '    - _ClipBelow: 0' + s[m.end():]
        assert s2 != s
        open(p, 'wb').write(s2.encode('utf-8'))
        changed.append((p, m.group(1)))
    else:
        # 没有该属性 -> 显式补成 0（Spine-Skeleton 默认虽然是 0，但补齐更保险）
        anchor = '    - _ClipBottomY:'
        if anchor in s:
            s2 = s.replace(anchor, '    - _ClipBelow: 0\n' + anchor, 1)
            open(p, 'wb').write(s2.encode('utf-8'))
            inserted.append(p)
        else:
            errors.append(p)

print('changed to 0 :', len(changed))
print('inserted     :', len(inserted))
print('already 0    :', already)
print('errors       :', len(errors))
for p, v in changed[:80]:
    print('  ', v, '->', '0', p)
for p in inserted:
    print('   +', p)
for p in errors:
    print('   !', p)

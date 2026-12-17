import re

p = r'Assets\Resources\物体\僵尸\gongyuan_parent.cs'
b = open(p, 'rb').read()
s = b.decode('utf-8-sig') if b[:3] == b'\xef\xbb\xbf' else b.decode('gb18030')
nl = '\r\n' if '\r\n' in s else '\n'
bad = '    [Header(预制体引用)]' + nl
good = '    [Header("预制体引用")]' + nl
assert s.count(bad) == 1, s.count(bad)
s = s.replace(bad, good, 1)
d = s.encode('utf-8' if b[:3] == b'\xef\xbb\xbf' else 'gb18030')
if b[:3] == b'\xef\xbb\xbf':
    d = b'\xef\xbb\xbf' + d
open(p, 'wb').write(d)
print('fixed header | braces', s.count('{'), s.count('}'))
L = s.replace('\r', '').split('\n')
for i in range(130, 136):
    print('%4d %s' % (i + 1, L[i]))

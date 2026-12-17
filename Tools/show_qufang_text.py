import os, re

p = r'Assets\Resources\物体\boss\第2期\克劳恩皮丝(和取访)\Event_boss4qufang.cs'
b = open(p, 'rb').read()
s = None
for e in ('utf-8-sig', 'gb18030'):
    try:
        s = b.decode(e); break
    except Exception:
        pass
L = s.replace('\r', '').split('\n')
print('lines', len(L))
for i, l in enumerate(L):
    if '\u6d29' in l:
        for k in range(max(0, i - 8), min(len(L), i + 6)):
            print('%4d %s' % (k + 1, L[k][:160]))
        print('---')

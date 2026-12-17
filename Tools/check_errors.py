import re
from collections import Counter

p = r'C:\Users\Lenovo\AppData\Local\Unity\Editor\Editor.log'
data = open(p, 'r', encoding='utf-8', errors='replace').read().split('\n')
last = max([i for i, l in enumerate(data) if 'Csc Library/Bee' in l] or [0])
errs = [l for l in data[last:] if 'error CS' in l]
print('errors in last compile:', len(errs))
print(Counter(re.search(r'error (CS\d+)', l).group(1) for l in errs if re.search(r'error (CS\d+)', l)))

for p2 in [r'Assets\Resources\物体\子弹\Event_bean.cs', r'Assets\Resources\物体\植物\Event_yintaozhadan.cs',
           r'Assets\Resources\物体\boss\第2期\东风谷早苗\Event_boss2star.cs']:
    s = None
    b = open(p2, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            s = b.decode(e); break
        except Exception:
            pass
    L = s.replace(chr(13), '').split(chr(10))
    print('---', p2, 'braces', s.count('{'), s.count('}'))
    for i, l in enumerate(L):
        if 'Play(' in l and ('火弹火' in l or '魔理沙星星' in l or '樱桃' in l):
            print('  %4d %s' % (i + 1, l.strip()[:120]))

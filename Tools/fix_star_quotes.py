p = r'Assets\Resources\物体\子弹\Event_star.cs'
b = open(p, 'rb').read()
enc = None
for e in ('utf-8-sig', 'gb18030'):
    try:
        s = b.decode(e); enc = e; break
    except Exception:
        pass
bom = b[:3] == b'\xef\xbb\xbf'

old = '        animator.Play(星火弹);'
new = '        animator.Play("星火弹");'
n = s.count(old)
print('found', n)
s = s.replace(old, new)

# 检查还有没有别的丢失引号的情形
import re
for m in re.finditer(r'Play\(([^"\)]*[^\x00-\x7F][^\)]*)\)', s):
    print('suspect:', m.group(0))

d = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
if bom and enc == 'utf-8-sig':
    d = b'\xef\xbb\xbf' + d
open(p, 'wb').write(d)
print('fixed; braces', s.count('{'), s.count('}'))

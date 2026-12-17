import re

p = r'Assets\Resources\物体\植物\冰瓜投手\Event_bingua.cs'
import os
if not os.path.exists(p):
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if 'Event_bingua.cs' in fs:
            p = os.path.join(dp, 'Event_bingua.cs')
            break

b = open(p, 'rb').read()
s = b.decode('utf-8-sig') if b[:3] == b'\xef\xbb\xbf' else b.decode('gb18030')
nl = '\r\n' if '\r\n' in s else '\n'
L = s.split(nl)

start = None
for i, l in enumerate(L):
    if l.strip().startswith('var bullet = global.instance_create_t<Event_wintermelom>'):
        start = i
        break
assert start is not None, 'creation line'

# 找方法结束（从 start 起，第一次出现单独一行的 "    }"）
end = None
for k in range(start, len(L)):
    if L[k].rstrip() == '    }':
        end = k
        break
assert end is not None, 'method end'

block = L[start:end]           # 不含方法结束行
creation = block[0]
# 取出 lambda 头部（到 "item =>" 为止）和参数
assert creation.rstrip().endswith('item =>'), creation
head = creation.rstrip()

# 找 "{", 4 个 item 赋值, "});"
assert block[1].strip() == '{'
item_lines = []
k = 2
while not block[k].strip().startswith('});'):
    item_lines.append(block[k])
    k += 1
rest = block[k + 1:]           # }); 之后的剩余代码

# 重新缩进 rest：整体 +4，并把行首 bullet. 换成 item.
new_rest = []
for l in rest:
    if l.strip() == '':
        new_rest.append('')
        continue
    m = re.match(r'^(\s*)bullet\.(.*)$', l)
    if m:
        new_rest.append('    ' + m.group(1) + 'item.' + m.group(2))
    else:
        new_rest.append('    ' + l)

new_block = [head, '        {'] + item_lines + new_rest + ['        });']
new_block[0] = new_block[0].replace('var bullet = global.instance_create_t<', 'global.instance_create_t<')

L[start:end] = new_block
out = nl.join(L)
assert out.count('{') == out.count('}'), (out.count('{'), out.count('}'))
d = out.encode('utf-8' if b[:3] == b'\xef\xbb\xbf' else 'gb18030')
if b[:3] == b'\xef\xbb\xbf':
    d = b'\xef\xbb\xbf' + d
open(p, 'wb').write(d)
print('rewritten', p)
for i in range(start, start + 60):
    if i < len(L):
        print('%4d %s' % (i + 1, L[i][:140]))

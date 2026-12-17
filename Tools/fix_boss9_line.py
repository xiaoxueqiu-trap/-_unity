import os, re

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

p = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'Event_boss9.cs' in fs:
        p = os.path.join(dp, 'Event_boss9.cs')
        break

s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
L = s.split(nl)

# 找到被破坏的三行（151-153）
start = None
for i, l in enumerate(L):
    if 'GetComponent<' in l and 'null, item =>' in l:
        start = i
        break
assert start is not None
# 该行是 "var a3 = global.instance_create(...).GetComponent<Event_boss9shiting>(, null, item =>"
line = L[start]
m = re.search(r'var\s+(\w+)\s*=\s*global\.instance_create\((.*)\)\.GetComponent<([\w\.]+)>\(, null, item =>\s*$', line)
assert m, line[:80]
args, typ = m.group(2), m.group(3)
indent = re.match(r'[ \t]*', line).group(0)

new = [indent + 'global.instance_create_t<' + typ + '>(' + args + ', item => { });']
# 删除原来的 lambda 残留（下一行 "{" 和 "});"）
# 找到对应的 end
k = start + 1
while k < len(L) and L[k].strip() not in ('});', '});'):
    k += 1
assert k < len(L), 'no close'
L[start:k + 1] = new
out = nl.join(L)
assert out.count('{') == out.count('}'), (out.count('{'), out.count('}'))
write(p, out, enc, bom)
print('fixed Event_boss9.cs')
for i in range(start - 6, start + 4):
    print('%4d %s' % (i + 1, L[i][:140]))

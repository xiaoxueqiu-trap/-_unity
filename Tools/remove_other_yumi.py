P = r'Assets\Resources\物体\植物\Event_yumitoushou.cs'
raw = open(P, 'rb').read()
enc = None
for e in ('utf-8-sig', 'gb18030'):
    try:
        s = raw.decode(e); enc = e; break
    except Exception:
        pass
bom = raw[:3] == b'\xef\xbb\xbf'
nl = '\r\n' if '\r\n' in s else '\n'
L = s.split(nl)

# 1) 删 other_yumi 字段（带后面的空行）
idx = [i for i, l in enumerate(L) if l.strip() == 'public GameObject other_yumi;']
assert len(idx) == 1, idx
i = idx[0]
a, b = i, i
if b + 1 < len(L) and L[b + 1].strip() == '':
    b += 1
elif a - 1 >= 0 and L[a - 1].strip() == '':
    a -= 1
L = L[:a] + L[b + 1:]

# 2) 删整个 place_set 重写
start = None
for i, l in enumerate(L):
    if l.strip().startswith('public override plantparent place_set('):
        start = i
        break
assert start is not None
depth = 0
started = False
end = None
for j in range(start, len(L)):
    depth += L[j].count('{') - L[j].count('}')
    if '{' in L[j]:
        started = True
    if started and depth == 0:
        end = j
        break
assert end is not None
# 连带上面的空行
a = start
if a - 1 >= 0 and L[a - 1].strip() == '':
    a -= 1
L = L[:a] + L[end + 1:]

out = nl.join(L)
d = out.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
if bom and enc == 'utf-8-sig':
    d = b'\xef\xbb\xbf' + d
open(P, 'wb').write(d)
print('corn patched; braces', out.count('{'), out.count('}'), 'lines', len(L))
print('other_yumi left:', out.count('other_yumi'))

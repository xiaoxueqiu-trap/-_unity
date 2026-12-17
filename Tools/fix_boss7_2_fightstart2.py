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

def find(name):
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if name in fs:
            return os.path.join(dp, name)
    return None

# ---- Event_boss7_2 ----
p = find('Event_boss7_2.cs')
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
L = s.split(nl)
start = None
for i, l in enumerate(L):
    if 'instance_create_t<Event_boss7_2changdi>' in l:
        start = i
        break
assert start is not None
# 找到 co.style 行
end = None
for k in range(start, len(L)):
    if L[k].strip().startswith('co.style'):
        end = k
        break
assert end is not None
indent = re.match(r'[ \t]*', L[start]).group(0)
args_line = L[start]
# 取出 (obj,pos,rot,layer,depth, global.background, item =>  中的前 5 个参数
m = re.match(r'^(\s*var\s+co\s*=\s*global\.instance_create_t<Event_boss7_2changdi>\()(.*), global\.background, item =>\s*$', args_line)
assert m, args_line[:120]
head, args = m.group(1), m.group(2)
new = [
    indent + 'var style = UnityEngine.Random.Range(0, 2);',
    head + args + ', item =>',
    indent + '{',
    indent + '    item.style = style;',
    indent + '}, global.background);',
    indent + 'var ani = co.GetComponent<Animator>();',
]
L[start:end + 1] = new
out = nl.join(L)
assert out.count('{') == out.count('}'), (out.count('{'), out.count('}'))
write(p, out, enc, bom)
print('Event_boss7_2 fixed')
for i in range(start - 2, start + 8):
    print('%4d %s' % (i + 1, L[i][:150]))

# ---- Event_fight_start ----
p = find('Event_fight_start.cs')
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
L = s.split(nl)
idx = None
for i, l in enumerate(L):
    if 'global.instance_create(obj_fightcontrol' in l:
        idx = i
        break
assert idx is not None
assert 'GetComponent<Event_fightcontrol>()' in L[idx]
L[idx] = L[idx].replace('global.instance_create(obj_fightcontrol', 'var a = global.instance_create(obj_fightcontrol', 1)
L.insert(idx + 1, re.match(r'[ \t]*', L[idx]).group(0) + 'a.Start_Init();')
out = nl.join(L)
assert out.count('{') == out.count('}'), (out.count('{'), out.count('}'))
write(p, out, enc, bom)
print('Event_fight_start fixed')
for i in range(idx - 1, idx + 3):
    print('%4d %s' % (i + 1, L[i][:150]))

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
    if 'Event_scene_boss_create.cs' in fs:
        p = os.path.join(dp, 'Event_scene_boss_create.cs')
        break

s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
L = s.split(nl)

start = None
for i, l in enumerate(L):
    if 'var boss = global.instance_create(boss_obj' in l:
        start = i
        break
assert start is not None

m = re.match(r'^(\s*)var\s+boss\s*=\s*global\.instance_create\((.*)\)\.GetComponent<([\w\.]+)>\(\);\s*$', L[start])
assert m, L[start][:80]
indent, args, typ = m.group(1), m.group(2), m.group(3)

end = None
for k in range(start, len(L)):
    if L[k].strip() == 'boss.Start_Init();':
        end = k
        break
assert end is not None

body = []
for k in range(start + 1, end):
    l = L[k]
    if l.strip() == '':
        body.append('')
        continue
    l2 = re.sub(r'^(\s*)boss\.', r'\1item.', l)
    body.append('    ' + l2)

new = [indent + 'global.instance_create_t<' + typ + '>(' + args + ', item =>',
       indent + '{'] + body + [indent + '});']
L[start:end + 1] = new

out = nl.join(L)
assert out.count('{') == out.count('}'), (out.count('{'), out.count('}'))
write(p, out, enc, bom)
print('converted')
for i in range(start - 2, min(len(L), start + 22)):
    print('%4d %s' % (i + 1, L[i][:150]))

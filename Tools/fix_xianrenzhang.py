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

# 1) 仙人掌：整段搬进 lambda
p = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'Event_xianrenzhang.cs' in fs:
        p = os.path.join(dp, 'Event_xianrenzhang.cs')
        break
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
L = s.split(nl)
start = None
for i, l in enumerate(L):
    if l.strip().startswith('var bullet = global.instance_create(obj_jianci_bullet'):
        start = i
        break
assert start is not None
# 找到 bulletmask.Start_Init(); 行
endline = None
for k in range(start, len(L)):
    if L[k].strip() == 'bulletmask.Start_Init();':
        endline = k
        break
assert endline is not None
args = re.match(r'^\s*var\s+bullet\s*=\s*global\.instance_create\((.*)\);\s*$', L[start]).group(1)
indent = re.match(r'[ \t]*', L[start]).group(0)
body = []
skip_get = True
for k in range(start + 1, endline):
    l = L[k]
    if 'bullet.transform.GetComponent' in l:
        continue
    st = l.strip()
    if st == '':
        body.append('')
        continue
    l2 = re.sub(r'\bbulletmask\.', 'item.', l)
    body.append('    ' + l2)
new = [indent + 'var bulletmask = global.instance_create_t<Event_jianci_bullet>(' + args + ', item =>',
       indent + '{'] + body + [indent + '});']
L[start:endline + 1] = new
out = nl.join(L)
assert out.count('{') == out.count('}'), (out.count('{'), out.count('}'))
write(p, out, enc, bom)
print('xianrenzhang ok')
for i in range(start, min(len(L), start + 30)):
    print('%4d %s' % (i + 1, L[i][:130]))

# 2) 全局清掉 bulletmask.Start_Init(); 行
removed = 0
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        q = os.path.join(dp, f)
        t, e2, b2 = read(q)
        if t is None or 'bulletmask.Start_Init();' not in t:
            continue
        n2 = '\r\n' if '\r\n' in t else '\n'
        LL = [x for x in t.split(n2) if x.strip() != 'bulletmask.Start_Init();']
        out2 = n2.join(LL)
        if out2.count('{') == out2.count('}'):
            write(q, out2, e2, b2)
            removed += 1
print('cleaned Start_Init lines in files:', removed)

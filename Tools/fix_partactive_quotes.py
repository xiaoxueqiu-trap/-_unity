import os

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
    if 'Event_pujiang.cs' in fs:
        p = os.path.join(dp, 'Event_pujiang.cs')
        break
s, enc, bom = read(p)
crlf = '\r\n' in s
t = s.replace('\r\n', '\n').replace('\r', '\n')
for slot in ('shuicao0', 'shuicao1', 'shuicao2'):
    bad = 'skinSwapper.SetPartActive(%s, tuxi);' % slot
    good = 'skinSwapper.SetPartActive("%s", tuxi);' % slot
    if bad in t:
        t = t.replace(bad, good)
        print('fixed', slot)
assert t.count('{') == t.count('}')
write(p, t.replace('\n', '\r\n') if crlf else t, enc, bom)
L = t.split('\n')
for i, l in enumerate(L):
    if 'SetPartActive' in l:
        print('%4d %s' % (i + 1, l.strip()))

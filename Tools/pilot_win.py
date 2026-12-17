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
    if 'Event_win.cs' in fs:
        p = os.path.join(dp, 'Event_win.cs')
        break

s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'

old1 = 'global.instance_create_t<UnitScript>(四向, transform.position, Quaternion.identity, "Default", 0, transform);'
new1 = ('global.instance_create<UnitScript>(四向, transform.position, Quaternion.identity,' + nl +
        '                            null, o => { o.transform.SetParent(transform); global.sorting_set(o, "Default", 0); });')
assert s.count(old1) == 2, s.count(old1)
s = s.replace(old1, new1)

old2 = 'endobj = global.instance_create_t<UnitScript>(发光, transform.position, Quaternion.identity, "Default", 0, transform);'
new2 = ('endobj = global.instance_create<UnitScript>(发光, transform.position, Quaternion.identity,' + nl +
        '                        null, o => { o.transform.SetParent(transform); global.sorting_set(o, "Default", 0); }).return_obj;')
assert s.count(old2) == 1
s = s.replace(old2, new2)

assert s.count('{') == s.count('}')
write(p, s, enc, bom)
print('Event_win.cs converted; braces', s.count('{'), s.count('}'))
L = s.split(nl)
for i in range(62, 84):
    print('%4d %s' % (i + 1, L[i][:170]))

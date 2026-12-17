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
    if 'Event_boss8.cs' in fs:
        p = os.path.join(dp, 'Event_boss8.cs')
        break

s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'

old = (
    '    protected override void Awake()' + nl +
    '    {' + nl +
    '        base.Awake();' + nl +
    '        if (obj_boss8butterfly == null)' + nl +
    '            obj_boss8butterfly = Resources.Load<GameObject>("物体/boss/第4期/幽幽子/obj_boss8butterfly");' + nl +
    '        if (obj_boss8yixing == null)' + nl +
    '            obj_boss8yixing = Resources.Load<GameObject>("物体/boss/第4期/幽幽子/obj_boss8yixing");' + nl +
    '        if (obj_boss8genman == null)' + nl +
    '            obj_boss8genman = Resources.Load<GameObject>("物体/可被打障碍/obj_boss8genman");' + nl +
    '        if (obj_boss8qiehoupai == null)' + nl +
    '            obj_boss8qiehoupai = Resources.Load<GameObject>("物体/boss/第4期/幽幽子/obj_boss8qiehoupai");' + nl +
    '        if (obj_boss8dangkacao == null)' + nl +
    '            obj_boss8dangkacao = Resources.Load<GameObject>("物体/boss/第4期/幽幽子/obj_boss8dangkacao");' + nl +
    '        if (obj_boss8huabao == null)' + nl +
    '            obj_boss8huabao = Resources.Load<GameObject>("物体/boss/第4期/幽幽子/obj_boss8huabao");' + nl +
    '    }' + nl)
assert s.count(old) == 1, 'awake block'
s = s.replace(old, '', 1)
assert s.count('{') == s.count('}'), (s.count('{'), s.count('}'))
assert 'Resources.Load' not in s, 'Resources.Load 还在'
write(p, s, enc, bom)
print('removed; braces', s.count('{'), s.count('}'))
L = s.split(nl)
for i in range(0, 22):
    print('%4d %s' % (i + 1, L[i][:140]))

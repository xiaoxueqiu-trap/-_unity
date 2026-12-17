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

p = r'Assets\Resources\物体\world\Event_terrain.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = ('        //只处理已激活的物体；未激活的物体等它第一次被启用时由 UnitScript.Start 初始化（和原来 Start 的行为一致）' + nl +
       '        foreach (var unit in FindObjectsByType<UnitScript>(FindObjectsSortMode.None))' + nl +
       '            unit.Start_Init();')
new = ('        //场景里挂着的 UnitScript：激活的立即初始化，未激活的等它第一次被启用时由 OnEnable 初始化' + nl +
       '        foreach (var unit in FindObjectsByType<UnitScript>(FindObjectsInactive.Include, FindObjectsSortMode.None))' + nl +
       '            unit.mark_scene_object();')
assert s.count(old) == 1, s.count(old)
s = s.replace(old, new, 1)
write(p, s, enc, bom)
print('terrain patched | braces', s.count('{'), s.count('}'))
L = s.replace('\r', '').split('\n')
for i in range(175, 190):
    print('%4d %s' % (i + 1, L[i][:140]))

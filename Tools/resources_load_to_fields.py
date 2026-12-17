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
    if 'Event_boss8.cs' in fs:
        p = os.path.join(dp, 'Event_boss8.cs')
        break

s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
L = s.split(nl)

FIELDS = [
    ('obj_boss8butterfly', '物体/boss/第4期/幽幽子/obj_boss8butterfly'),
    ('obj_boss8yixing', '物体/boss/第4期/幽幽子/obj_boss8yixing'),
    ('obj_boss8genman', '物体/可被打障碍/obj_boss8genman'),
    ('obj_boss8qiehoupai', '物体/boss/第4期/幽幽子/obj_boss8qiehoupai'),
    ('obj_boss8dangkacao', '物体/boss/第4期/幽幽子/obj_boss8dangkacao'),
    ('obj_boss8huabao', '物体/boss/第4期/幽幽子/obj_boss8huabao'),
]

# 1) 类开头插入字段 + Awake 兜底
head = 'public class Event_boss8 : bossparent' + nl + '{' + nl
assert s.count(head) == 1

block = ['    [Header("预制体引用")]']
for name, _ in FIELDS:
    block.append('    public GameObject ' + name + ';')
block.append('')
block.append('    protected override void Awake()')
block.append('    {')
block.append('        base.Awake();')
for name, path in FIELDS:
    block.append('        if (' + name + ' == null)')
    block.append('            ' + name + ' = Resources.Load<GameObject>("' + path + '");')
block.append('    }')
block.append('')

s = s.replace(head, head + nl.join(block) + nl, 1)

# 2) 替换使用处
for name, path in FIELDS:
    s = s.replace('Resources.Load<GameObject>("' + path + '")', name)

assert s.count('{') == s.count('}'), (s.count('{'), s.count('}'))
write(p, s, enc, bom)
print('done; braces', s.count('{'), s.count('}'))
L = s.split(nl)
for i in range(0, 30):
    print('%4d %s' % (i + 1, L[i][:140]))

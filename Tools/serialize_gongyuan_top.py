import re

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

p = r'Assets\Resources\物体\僵尸\gongyuan_parent.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'

head = 'public class gongyuan_parent : UnitScript' + nl + '{' + nl
assert s.count(head) == 1

block = ('    [Header("预制体引用")]' + nl +
         '    public Collider this_collider;' + nl +
         '    public BoxCollider boxcollider;' + nl +
         '    public SortingGroup sorting_group;' + nl +
         '    public Transform main;' + nl +
         nl)
s = s.replace(head, head + block, 1)

old_block = ('    [Header("预制体引用")]' + nl +
             '    [SerializeField] protected Collider this_collider;' + nl +
             '    [SerializeField] public BoxCollider boxcollider;' + nl)
assert s.count(old_block) == 1
s = s.replace(old_block, '', 1)

old_main = '    [HideInInspector] public Transform main;' + nl
assert s.count(old_main) == 1
s = s.replace(old_main, '', 1)

old_sg = '    protected SortingGroup sorting_group;' + nl
assert s.count(old_sg) == 1
s = s.replace(old_sg, '', 1)

write(p, s, enc, bom)
print('gongyuan_parent ok braces', s.count('{'), s.count('}'))
L = s.replace('\r', '').split('\n')
for i in range(0, 20):
    print('%4d %s' % (i + 1, L[i]))

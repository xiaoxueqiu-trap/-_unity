p = r'Assets\Editor\AutoWireUnitRefs.cs'
b = open(p, 'rb').read()
s = b.decode('utf-8-sig')
nl = '\r\n' if '\r\n' in s else '\n'

old = ('            if (gp.main == null && t.childCount > 0) { gp.main = t.GetChild(0); dirty = true; }' + nl)
new = ('            if (gp.main == null && t.childCount > 0) { gp.main = t.GetChild(0); dirty = true; }' + nl +
       '            //僵尸/植物的 sorting_group 是挂在内层 main 上的（旧代码就是 main.GetComponent<SortingGroup>()），' + nl +
       '            //BOSS 则挂在根上，所以先 main 后根各试一次' + nl +
       '            if (gp.sorting_group == null && gp.main != null && gp.main.TryGetComponent(out SortingGroup sg2)) { gp.sorting_group = sg2; dirty = true; }' + nl)
assert s.count(old) == 1, s.count(old)
s = s.replace(old, new, 1)

# 原来根上的 sorting_group 填充保留（BOSS 用），但放在 main 之后作为兜底，已经是这样了
open(p, 'wb').write(b'\xef\xbb\xbf' + s.encode('utf-8'))
print('patched | braces', s.count('{'), s.count('}'))
L = s.replace('\r', '').split('\n')
for i, l in enumerate(L):
    if 'sorting_group' in l or 'gp.main' in l:
        print('%4d %s' % (i + 1, l.strip()[:110]))

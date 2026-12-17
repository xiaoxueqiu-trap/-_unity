import os

p = r'Assets\Resources\测试\SpineSkinSwapper.cs'
b = open(p, 'rb').read()
bom = b[:3] == b'\xef\xbb\xbf'
try:
    s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
except Exception:
    s = b.decode('gb18030'); enc = 'gb18030'
sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
t = s.replace(sep, '\n')

pairs = [
    ('    [HideInInspector] public bool active = true;',
     '    //注意：用 disabled 表达，老数据里没有这个字段时默认 false（= 启用）\n    [HideInInspector] public bool disabled = false;'),
    ('if (part == null || !part.active) return;',
     'if (part == null || part.disabled) return;'),
    ('if (part.slotIndex < 0 || !part.active) continue;',
     'if (part.slotIndex < 0 || part.disabled) continue;'),
    ('        part.active = on;',
     '        part.disabled = !on;'),
]
for old, new in pairs:
    assert t.count(old) == 1, (old, t.count(old))
    t = t.replace(old, new, 1)

out = t.replace('\n', sep)
data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
if bom and enc == 'utf-8-sig':
    data = b'\xef\xbb\xbf' + data
open(p, 'wb').write(data)
print('swapped to disabled semantics, enc', enc)

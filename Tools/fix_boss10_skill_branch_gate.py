NL = chr(13) + chr(10)
p = r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10.cs'
b = open(p, 'rb').read()
s = b.decode('gb18030')

old = ('        else' + NL +
       '        {' + NL +
       '            switch (skill)')
new = ('        else if (is_make_skill)' + NL +
       '        {' + NL +
       '            switch (skill)')
assert s.count(old) == 1, s.count(old)
s = s.replace(old, new)
open(p, 'wb').write(s.encode('gb18030'))
print('patched else -> else if (is_make_skill)')

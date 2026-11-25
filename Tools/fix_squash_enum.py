import io

P = r'Assets\Resources\物体\植物\plantparent.cs'
raw = open(P, 'rb').read()
s = raw.decode('utf-8')
nl = '\r\n'

assert s.count('foreach (var obj in huapen)') == 1
assert s.count('foreach (var obj in heye)') == 1
assert s.count('foreach (var obj in plants)') == 1
assert s.count('obj.scr_die(is_fuhuo, is_toumin);') == 3

# 1) 快照遍历 + null 保护
for name in ('huapen', 'heye', 'plants'):
    old = f'                foreach (var obj in {name}){nl}                {{{nl}'
    new = (f'                foreach (var obj in {name}.ToArray()){nl}                {{{nl}'
           f'                    if (obj == null){nl}                        continue;{nl}{nl}')
    assert s.count(old) == 1, name
    s = s.replace(old, new)

# 2) 用被压植物自己的复活/透明标记
s = s.replace('obj.scr_die(is_fuhuo, is_toumin);', 'obj.scr_die(obj.is_fuhuo, obj.is_toumin);')

open(P, 'wb').write(s.encode('utf-8'))
print('patched')

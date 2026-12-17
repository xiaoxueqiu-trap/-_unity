p = r'Assets\Resources\物体\僵尸\普僵\obj_pujiang.prefab'
b = open(p, 'rb').read()
bom = b[:3] == b'\xef\xbb\xbf'
try:
    s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
except Exception:
    s = b.decode('gb18030'); enc = 'gb18030'
sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
t = s.replace(sep, '\n')

old = '    - shuicao0\n    - shuicao1\n    - shuicao2\n    - shuicao3'
new = '    - shuicao0\n    - shuicao2\n    - shuicao3\n    - shuicao4'
print('occurrences:', t.count(old))
t = t.replace(old, new)
print('after:', t.count('    - shuicao4'))

out = t.replace('\n', sep)
data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
if bom and enc == 'utf-8-sig':
    data = b'\xef\xbb\xbf' + data
open(p, 'wb').write(data)
i = t.find('sourceSkinName: shuicao')
print(t[i - 120:i + 320])

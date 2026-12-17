p = r'Assets\Resources\物体\杂项\obj_poolcar.prefab'
b = open(p, 'rb').read()
bom = b[:3] == b'\xef\xbb\xbf'
s = b.decode('utf-8-sig' if bom else 'utf-8')
sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
t = s.replace(sep, '\n')

old = '\n  hsp: 6\n'
new = ('\n'
       '  in_water_sound: {fileID: 0}\n'
       '  out_water_sound: {fileID: 0}\n'
       '  zombie_prefab_use: {fileID: 11400000, guid: f3fe0dea5255e834a8bab445910a63e1, type: 2}\n'
       '  hsp: 6\n')
assert t.count(old) == 1, t.count(old)
t = t.replace(old, new, 1)
out = t.replace('\n', sep)
data = out.encode('utf-8')
if bom:
    data = b'\xef\xbb\xbf' + data
open(p, 'wb').write(data)
print('prefab fields added')
i = t.find('zombie_prefab_use')
print(t[max(0, i - 300):i + 220])

import os

p = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'obj_scene_plant_create.cs' in fs:
        p = os.path.join(dp, 'obj_scene_plant_create.cs')
        break

b = open(p, 'rb').read()
bom = b[:3] == b'\xef\xbb\xbf'
try:
    s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
except Exception:
    s = b.decode('gb18030'); enc = 'gb18030'
sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
t = s.replace(sep, '\n')
b0 = (t.count('{'), t.count('}'))

old = '        shadow_child.localScale = shadow_scale;'
new = '''        //spr（main_child）是 0.5 缩放，影子在它下面要 ×2 才能保持原大小
        //（否则影子只有一半大，被植物本体挡住，看起来就像没显示）
        shadow_child.localScale = shadow_scale * 2f;'''
assert t.count(old) == 1, t.count(old)
t = t.replace(old, new, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
out = t.replace('\n', sep)
data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
if bom and enc == 'utf-8-sig':
    data = b'\xef\xbb\xbf' + data
open(p, 'wb').write(data)
print('shadow scale fix applied; braces', b0, '->', b1)

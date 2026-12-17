import os

p = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'Event_terrain.cs' in fs:
        p = os.path.join(dp, 'Event_terrain.cs')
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

old = '''        var layer = fuhuo_layer(obj);

        //一类/三类（通用层）：同一格里已有“复活着”的植物占着时，新梦魂让位（和旧逻辑一致）
        if (layer >= FUHUO_一类)
        {
            foreach (var cell in obj.grasspos_all())
            {
                if (cell.x < 1 || cell.x > 9 || cell.y < 1 || cell.y > global.本关行数)
                    continue;
                if (cell.y - 1 >= terrain_infos.Length)
                    continue;
                var s = terrain_infos[cell.y - 1].fuhuo_obj[cell.x - 1][layer];
                if (s != null && s != obj && s.longqiujun_skill)
                {
                    obj.is_fuhuo = true;
                    if (obj.gameObject != null)
                        Destroy(obj.gameObject);
                    return;
                }
            }
        }

        obj.fuhuo_cells.Clear();'''

new = '''        var layer = fuhuo_layer(obj);

        obj.fuhuo_cells.Clear();'''

assert t.count(old) == 1, t.count(old)
t = t.replace(old, new, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
out = t.replace('\n', sep)
data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
if bom and enc == 'utf-8-sig':
    data = b'\xef\xbb\xbf' + data
open(p, 'wb').write(data)
print('reverted "new ghost yields" pre-check; braces', b0, '->', b1)

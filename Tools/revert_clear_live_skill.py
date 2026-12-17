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

old = '''        //当前格已有同层级、还活着的植物（比如刚被自己复活的植物）：不加入待复活名单，
        //并把这株复活植物的 longqiujun_skill 去掉（不让它继续留在名单里影响后续种植）
        foreach (var cell in obj.grasspos_all())
        {
            if (cell.x < 1 || cell.x > 9 || cell.y < 1 || cell.y > global.本关行数)
                continue;
            if (cell.y - 1 >= terrain_infos.Length)
                continue;

            var live = find_live_layer(cell, layer, obj);
            if (live != null)
            {
                live.longqiujun_skill = false;
                dis_fuhuo(live);

                obj.is_fuhuo = true;
                if (obj.gameObject != null)
                    Destroy(obj.gameObject);
                return;
            }
        }
'''
new = '''        //当前格已有同层级、还活着的植物：自己不加入待复活名单（中间格的复活植物和周围一样保留复活状态）
        foreach (var cell in obj.grasspos_all())
        {
            if (cell.x < 1 || cell.x > 9 || cell.y < 1 || cell.y > global.本关行数)
                continue;
            if (cell.y - 1 >= terrain_infos.Length)
                continue;

            if (find_live_layer(cell, layer, obj) != null)
            {
                obj.is_fuhuo = true;
                if (obj.gameObject != null)
                    Destroy(obj.gameObject);
                return;
            }
        }
'''
assert t.count(old) == 1, t.count(old)
t = t.replace(old, new, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
out = t.replace('\n', sep)
data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
if bom and enc == 'utf-8-sig':
    data = b'\xef\xbb\xbf' + data
open(p, 'wb').write(data)
print('reverted clearing live plant skill; braces', b0, '->', b1)

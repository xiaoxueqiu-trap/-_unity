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

old = '''            else
            {
                //本体/外壳：特殊地形上要有底座
                if (!has_base)
                    return false;
            }'''

new = '''            else
            {
                //本体/外壳：特殊地形上要有底座。
                //底座还是梦魂时，先把这一格的底座复活（try_fuhuo 同帧防重，不会复活多次），
                //否则加农炮这类占多格的梦魂会因为副格底座还没活而判成不能复活。
                if (!has_base)
                {
                    var base_ghost = info.fuhuo_obj[cell.x - 1][FUHUO_零类];
                    if (base_ghost != null)
                        try_fuhuo(base_ghost);

                    has_base = info.heye[cell.x - 1].Count > 0 || info.huapen[cell.x - 1].Count > 0;
                }

                if (!has_base)
                    return false;
            }'''

assert t.count(old) == 1, t.count(old)
t = t.replace(old, new, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
out = t.replace('\n', sep)
data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
if bom and enc == 'utf-8-sig':
    data = b'\xef\xbb\xbf' + data
open(p, 'wb').write(data)
print('base-first revive in副格 check applied; braces', b0, '->', b1)

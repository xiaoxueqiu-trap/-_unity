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

old = '''        var slot = terrain_infos[cell.y - 1].fuhuo_obj[cell.x - 1];
        var old = slot[layer];
        if (old != null && old != obj)
        {
            //同层替换：旧梦魂主副格的记录一起清掉
            dis_fuhuo(old);
            old.is_fuhuo = true;    // 让它的 OnDestroy 不再走 dis_fuhuo
            if (old.gameObject != null)
                Destroy(old.gameObject);
        }
        slot[layer] = obj;'''

new = '''        var slot = terrain_infos[cell.y - 1].fuhuo_obj[cell.x - 1];
        var old = slot[layer];
        if (old != null && old != obj)
        {
            if (old.gameObject != null && old.gameObject.activeSelf)
            {
                //同层已有“复活后还活着”的植物：只顶替这一格的梦魂记录，不销毁植物本身
                //（比如龙球菌爆炸后自己死亡，登记进待复活名单，不能把刚复活的植物顶掉）
            }
            else
            {
                //同层替换：旧梦魂主副格的记录一起清掉
                dis_fuhuo(old);
                old.is_fuhuo = true;    // 让它的 OnDestroy 不再走 dis_fuhuo
                if (old.gameObject != null)
                    Destroy(old.gameObject);
            }
        }
        slot[layer] = obj;'''

assert t.count(old) == 1, t.count(old)
t = t.replace(old, new, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
out = t.replace('\n', sep)
data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
if bom and enc == 'utf-8-sig':
    data = b'\xef\xbb\xbf' + data
open(p, 'wb').write(data)
print('slot overwrite keeps living revived plant; braces', b0, '->', b1)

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

# 1) 替换 scr_fuhuo 里的同层检查块：顺便把活着的那株的 longqiujun_skill 去掉 / 清记录
old = '''        //当前格已有同层级、还活着的植物（比如刚被自己复活的植物）：不加入待复活名单
        foreach (var cell in obj.grasspos_all())
        {
            if (cell.x < 1 || cell.x > 9 || cell.y < 1 || cell.y > global.本关行数)
                continue;
            if (cell.y - 1 >= terrain_infos.Length)
                continue;

            if (cell_has_live_layer(cell, layer, obj))
            {
                obj.is_fuhuo = true;
                if (obj.gameObject != null)
                    Destroy(obj.gameObject);
                return;
            }
        }
'''
new = '''        //当前格已有同层级、还活着的植物（比如刚被自己复活的植物）：不加入待复活名单，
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
assert t.count(old) == 1, ('scr_fuhuo same-layer block', t.count(old))
t = t.replace(old, new, 1)

# 2) 把 cell_has_live_layer 改成返回找到的植物
old = '''    //这一格有没有同层级、还活着的植物
    private bool cell_has_live_layer(Vector3Int cell, int layer, plantparent exclude)
    {
        var info = terrain_infos[cell.y - 1];
        var col = cell.x - 1;

        for (int i = 0; i < info.plants[col].Count; i++)
        {
            var p = info.plants[col][i];
            if (p != null && p != exclude && p.gameObject.activeSelf && fuhuo_layer(p) == layer)
                return true;
        }
        for (int i = 0; i < info.teshu_plant[col].Count; i++)
        {
            var p = info.teshu_plant[col][i];
            if (p != null && p != exclude && p.gameObject.activeSelf && fuhuo_layer(p) == layer)
                return true;
        }
        for (int i = 0; i < info.heye[col].Count; i++)
        {
            var p = info.heye[col][i];
            if (p != null && p != exclude && p.gameObject.activeSelf && fuhuo_layer(p) == layer)
                return true;
        }
        for (int i = 0; i < info.huapen[col].Count; i++)
        {
            var p = info.huapen[col][i];
            if (p != null && p != exclude && p.gameObject.activeSelf && fuhuo_layer(p) == layer)
                return true;
        }
        return false;
    }'''
new = '''    //找这一格里同层级、还活着的植物（找不到返回 null）
    private plantparent find_live_layer(Vector3Int cell, int layer, plantparent exclude)
    {
        var info = terrain_infos[cell.y - 1];
        var col = cell.x - 1;

        for (int i = 0; i < info.plants[col].Count; i++)
        {
            var p = info.plants[col][i];
            if (p != null && p != exclude && p.gameObject.activeSelf && fuhuo_layer(p) == layer)
                return p;
        }
        for (int i = 0; i < info.teshu_plant[col].Count; i++)
        {
            var p = info.teshu_plant[col][i];
            if (p != null && p != exclude && p.gameObject.activeSelf && fuhuo_layer(p) == layer)
                return p;
        }
        for (int i = 0; i < info.heye[col].Count; i++)
        {
            var p = info.heye[col][i];
            if (p != null && p != exclude && p.gameObject.activeSelf && fuhuo_layer(p) == layer)
                return p;
        }
        for (int i = 0; i < info.huapen[col].Count; i++)
        {
            var p = info.huapen[col][i];
            if (p != null && p != exclude && p.gameObject.activeSelf && fuhuo_layer(p) == layer)
                return p;
        }
        return null;
    }'''
assert t.count(old) == 1, ('helper', t.count(old))
t = t.replace(old, new, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
out = t.replace('\n', sep)
data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
if bom and enc == 'utf-8-sig':
    data = b'\xef\xbb\xbf' + data
open(p, 'wb').write(data)
print('scr_fuhuo skip + clear revived plant longqiujun_skill; braces', b0, '->', b1)

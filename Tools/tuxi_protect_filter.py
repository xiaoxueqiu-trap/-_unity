import os
p = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'Event_fightcontrol.cs' in fs:
        p = os.path.join(dp, 'Event_fightcontrol.cs')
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

old = '''        //收集所有水格
        var cells = new List<Vector2Int>();
        for (int row = 1; row <= global.本关行数 && row - 1 < terrain.terrain_infos.Length; row++)
        {
            var info = terrain.terrain_infos[row - 1];
            if (info == null || info.terrain == null)
                continue;
            //只取 5~9 列，避免僵尸出现在太靠前、离终点太近的位置
            for (int col = 5; col <= 9 && col - 1 < info.terrain.Length; col++)
            {
                if (info.terrain[col - 1] == Event_terrain.mood.水)
                    cells.Add(new Vector2Int(col, row));
            }
        }
        if (cells.Count == 0)
            return;

        //随机取最多 3 个水格
        cells = cells.OrderBy(x => UnityEngine.Random.value).ToList();
        int num = Mathf.Min(3, cells.Count);
        for (int i = 0; i < num; i++)
        {
            var cell = cells[i];
            //这一行在丢车保护中：不从这条水路突袭
            if (lane_protected(cell.y))
                continue;
            var zombiedata = data[UnityEngine.Random.Range(0, data.Length)];'''

new = '''        //收集所有水格（先排除丢车保护中的行，避免"只刷出 1~2 只"的偏差）
        var cells = new List<Vector2Int>();
        for (int row = 1; row <= global.本关行数 && row - 1 < terrain.terrain_infos.Length; row++)
        {
            //这一行在丢车保护中：整行都不参与水路突袭
            if (lane_protected(row))
                continue;

            var info = terrain.terrain_infos[row - 1];
            if (info == null || info.terrain == null)
                continue;
            //只取 5~9 列，避免僵尸出现在太靠前、离终点太近的位置
            for (int col = 5; col <= 9 && col - 1 < info.terrain.Length; col++)
            {
                if (info.terrain[col - 1] == Event_terrain.mood.水)
                    cells.Add(new Vector2Int(col, row));
            }
        }

        //所有水路都在保护中：本次不突袭
        if (cells.Count == 0)
            return;

        //随机取最多 3 个水格
        cells = cells.OrderBy(x => UnityEngine.Random.value).ToList();
        int num = Mathf.Min(3, cells.Count);
        for (int i = 0; i < num; i++)
        {
            var cell = cells[i];
            var zombiedata = data[UnityEngine.Random.Range(0, data.Length)];'''

assert t.count(old) == 1, t.count(old)
t = t.replace(old, new, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
out = t.replace('\n', sep)
data2 = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
if bom and enc == 'utf-8-sig':
    data2 = b'\xef\xbb\xbf' + data2
open(p, 'wb').write(data2)
print('tuxi protection filtered before shuffle; braces', b0, '->', b1)

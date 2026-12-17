import re

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e, b[:3] == b'\xef\xbb\xbf'
        except Exception:
            pass
    raise RuntimeError('decode ' + p)

def write(p, s, enc, bom):
    d = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
    if bom and enc == 'utf-8-sig':
        d = b'\xef\xbb\xbf' + d
    open(p, 'wb').write(d)

# ============ 1) Card_data：去掉权重 ============
p = r'Assets\Resources\文件ass\卡片数据\Card_data.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = ('    [Header("传送带权重（同一场战斗里越大越容易出）")]' + nl +
       '    public int 权重 = 1;' + nl +
       nl)
assert s.count(old) == 1, 'Card_data 权重'
s = s.replace(old, '', 1)
write(p, s, enc, bom)
print('Card_data reverted; braces', s.count('{'), s.count('}'))

# ============ 2) Fight_data：加 出场植物权重 ============
p = r'Assets\Resources\文件ass\战斗全局数据\Fight_data.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = '    public Card_data[] 出场植物;' + nl
new = ('    public Card_data[] 出场植物;' + nl +
       '    [Header("出场植物权重（下标与出场植物一一对应，不填默认 1）")]' + nl +
       '    public int[] 出场植物权重;' + nl)
assert s.count(old) == 1, 'Fight_data 出场植物'
s = s.replace(old, new, 1)
write(p, s, enc, bom)
print('Fight_data patched; braces', s.count('{'), s.count('}'))

# ============ 3) Event_conveyorbelt：权重改读 fight_data ============
p = r'Assets\Resources\物体\杂项\Event_conveyorbelt.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'

old = ('    //按 Card_data.权重 抽本场配置的植物（权重全为 0 时退回均匀随机）' + nl +
       '    private Card_data pick_weighted_card()' + nl +
       '    {' + nl +
       '        var pool = global.fight_data != null ? global.fight_data.出场植物 : null;' + nl +
       '        if (pool == null || pool.Length == 0)' + nl +
       '            return null;' + nl +
       nl +
       '        int total = 0;' + nl +
       '        for (int i = 0; i < pool.Length; i++)' + nl +
       '            if (pool[i] != null)' + nl +
       '                total += Mathf.Max(pool[i].权重, 0);' + nl +
       nl +
       '        if (total <= 0)' + nl +
       '            return pool[UnityEngine.Random.Range(0, pool.Length)];' + nl +
       nl +
       '        int r = UnityEngine.Random.Range(0, total);' + nl +
       '        for (int i = 0; i < pool.Length; i++)' + nl +
       '        {' + nl +
       '            if (pool[i] == null)' + nl +
       '                continue;' + nl +
       '            int w = Mathf.Max(pool[i].权重, 0);' + nl +
       '            if (r < w)' + nl +
       '                return pool[i];' + nl +
       '            r -= w;' + nl +
       '        }' + nl +
       '        return pool[pool.Length - 1];' + nl +
       '    }' + nl)
new = ('    //按"本场战斗"的 出场植物权重 抽卡（下标与出场植物一一对应，没填默认 1；权重全为 0 时退回均匀随机）' + nl +
       '    private Card_data pick_weighted_card()' + nl +
       '    {' + nl +
       '        var pool = global.fight_data != null ? global.fight_data.出场植物 : null;' + nl +
       '        if (pool == null || pool.Length == 0)' + nl +
       '            return null;' + nl +
       nl +
       '        var weights = global.fight_data.出场植物权重;' + nl +
       nl +
       '        int total = 0;' + nl +
       '        for (int i = 0; i < pool.Length; i++)' + nl +
       '            if (pool[i] != null)' + nl +
       '                total += get_weight(weights, i);' + nl +
       nl +
       '        if (total <= 0)' + nl +
       '            return pool[UnityEngine.Random.Range(0, pool.Length)];' + nl +
       nl +
       '        int r = UnityEngine.Random.Range(0, total);' + nl +
       '        for (int i = 0; i < pool.Length; i++)' + nl +
       '        {' + nl +
       '            if (pool[i] == null)' + nl +
       '                continue;' + nl +
       '            int w = get_weight(weights, i);' + nl +
       '            if (r < w)' + nl +
       '                return pool[i];' + nl +
       '            r -= w;' + nl +
       '        }' + nl +
       '        return pool[pool.Length - 1];' + nl +
       '    }' + nl +
       nl +
       '    //取第 index 个植物的权重：权重表没填或长度不够时按 1 处理' + nl +
       '    private int get_weight(int[] weights, int index)' + nl +
       '    {' + nl +
       '        if (weights == null || index >= weights.Length)' + nl +
       '            return 1;' + nl +
       '        return Mathf.Max(weights[index], 0);' + nl +
       '    }' + nl)
assert s.count(old) == 1, 'belt pick_weighted_card'
s = s.replace(old, new, 1)
write(p, s, enc, bom)
print('Event_conveyorbelt patched; braces', s.count('{'), s.count('}'))

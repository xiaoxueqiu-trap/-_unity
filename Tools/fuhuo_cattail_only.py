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

old = '''                //二类（南瓜头）可以种在猫尾草这类特殊地形植物上：
                //该格有活着的特殊地形植物也算有载体
                bool has_teshu = info.teshu_plant[cell.x - 1].Count > 0;
                bool can_stand = has_base || (layer == FUHUO_二类 && has_teshu);
                if (!can_stand)
                    return false;'''

new = '''                //二类（南瓜头）只能种在猫尾草上（其它特殊地形植物如水草不行）
                bool has_maoweicao = false;
                var teshu = info.teshu_plant[cell.x - 1];
                for (int ti = 0; ti < teshu.Count; ti++)
                {
                    var tp = teshu[ti];
                    if (tp != null && tp.carddata != null && tp.carddata.植物名字 == "猫尾草")
                    {
                        has_maoweicao = true;
                        break;
                    }
                }
                bool can_stand = has_base || (layer == FUHUO_二类 && has_maoweicao);
                if (!can_stand)
                    return false;'''

assert t.count(old) == 1, t.count(old)
t = t.replace(old, new, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
out = t.replace('\n', sep)
data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
if bom and enc == 'utf-8-sig':
    data = b'\xef\xbb\xbf' + data
open(p, 'wb').write(data)
print('cattail-only fix applied; braces', b0, '->', b1)

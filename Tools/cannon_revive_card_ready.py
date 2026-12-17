import os

p = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'cardfightparent.cs' in fs:
        p = os.path.join(dp, 'cardfightparent.cs')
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

old = '''                            var is_huan = false;
                            if (p.longqiujun_skill)
                            {
                                if (p.carddata.植物名字 == card_data.植物名字)
                                    is_huan = true;
                            }
                            else
                            {
                                if (is_pre_plant(p))
                                    is_huan = true;
                            }

                            if (is_huan)
                            {
                                //多格升级卡（如玉米加农炮）：每一格都要有前提植物才算可用
                                if (occupy_ready(p))
                                {
                                    is_black = false;
                                    break;
                                }
                            }'''

new = '''                            var is_huan = false;
                            var is_fuhuo = false;
                            if (p.longqiujun_skill)
                            {
                                if (p.carddata.植物名字 == card_data.植物名字)
                                {
                                    is_huan = true;
                                    is_fuhuo = true;
                                }
                            }
                            else
                            {
                                if (is_pre_plant(p))
                                    is_huan = true;
                            }

                            if (is_huan)
                            {
                                //多格升级卡（如玉米加农炮）：每一格都要有前提植物才算可用。
                                //复活状态同名匹配（is_fuhuo）不判前提：它本身就已经是这个植物
                                if (is_fuhuo || occupy_ready(p))
                                {
                                    is_black = false;
                                    break;
                                }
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
print('cardfightparent cannon revive availability fix; braces', b0, '->', b1)

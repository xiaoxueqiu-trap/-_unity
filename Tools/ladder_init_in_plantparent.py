import os

p = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'plantparent.cs' in fs:
        p = os.path.join(dp, 'plantparent.cs')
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

old = '''        if (ladder)
        {
            ladder.position = transform.position;
            var _ladder = ladder.GetComponent<Event_ladder>();
            _ladder.plant = this;
            ladder.gameObject.SetActive(false);
        }'''
new = '''        if (ladder)
        {
            ladder.position = transform.position;
            var _ladder = ladder.GetComponent<Event_ladder>();
            _ladder.plant = this;
            //创建者赋值完字段后立刻初始化（否则梯子首次被用到时 Awake 可能还没跑，main_child 为空）
            _ladder.Event_Init_Set();
            ladder.gameObject.SetActive(false);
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
print('plantparent ladder init added; braces', b0, '->', b1)

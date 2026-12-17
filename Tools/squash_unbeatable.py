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

# huapen / heye 两个循环：跳过无敌
old = '''            foreach (var obj in te.huapen[p.x - 1].ToArray())
            {
                if (obj == null || !squashed.Add(obj))
                    continue;
                if (obj.gameObject == gameObject && not_me)
                    continue;
'''
new = '''            foreach (var obj in te.huapen[p.x - 1].ToArray())
            {
                if (obj == null || !squashed.Add(obj))
                    continue;
                if (obj.gameObject == gameObject && not_me)
                    continue;
                //无敌植物不会被压扁
                if (obj.temp_unbeatable)
                    continue;
'''
assert t.count(old) == 1, ('huapen', t.count(old))
t = t.replace(old, new, 1)

old = '''            foreach (var obj in te.heye[p.x - 1].ToArray())
            {
                if (obj == null || !squashed.Add(obj))
                    continue;
                if (obj.gameObject == gameObject && not_me)
                    continue;
'''
new = '''            foreach (var obj in te.heye[p.x - 1].ToArray())
            {
                if (obj == null || !squashed.Add(obj))
                    continue;
                if (obj.gameObject == gameObject && not_me)
                    continue;
                //无敌植物不会被压扁
                if (obj.temp_unbeatable)
                    continue;
'''
assert t.count(old) == 1, ('heye', t.count(old))
t = t.replace(old, new, 1)

old = '''            foreach (var obj in te.plants[p.x - 1].ToArray())
            {
                if (obj == null || !squashed.Add(obj))
                    continue;
                if (obj.gameObject == gameObject && not_me)
                    continue;
'''
new = '''            foreach (var obj in te.plants[p.x - 1].ToArray())
            {
                if (obj == null || !squashed.Add(obj))
                    continue;
                if (obj.gameObject == gameObject && not_me)
                    continue;
                //无敌植物不会被压扁（不能靠 scr_die 直接杀掉）
                if (obj.temp_unbeatable)
                    continue;
'''
assert t.count(old) == 1, ('plants', t.count(old))
t = t.replace(old, new, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
out = t.replace('\n', sep)
data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
if bom and enc == 'utf-8-sig':
    data = b'\xef\xbb\xbf' + data
open(p, 'wb').write(data)
print('scr_squash invincible skip added; braces', b0, '->', b1)

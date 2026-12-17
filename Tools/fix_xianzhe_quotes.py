P = r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10_xianzhezhishi_anim.cs'
b = open(P, 'rb').read()
s = b.decode('gb18030')
nl = '\r\n' if '\r\n' in s else '\n'

fixes = [
    ('now_animation + 出现', 'now_animation + "出现"'),
    ('now_animation + idle', 'now_animation + "idle"'),
    ('now_animation + 消失', 'now_animation + "消失"'),
]
for a, bb in fixes:
    n = s.count(a)
    s = s.replace(a, bb)
    print('fixed', a, '->', bb, 'count', n)

open(P, 'wb').write(s.encode('gb18030'))
print('braces', s.count('{'), s.count('}'))

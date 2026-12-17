import os

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass
    return None

keys = ['screen_waterline', 'waterline_refresh', 'Zombie_screendoor_whitewater',
        'Zombie_innerarm_screendoor', 'Zombie_screendoor1'].__iter__()

for f in ['Event_tiemenluzhang.cs', 'Event_tietongtiemen.cs']:
    p = None
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if f in fs:
            p = os.path.join(dp, f)
            break
    s = read(p)
    L = s.replace('\r\n', '\n').split('\n')
    print('==', f, 'braces', s.count('{'), s.count('}'), 'lines', len(L))
    for i, l in enumerate(L):
        if ('screen_waterline' in l or 'waterline_refresh' in l
                or 'Zombie_screendoor_whitewater' in l
                or 'Zombie_innerarm_screendoor' in l
                or 'Zombie_screendoor1' in l):
            print('%4d %s' % (i + 1, l.strip()[:130]))

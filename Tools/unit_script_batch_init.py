import os, re

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e, b[:3] == b'\xef\xbb\xbf'
        except Exception:
            pass
    return None, None, False

def write(p, s, enc, bom):
    d = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
    if bom and enc == 'utf-8-sig':
        d = b'\xef\xbb\xbf' + d
    open(p, 'wb').write(d)

# 1) 把所有类的 override Start_Init 改成 override On_Start_Init
changed = []
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        q = os.path.join(dp, f)
        s, enc, bom = read(q)
        if s is None or 'override void Start_Init()' not in s:
            continue
        s2 = s.replace('public override void Start_Init()', 'protected override void On_Start_Init()')
        s2 = s2.replace('base.Start_Init();', 'base.On_Start_Init();')
        write(q, s2, enc, bom)
        changed.append(q)
print('converted classes:', len(changed))
for q in changed:
    print('   ', q.replace('Assets\\Resources\\', ''))

# 2) Event_terrain：批量初始化场景里的 UnitScript
p = r'Assets\Resources\物体\world\Event_terrain.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = '        zombie_startidle_create(5, 5);' + nl + '    }' + nl
assert s.count(old) == 1, s.count(old)
new = ('        zombie_startidle_create(5, 5);' + nl +
       nl +
       '        //场景里挂载的 UnitScript 统一初始化（Start 一定在所有 Awake 之后）' + nl +
       '        init_scene_units();' + nl +
       '    }' + nl +
       nl +
       '    //obj_terrain 相当于所有场景物体的开端，由它批量调用场景内 UnitScript 的初始化' + nl +
       '    private void init_scene_units()' + nl +
       '    {' + nl +
       '        foreach (var unit in FindObjectsByType<UnitScript>(FindObjectsSortMode.None))' + nl +
       '            unit.Start_Init();' + nl +
       '    }' + nl)
s = s.replace(old, new, 1)
write(p, s, enc, bom)
print('Event_terrain patched | braces', s.count('{'), s.count('}'))

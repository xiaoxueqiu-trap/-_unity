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

# 1) terrain 批量：恢复成只扫激活物体（未激活的交给 Unity 的 Start 语义）
p = r'Assets\Resources\物体\world\Event_terrain.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = ('        //包含未激活的物体：以前未激活物体的 Start 会在首次启用时才跑，现在没有 Start 了，这里统一初始化' + nl +
       '        foreach (var unit in FindObjectsByType<UnitScript>(FindObjectsInactive.Include, FindObjectsSortMode.None))' + nl +
       '            unit.Start_Init();')
new = ('        //只处理已激活的物体；未激活的物体等它第一次被启用时由 UnitScript.Start 初始化（和原来 Start 的行为一致）' + nl +
       '        foreach (var unit in FindObjectsByType<UnitScript>(FindObjectsSortMode.None))' + nl +
       '            unit.Start_Init();')
assert s.count(old) == 1
s = s.replace(old, new, 1)
write(p, s, enc, bom)
print('terrain reverted to active-only | braces', s.count('{'), s.count('}'))

# 2) UnitScript 加 Start 兜底（Unity 的 Start 语义：首次激活时执行一次）
p = r'Assets\Resources\脚本\UnitScript.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = ('    protected virtual void On_Start_Init()' + nl + '    {' + nl + '    }' + nl)
new = ('    protected virtual void On_Start_Init()' + nl + '    {' + nl + '    }' + nl +
       nl +
       '    //兜底：保留 Unity 的 Start 语义——物体首次被激活时执行一次。' + nl +
       '    //创建者已经调用过 Start_Init 的话这里什么都不做（幂等）。' + nl +
       '    protected virtual void Start()' + nl + '    {' + nl + '        Start_Init();' + nl + '    }' + nl)
assert s.count(old) == 1
s = s.replace(old, new, 1)
write(p, s, enc, bom)
print('UnitScript patched | braces', s.count('{'), s.count('}'))
print(s.replace('\r', ''))

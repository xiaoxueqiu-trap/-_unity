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

# ---- Event_stuff_throw: transform.GetChild(0).GetComponent<SpriteRenderer>() -> SerializeField ----
p = r'Assets\Resources\物体\僵尸\其他\Event_stuff_throw.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
assert '[SerializeField] private SpriteRenderer spriteRenderer;' not in s
s = s.replace('    private void Awake()' + nl + '    {' + nl + '        _propBlock = new MaterialPropertyBlock();' + nl + '    }',
              '    [Header("预制体引用")]' + nl +
              '    [SerializeField] private SpriteRenderer spriteRenderer;' + nl + nl +
              '    private void Awake()' + nl + '    {' + nl +
              '        _propBlock = new MaterialPropertyBlock();' + nl +
              '        if (spriteRenderer == null)' + nl +
              '            spriteRenderer = transform.GetChild(0).GetComponent<SpriteRenderer>();' + nl +
              '    }', 1)
s = s.replace('        SpriteRenderer = transform.GetChild(0).GetComponent<SpriteRenderer>();' + nl,
              '        SpriteRenderer = spriteRenderer;' + nl, 1)
write(p, s, enc, bom)
print('stuff_throw serialized | braces', s.count('{'), s.count('}'))

# ---- Event_dirt_zombiemake: transform.GetChild(0) -> SerializeField ----
p = r'Assets\Resources\物体\僵尸\舞王\Event_dirt_zombiemake.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
assert '[SerializeField] private Transform main' not in s
s = s.replace('    protected Transform main;',
              '    [Header("预制体引用")]\n    [SerializeField] private Transform main;', 1)
s = s.replace('    private void Awake()' + nl + '    {' + nl,
              '    private void Awake()' + nl + '    {' + nl +
              '        if (main == null)' + nl +
              '            main = transform.GetChild(0);' + nl, 1)
s = s.replace('        main = transform.GetChild(0);' + nl, '', 1)
write(p, s, enc, bom)
print('dirt_zombiemake serialized | braces', s.count('{'), s.count('}'))

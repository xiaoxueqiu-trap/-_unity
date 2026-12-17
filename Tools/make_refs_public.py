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

def edit(p, pairs, label):
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    for old, new in pairs:
        old = old.replace('NL', nl)
        new = new.replace('NL', nl)
        assert s.count(old) == 1, (label, old[:60].replace(nl, '|'), s.count(old))
        s = s.replace(old, new, 1)
    assert s.count('{') == s.count('}'), (label,)
    write(p, s, enc, bom)
    print(label, 'ok')

# 把 protected 的引用字段改成 public，方便编辑器脚本赋值
edit(r'Assets\Resources\物体\僵尸\zombie_normal.cs', [
    ('    [SerializeField] protected Transform shadow;', '    public Transform shadow;'),
    ('    [SerializeField] protected SpriteRenderer shadow_sprrenderer;', '    public SpriteRenderer shadow_sprrenderer;'),
], 'zombie_normal')

edit(r'Assets\Resources\物体\boss\bossparent.cs', [
    ('    [SerializeField] protected Animator animator;', '    public Animator animator;'),
], 'bossparent')

edit(r'Assets\Resources\物体\植物\plantparent.cs', [
    ('    [SerializeField] protected Transform butter_hat;', '    public Transform butter_hat;'),
    ('    [SerializeField] protected Transform ice_shadow;', '    public Transform ice_shadow;'),
    ('    [SerializeField] protected Transform sleeping;', '    public Transform sleeping;'),
    ('    [SerializeField] protected Transform shadow;', '    public Transform shadow;'),
    ('    [SerializeField] protected SpriteRenderer shadow_sprrenderer;', '    public SpriteRenderer shadow_sprrenderer;'),
], 'plantparent')

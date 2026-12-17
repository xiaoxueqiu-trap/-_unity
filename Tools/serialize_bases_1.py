import re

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

def edit(p, pairs):
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    for old, new in pairs:
        old = old.replace('NL', nl)
        new = new.replace('NL', nl)
        assert s.count(old) == 1, (p.split('\\')[-1], old[:60].replace(nl, '|'), s.count(old))
        s = s.replace(old, new, 1)
    assert s.count('{') == s.count('}'), (p, s.count('{'), s.count('}'))
    write(p, s, enc, bom)
    print('%-26s ok braces=%d/%d' % (p.split('\\')[-1], s.count('{'), s.count('}')))

# ---------- 1) gongyuan_parent：块挪到类开头，字段改 public ----------
p = r'Assets\Resources\物体\僵尸\gongyuan_parent.cs'
old_block = ('    [Header("预制体引用")]NL'
             '    [SerializeField] protected Collider this_collider;NL'
             '    [SerializeField] public BoxCollider boxcollider;NL')
new_block = ('    [Header("预制体引用")]NL'
             '    public Collider this_collider;NL'
             '    public BoxCollider boxcollider;NL'
             '    public SortingGroup sorting_group;NL'
             '    public Transform main;NL'
             'NL')
edit(p, [
    ('public class gongyuan_parent : UnitScriptNL{NL', 'public class gongyuan_parent : UnitScriptNL{NL' + new_block),
    (old_block, ''),
    ('    protected SortingGroup sorting_group;' + 'NL', ''),
    ('    [HideInInspector] public Transform main;' + 'NL', ''),
    # Awake 兜底
    ('        this_collider = GetComponent<Collider>();' + 'NL' +
     '        if (boxcollider == null)' + 'NL' +
     '            boxcollider = GetComponent<BoxCollider>();' + 'NL',
     '        this_collider = GetComponent<Collider>();' + 'NL' +
     '        if (boxcollider == null)' + 'NL' +
     '            boxcollider = GetComponent<BoxCollider>();' + 'NL'),
])
print('   note: gongyuan_parent awake 已含 fallback')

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

def edit(p, pairs, label):
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    for old, new in pairs:
        old = old.replace('NL', nl)
        new = new.replace('NL', nl)
        assert s.count(old) == 1, (label, old[:60].replace(nl, '|'), s.count(old))
        s = s.replace(old, new, 1)
    assert s.count('{') == s.count('}'), label
    write(p, s, enc, bom)
    print('%-22s ok' % label)

R = r'Assets\Resources\物体\异变'

# 基类
edit(os.path.join(R, 'heterotacticparent.cs'), [
    ('class heterotacticparent : MonoBehaviour', 'class heterotacticparent : UnitScript'),
    ('    void Start()', '    protected override void On_Start_Init()'),
], 'heterotacticparent')

# 三个子类（原本是 private void Start，隐藏了基类的方法）
for name in ['Event_hete_jianguo', 'Event_hete_chocolate', 'Event_hete_wandou']:
    p = os.path.join(R, name + '.cs')
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    m = re.search(r'[ \t]*(?:private |public |protected )?void Start\s*\(\)', s)
    assert m, name
    s = s[:m.start()] + '    protected override void On_Start_Init()' + s[m.end():]
    assert s.count('{') == s.count('}')
    write(p, s, enc, bom)
    print('%-22s ok' % name)

# 创建点：异变实例
p = r'Assets\Resources\脚本\p_and_z_script.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = '            h.main = zombie1.GetComponent<zombie_normal>();' + nl
assert s.count(old) == 1
s = s.replace(old, old + '            h.Start_Init();' + nl, 1)
assert s.count('{') == s.count('}')
write(p, s, enc, bom)
print('p_and_z_script ok (heterotactic call)')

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

def edit(p, pairs, label):
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    for old, new in pairs:
        old = old.replace('NL', nl)
        new = new.replace('NL', nl)
        assert s.count(old) == 1, (label, old[:70].replace(nl, '|'), s.count(old))
        s = s.replace(old, new, 1)
    assert s.count('{') == s.count('}'), (label, s.count('{'), s.count('}'))
    write(p, s, enc, bom)
    print('%-26s ok braces=%d/%d' % (label, s.count('{'), s.count('}')))

HEADER = '    [Header("预制体引用")]NL'

# ---------- obstancleparent ----------
edit(r'Assets\Resources\物体\障碍\obstancleparent.cs', [
    ('public class obstancleparent : MonoBehaviourNL{NL',
     'public class obstancleparent : MonoBehaviourNL{NL' + HEADER +
     '    public Collider this_collider;NL' + 'NL'),
    ('    protected Collider this_collider;' + 'NL', ''),
    ('        this_collider = GetComponent<Collider>();' + 'NL',
     '        if (this_collider == null)' + 'NL' +
     '            this_collider = GetComponent<Collider>();' + 'NL'),
], 'obstancleparent')

# ---------- cardfightparent ----------
edit(r'Assets\Resources\物体\卡片\cardfightparent.cs', [
    ('public class cardfightparent : UnitScriptNL{NL',
     'public class cardfightparent : UnitScriptNL{NL' + HEADER +
     '    public Transform card_image;NL' + 'NL'),
    ('    protected Transform card_image;' + 'NL', ''),
    ('        card_image = transform.GetChild(0);' + 'NL',
     '        if (card_image == null)' + 'NL' +
     '            card_image = transform.GetChild(0);' + 'NL'),
], 'cardfightparent')

# ---------- zombie_normal ----------
edit(r'Assets\Resources\物体\僵尸\zombie_normal.cs', [
    ('public class zombie_normal : zombieparentNL{NL',
     'public class zombie_normal : zombieparentNL{NL' + HEADER +
     '    [SerializeField] protected Transform shadow;NL' +
     '    [SerializeField] protected SpriteRenderer shadow_sprrenderer;NL' + 'NL'),
    ('    protected Transform shadow;' + 'NL', ''),
    ('    protected SpriteRenderer shadow_sprrenderer;' + 'NL', ''),
    ('        shadow = transform.Find("obj_shadow");' + 'NL' +
     '        if (shadow)' + 'NL' +
     '            shadow_sprrenderer = shadow.GetComponent<SpriteRenderer>();' + 'NL',
     '        if (shadow == null)' + 'NL' +
     '            shadow = transform.Find("obj_shadow");' + 'NL' +
     '        if (shadow && shadow_sprrenderer == null)' + 'NL' +
     '            shadow_sprrenderer = shadow.GetComponent<SpriteRenderer>();' + 'NL'),
], 'zombie_normal')

# ---------- bossparent ----------
edit(r'Assets\Resources\物体\boss\bossparent.cs', [
    ('public class bossparent : zombieparentNL{NL',
     'public class bossparent : zombieparentNL{NL' + HEADER +
     '    [SerializeField] protected Animator animator;NL' +
     '    public SpriteRenderer spriteRenderer;NL' + 'NL'),
    ('    protected Animator animator;' + 'NL', ''),
    ('    [HideInInspector] public SpriteRenderer spriteRenderer;' + 'NL', ''),
    ('        sorting_group = transform.GetComponent<SortingGroup>();' + 'NL' +
     '        main = transform.GetChild(0);' + 'NL' +
     '        main.localPosition = terrain;' + 'NL' +
     '        animator = main.GetComponent<Animator>();' + 'NL' +
     '        spriteRenderer = main.GetComponent<SpriteRenderer>();' + 'NL',
     '        if (sorting_group == null)' + 'NL' +
     '            sorting_group = GetComponent<SortingGroup>();' + 'NL' +
     '        if (main == null)' + 'NL' +
     '            main = transform.GetChild(0);' + 'NL' +
     '        main.localPosition = terrain;' + 'NL' +
     '        if (animator == null)' + 'NL' +
     '            animator = main.GetComponent<Animator>();' + 'NL' +
     '        if (spriteRenderer == null)' + 'NL' +
     '            spriteRenderer = main.GetComponent<SpriteRenderer>();' + 'NL'),
], 'bossparent')
print('done')

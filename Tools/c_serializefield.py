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

def insert_before_anchor(s, nl, fields):
    anchor = '    private bool is_inited;' + nl
    assert s.count(anchor) == 1, 'anchor'
    block = ''.join('    [SerializeField] private %s;%s' % (f, nl) for f in fields)
    block = '    [Header("预制体引用")]' + nl + block
    return s.replace(anchor, block + nl + anchor, 1)

# ---------------- Event_plant_squash ----------------
p = r'Assets\Resources\物体\植物\其他\Event_plant_squash.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
if 'SerializeField] private SpriteRenderer spriteRenderer' not in s:
    s = insert_before_anchor(s, nl, ['SpriteRenderer spriteRenderer'])
    # 去掉 Init 里的 GetComponent，改由 Awake 兜底
    s = s.replace('        spriteRenderer = GetComponent<SpriteRenderer>();' + nl, '', 1)
    # 新增 Awake
    s = s.replace('    private void Start()' + nl,
                  '    private void Awake()' + nl +
                  '    {' + nl +
                  '        if (spriteRenderer == null)' + nl +
                  '            spriteRenderer = GetComponent<SpriteRenderer>();' + nl +
                  '    }' + nl + nl +
                  '    private void Start()' + nl, 1)
    write(p, s, enc, bom)
    print('plant_squash ok')

# ---------------- Event_prompt ----------------
p = r'Assets\Resources\物体\杂项\Event_prompt.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
if 'SerializeField] private TMP_Text text' not in s:
    s = insert_before_anchor(s, nl, ['TMP_Text text'])
    s = s.replace('        text = transform.GetChild(1).GetComponent<TMP_Text>();' + nl, '', 1)
    s = s.replace('    private void Start()' + nl,
                  '    private void Awake()' + nl +
                  '    {' + nl +
                  '        if (text == null)' + nl +
                  '            text = transform.GetChild(1).GetComponent<TMP_Text>();' + nl +
                  '    }' + nl + nl +
                  '    private void Start()' + nl, 1)
    write(p, s, enc, bom)
    print('prompt ok')

# ---------------- Event_bullet_effect ----------------
p = r'Assets\Resources\物体\特效\Event_bullet_effect.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
if 'SerializeField] private SpriteRenderer spriteRenderer' not in s:
    s = insert_before_anchor(s, nl, ['SpriteRenderer spriteRenderer'])
    s = s.replace('transform.GetComponent<SpriteRenderer>()', 'spriteRenderer')
    s = s.replace('    private void Start()' + nl,
                  '    private void Awake()' + nl +
                  '    {' + nl +
                  '        if (spriteRenderer == null)' + nl +
                  '            spriteRenderer = GetComponent<SpriteRenderer>();' + nl +
                  '    }' + nl + nl +
                  '    private void Start()' + nl, 1)
    write(p, s, enc, bom)
    print('bullet_effect ok')

# ---------------- Event_jala_fire / over ----------------
for rel in [r'物体\植物\爆炸\火爆辣椒爆炸\Event_jala_fire.cs',
            r'物体\植物\爆炸\火爆辣椒爆炸\Event_jala_fire_over.cs']:
    p = os.path.join(r'Assets\Resources', rel)
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    if 'SerializeField] private Animator animator' in s:
        continue
    s = insert_before_anchor(s, nl, ['Animator animator', 'SpriteRenderer spriteRenderer'])
    s = s.replace('        animator = GetComponent<Animator>();' + nl +
                  '        spriteRenderer = GetComponent<SpriteRenderer>();' + nl,
                  '        if (animator == null)' + nl +
                  '            animator = GetComponent<Animator>();' + nl +
                  '        if (spriteRenderer == null)' + nl +
                  '            spriteRenderer = GetComponent<SpriteRenderer>();' + nl, 1)
    write(p, s, enc, bom)
    print(rel, 'ok')

# ---------------- Event_zombieboom ----------------
p = r'Assets\Resources\物体\僵尸\其他\灰烬\Event_zombieboom.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
if 'SerializeField] private Animator animator' not in s:
    s = insert_before_anchor(s, nl, ['Animator animator'])
    s = s.replace('        animator = GetComponent<Animator>();' + nl,
                  '        if (animator == null)' + nl +
                  '            animator = GetComponent<Animator>();' + nl, 1)
    write(p, s, enc, bom)
    print('zombieboom ok')

# ---------------- Event_fuhuopartical ----------------
p = r'Assets\Resources\物体\boss\第4期\幽幽子\Event_fuhuopartical.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
if 'SerializeField] private Animator animator' not in s:
    s = insert_before_anchor(s, nl, ['Animator animator', 'SpriteRenderer spriterenderer'])
    s = s.replace('        animator = GetComponent<Animator>();' + nl +
                  '        spriterenderer = GetComponent<SpriteRenderer>();' + nl,
                  '        if (animator == null)' + nl +
                  '            animator = GetComponent<Animator>();' + nl +
                  '        if (spriterenderer == null)' + nl +
                  '            spriterenderer = GetComponent<SpriteRenderer>();' + nl, 1)
    write(p, s, enc, bom)
    print('fuhuopartical ok')

print('done')

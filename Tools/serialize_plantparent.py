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

p = r'Assets\Resources\物体\植物\plantparent.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'

def rep(old, new):
    global s
    old = old.replace('NL', nl)
    new = new.replace('NL', nl)
    assert s.count(old) == 1, (old[:60].replace(nl, '|'), s.count(old))
    s = s.replace(old, new, 1)

# 1) 顶部插入引用块
head = 'public class plantparent : gongyuan_parent' + nl + '{' + nl
assert s.count(head) == 1
rep(head, head +
    '    [Header("预制体引用")]' + nl +
    '    public SkeletonRenderTexture skeletonRenderTexture;' + nl +
    '    public SkeletonPartRenderTexture[] partRenderTextures;' + nl +
    '    public Transform ladder;' + nl +
    '    [SerializeField] protected Transform butter_hat;' + nl +
    '    [SerializeField] protected Transform ice_shadow;' + nl +
    '    [SerializeField] protected Transform sleeping;' + nl +
    '    [SerializeField] protected Transform shadow;' + nl +
    '    [SerializeField] protected SpriteRenderer shadow_sprrenderer;' + nl + nl)

# 2) 删除旧声明
rep('    [Header("发光/透明用的 SkeletonRenderTexture（Spine 物体上），Awake 里自动查找并默认关闭")]' + nl +
    '    public SkeletonRenderTexture skeletonRenderTexture;' + nl + nl, '')
rep('    [Header("骨架被 SkeletonRenderSeparator 拆成多个 part 时，每个 part 各一个 RenderTexture，Awake 里自动查找并默认关闭")]' + nl +
    '    public SkeletonPartRenderTexture[] partRenderTextures;' + nl + nl, '')
rep('    protected Transform butter_hat;' + nl +
    '    protected Transform ice_shadow;' + nl +
    '    [HideInInspector] public Transform ladder;' + nl +
    '    protected Transform sleeping;' + nl +
    '    protected Transform shadow;' + nl +
    '    protected SpriteRenderer shadow_sprrenderer;' + nl, '')

# 3) Awake: partRenderTextures 兜底
rep('        // SkeletonRenderSeparator 拆出来的 part 用的 RenderTexture，同样默认关闭' + nl +
    '        partRenderTextures = GetComponentsInChildren<SkeletonPartRenderTexture>(true);' + nl,
    '        // SkeletonRenderSeparator 拆出来的 part 用的 RenderTexture，同样默认关闭' + nl +
    '        if (partRenderTextures == null || partRenderTextures.Length == 0)' + nl +
    '            partRenderTextures = GetComponentsInChildren<SkeletonPartRenderTexture>(true);' + nl)

# 4) Awake: shadow 兜底
rep('        shadow = transform.Find("obj_shadow");' + nl +
    '        if (shadow)' + nl +
    '            shadow_sprrenderer = shadow.GetComponent<SpriteRenderer>();' + nl,
    '        if (shadow == null)' + nl +
    '            shadow = transform.Find("obj_shadow");' + nl +
    '        if (shadow && shadow_sprrenderer == null)' + nl +
    '            shadow_sprrenderer = shadow.GetComponent<SpriteRenderer>();' + nl)

# 5) init(): 子物体查找兜底
rep('        butter_hat = main.Find("Cornpult_butter_splat");' + nl +
    '        ice_shadow = main.Find("icetrap");' + nl +
    '        ladder = main.Find("ladder");' + nl +
    '        sleeping = main.Find("zzz");' + nl,
    '        if (butter_hat == null)' + nl +
    '            butter_hat = main.Find("Cornpult_butter_splat");' + nl +
    '        if (ice_shadow == null)' + nl +
    '            ice_shadow = main.Find("icetrap");' + nl +
    '        if (ladder == null)' + nl +
    '            ladder = main.Find("ladder");' + nl +
    '        if (sleeping == null)' + nl +
    '            sleeping = main.Find("zzz");' + nl)

assert s.count('{') == s.count('}'), (s.count('{'), s.count('}'))
write(p, s, enc, bom)
print('plantparent ok braces', s.count('{'), s.count('}'))
L = s.replace('\r', '').split('\n')
for i in range(0, 16):
    print('%4d %s' % (i + 1, L[i]))

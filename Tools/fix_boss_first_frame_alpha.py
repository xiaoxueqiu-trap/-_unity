import os

NL = '\r\n'

def patch(path, enc, old, new, label):
    raw = open(path, 'rb').read()
    s = raw.decode(enc)
    assert s.count(old) == 1, (label, s.count(old))
    s = s.replace(old, new)
    open(path, 'wb').write(s.encode(enc))
    print('patched', label)

# ---------- Event_boss4（mat_hunse，不吃顶点色，需要把 _Color 写进 MPB） ----------
p4 = r'Assets\Resources\物体\boss\第2期\克劳恩皮丝(和取访)\Event_boss4.cs'
old4 = '        spriteRenderer.color = new Color(1, 1, 1, 0);' + NL
new4 = (old4
        + '        //立刻把初始透明写进属性块，避免第一帧用材质默认的 _Color（不透明）渲染' + NL
        + '        spriteRenderer.GetPropertyBlock(_propBlock);' + NL
        + '        _propBlock.SetColor("_Color", spriteRenderer.color);' + NL
        + '        spriteRenderer.SetPropertyBlock(_propBlock);' + NL)
patch(p4, 'gb18030', old4, new4, 'Event_boss4')

# ---------- Event_boss2（同上） ----------
p2 = r'Assets\Resources\物体\boss\第2期\东风谷早苗\Event_boss2.cs'
old2 = '        spriteRenderer.color = new Color(1, 1, 1, 0);' + NL
new2 = (old2
        + '        //立刻把初始透明写进属性块，避免第一帧用材质默认的 _Color（不透明）渲染' + NL
        + '        spriteRenderer.GetPropertyBlock(_propBlock);' + NL
        + '        _propBlock.SetColor("_Color", spriteRenderer.color);' + NL
        + '        spriteRenderer.SetPropertyBlock(_propBlock);' + NL)
patch(p2, 'gb18030', old2, new2, 'Event_boss2')

# ---------- Event_boss_font（默认精灵材质吃顶点色，但初始化在 Start，首帧仍是默认白） ----------
pf = r'Assets\Resources\物体\boss\Event_boss_font.cs'
oldf = ('    // Start is called before the first frame update' + NL
        + '    void Start()' + NL
        + '    {' + NL
        + '        spriteRenderer = transform.GetComponent<SpriteRenderer>();' + NL
        + '        spriteRenderer.sprite = sprite;' + NL
        + '        spriteRenderer.color = new Color(1,1,1,0);' + NL
        + '    }' + NL)
newf = ('    private void Awake()' + NL
        + '    {' + NL
        + '        spriteRenderer = transform.GetComponent<SpriteRenderer>();' + NL
        + '        spriteRenderer.sprite = sprite;' + NL
        + '        //在 Awake 里就设成全透明，避免生成那一帧用默认颜色（不透明）渲染' + NL
        + '        spriteRenderer.color = new Color(1, 1, 1, 0);' + NL
        + '    }' + NL)
patch(pf, 'utf-8-sig', oldf, newf, 'Event_boss_font')

NL = chr(13) + chr(10)
p = r'Assets\Resources\物体\控制\Event_controller.cs'
b = open(p, 'rb').read()
s = b.decode('utf-8')

# 1) 字段
old = '    private void Awake()' + NL + '    {' + NL
new = ('    //时停：背景降饱和（背景材质已换成 mat_hunse）' + NL +
       '    private MaterialPropertyBlock _bgBlock;' + NL +
       '    private SpriteRenderer _bgRenderer;' + NL +
       NL + old)
assert s.count(old) == 1, ('awake', s.count(old))
s = s.replace(old, new)

# 2) Awake 里取背景 renderer
old2 = '        global.background = background;' + NL
new2 = ('        global.background = background;' + NL +
        '        _bgBlock = new MaterialPropertyBlock();' + NL +
        '        if (background != null)' + NL +
        '            _bgRenderer = background.GetComponent<SpriteRenderer>();' + NL)
assert s.count(old2) == 1, ('bg ref', s.count(old2))
s = s.replace(old2, new2)

# 3) Update 里按 global.is_shiting 设置背景灰度
old3 = '    void Update()' + NL + '    {' + NL
new3 = (old3 +
        '        //时停：背景降饱和' + NL +
        '        if (_bgRenderer != null)' + NL +
        '        {' + NL +
        '            _bgRenderer.GetPropertyBlock(_bgBlock);' + NL +
        '            bool gray = global.is_shiting;' + NL +
        '            _bgBlock.SetFloat("_isGray", gray ? 1f : 0f);' + NL +
        '            if (gray)' + NL +
        '            {' + NL +
        '                _bgBlock.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));' + NL +
        '                _bgBlock.SetFloat("_Grayscale", 1f);' + NL +
        '                _bgBlock.SetFloat("GrayIntensity", 1f);' + NL +
        '                _bgBlock.SetFloat("_RValue", 0.299f);' + NL +
        '                _bgBlock.SetFloat("_GValue", 0.587f);' + NL +
        '                _bgBlock.SetFloat("_BValue", 0.114f);' + NL +
        '            }' + NL +
        '            _bgRenderer.SetPropertyBlock(_bgBlock);' + NL +
        '        }' + NL)
assert s.count(old3) == 1, ('update', s.count(old3))
s = s.replace(old3, new3)
open(p, 'wb').write(s.encode('utf-8'))
print('patched Event_controller background gray')

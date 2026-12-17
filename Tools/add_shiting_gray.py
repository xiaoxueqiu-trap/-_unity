NL = chr(13) + chr(10)

# ---------- 1) global.cs：新增时停开关 ----------
p = r'Assets\Resources\物体\world\global.cs'
b = open(p, 'rb').read()
s = b.decode('gb18030')

old = '    public static bool is_windowblack_none = false;' + NL
new = ('    public static bool is_windowblack_none = false;' + NL +
       '    //时停：为 true 时植物/植物子弹/背景统一降饱和（灰度）' + NL +
       '    public static bool is_shiting = false;' + NL)
assert s.count(old) == 1, ('flag', s.count(old))
s = s.replace(old, new)

old2 = '        is_windowblack_none = false;' + NL
new2 = ('        is_windowblack_none = false;' + NL +
        '        is_shiting = false;' + NL)
assert s.count(old2) == 1, ('reset', s.count(old2))
s = s.replace(old2, new2)
open(p, 'wb').write(s.encode('gb18030'))
print('patched global.cs is_shiting')

# ---------- 2) plantparent.draw_event：时停优先走灰度 ----------
p2 = r'Assets\Resources\物体\植物\plantparent.cs'
b2 = open(p2, 'rb').read()
s2 = b2.decode('utf-8-sig')

old3 = ('        //梦幻' + NL +
        '        if (imitate)' + NL)
new3 = ('        //时停：所有植物降饱和（灰度），优先级最高' + NL +
        '        if (global.is_shiting)' + NL +
        '        {' + NL +
        '            _propBlock.SetFloat("_isGray", 1);' + NL +
        '            _propBlock.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));' + NL +
        '            _propBlock.SetFloat("_Grayscale", 1);' + NL +
        '            _propBlock.SetFloat("GrayIntensity", 1);' + NL +
        '            _propBlock.SetFloat("_RValue", 0.299f);' + NL +
        '            _propBlock.SetFloat("_GValue", 0.587f);' + NL +
        '            _propBlock.SetFloat("_BValue", 0.114f);' + NL +
        '        }' + NL +
        '        //梦幻' + NL +
        '        else if (imitate)' + NL)
assert s2.count(old3) == 1, ('plant', s2.count(old3))
s2 = s2.replace(old3, new3)
open(p2, 'wb').write(s2.encode('utf-8-sig'))
print('patched plantparent.draw_event')

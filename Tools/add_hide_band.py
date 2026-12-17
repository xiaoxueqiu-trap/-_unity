import io, re

SH = r'Assets\Resources\着色器\sha_edge_fade.shader'
MAT = r'Assets\Resources\着色器\mat_boss_bg_fade.mat'

# ---------- 1) 着色器 ----------
b = open(SH, 'rb').read()
s = b.decode('utf-8-sig')
bom = b[:3] == b'\xef\xbb\xbf'
nl = '\r\n' if '\r\n' in s else '\n'

old_props = ('        [Header(Edge Fade UV)]' + nl +
             '        _LeftFade ("Left Fade", Range(0, 0.5)) = 0.15' + nl +
             '        _RightFade ("Right Fade", Range(0, 0.5)) = 0.15' + nl +
             '        _FadePower ("Fade Power", Range(0.2, 4)) = 1' + nl)
new_props = ('        [Header(Edge Hide / Fade UV)]' + nl +
             '        _LeftHide ("Left Hide", Range(0, 0.5)) = 0' + nl +
             '        _LeftFade ("Left Fade", Range(0, 0.5)) = 0.15' + nl +
             '        _RightHide ("Right Hide", Range(0, 0.5)) = 0' + nl +
             '        _RightFade ("Right Fade", Range(0, 0.5)) = 0.15' + nl +
             '        _FadePower ("Fade Power", Range(0.2, 4)) = 1' + nl)
assert s.count(old_props) == 1, 'props'
s = s.replace(old_props, new_props, 1)

old_uniforms = ('            float _LeftFade;' + nl +
                '            float _RightFade;' + nl)
new_uniforms = ('            float _LeftHide;' + nl +
                '            float _LeftFade;' + nl +
                '            float _RightHide;' + nl +
                '            float _RightFade;' + nl)
assert s.count(old_uniforms) == 1, 'uniforms'
s = s.replace(old_uniforms, new_uniforms, 1)

old_mask = ('                // 左右两边按 UV 淡化，两边的距离分别由 _LeftFade / _RightFade 控制' + nl +
            '                float u = i.uv.x;' + nl +
            '                float lf = max(_LeftFade, 0.0001);' + nl +
            '                float rf = max(_RightFade, 0.0001);' + nl +
            nl +
            '                float leftMask = smoothstep(0.0, lf, u);' + nl +
            '                float rightMask = 1.0 - smoothstep(1.0 - rf, 1.0, u);' + nl)
new_mask = ('                // 左右两边：先隐藏 _LeftHide/_RightHide 距离，再在后面的 _LeftFade/_RightFade 距离里淡化' + nl +
            '                float u = i.uv.x;' + nl +
            '                float lh = clamp(_LeftHide, 0.0, 0.5);' + nl +
            '                float lf = max(_LeftFade, 0.0001);' + nl +
            '                float rh = clamp(_RightHide, 0.0, 0.5);' + nl +
            '                float rf = max(_RightFade, 0.0001);' + nl +
            nl +
            '                // 左边：u < lh 完全透明，lh ~ lh+lf 之间淡入' + nl +
            '                float leftMask = smoothstep(lh, lh + lf, u);' + nl +
            '                // 右边：u > 1-rh 完全透明，1-rh-rf ~ 1-rh 之间淡出' + nl +
            '                float rightMask = 1.0 - smoothstep(1.0 - rh - rf, 1.0 - rh, u);' + nl)
assert s.count(old_mask) == 1, 'mask'
s = s.replace(old_mask, new_mask, 1)

d = s.encode('utf-8')
if bom:
    d = b'\xef\xbb\xbf' + d
open(SH, 'wb').write(d)
print('shader patched; braces', s.count('{'), s.count('}'))

# ---------- 2) 材质 ----------
m = open(MAT, encoding='utf-8', errors='ignore').read()
if '_LeftHide' in m:
    print('material already has hide params')
else:
    old = '    - _FadePower: 1\n'
    new = ('    - _FadePower: 1\n'
           '    - _LeftHide: 0\n'
           '    - _RightHide: 0\n')
    assert m.count(old) == 1
    m = m.replace(old, new, 1)
    open(MAT, 'w', encoding='utf-8', newline='').write(m)
    print('material patched')

print()
print(open(SH, 'rb').read().decode('utf-8-sig').replace('\r', '')[:1500])

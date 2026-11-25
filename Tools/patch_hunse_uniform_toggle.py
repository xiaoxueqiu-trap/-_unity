import os

p = r'Assets\Resources\着色器\sha_hunse.shader'
raw = open(p, 'rb').read()
s = raw.decode('gb18030')
orig = s

# 1) property: no keyword toggle anymore (driven per-renderer via MaterialPropertyBlock)
old = '        [Toggle(_EFFECT_ON)] _EnableEffect ("Enable Neon Effect", Float) = 0.0\r\n'
new = '        _EnableEffect ("Enable Neon Effect (0/1)", Float) = 0.0\r\n'
assert s.count(old) == 1, 'prop'
s = s.replace(old, new)

# 2) remove shader_feature pragma
old = '            #pragma shader_feature _EFFECT_ON\r\n'
assert s.count(old) == 1, 'pragma'
s = s.replace(old, '')

# 3) declare uniform
old = '            float _AlphaCutoff, _PulseSpeed, _PulseAmount;\r\n'
new = '            float _AlphaCutoff, _PulseSpeed, _PulseAmount;\r\n            float _EnableEffect;\r\n'
assert s.count(old) == 1, 'uniform'
s = s.replace(old, new)

# 4) ifdef -> runtime branch
old = '                // ===== 可选 NeonGlow 效果 =====\r\n                #ifdef _EFFECT_ON\r\n'
new = '                // ===== 可选 NeonGlow 效果（与 Spine 的 RT quad 一致，用属性开关，支持 MaterialPropertyBlock）=====\r\n                if (_EnableEffect > 0.5) {\r\n'
assert s.count(old) == 1, 'ifdef'
s = s.replace(old, new)

old = '                finalAlpha = saturate(finalAlpha + saturate(bloomStrength));\r\n                #endif\r\n'
new = '                finalAlpha = saturate(finalAlpha + saturate(bloomStrength));\r\n                }\r\n'
assert s.count(old) == 1, 'endif'
s = s.replace(old, new)

assert s != orig
open(p, 'wb').write(s.encode('gb18030'))
print('patched', p)

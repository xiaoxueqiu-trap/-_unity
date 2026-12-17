import re

P = r'Assets\Resources\着色器\sha_hunse.shader'
raw = open(P, 'rb').read()
bom = raw[:3] == b'\xef\xbb\xbf'
s = raw.decode('utf-8-sig')
nl = '\r\n' if '\r\n' in s else '\n'

# 1) appdata 增加顶点色
old = ('            struct appdata {' + nl +
       '                float4 vertex : POSITION;' + nl +
       '                float2 uv : TEXCOORD0;' + nl +
       '            };')
new = ('            struct appdata {' + nl +
       '                float4 vertex : POSITION;' + nl +
       '                float2 uv : TEXCOORD0;' + nl +
       '                float4 color : COLOR;      // SpriteRenderer.color（含 alpha），必须接进来才会生效' + nl +
       '            };')
assert s.count(old) == 1, ('appdata', s.count(old))
s = s.replace(old, new, 1)

# 2) v2f 增加顶点色插值
old = ('            struct v2f {' + nl +
       '                float2 uv : TEXCOORD0;' + nl +
       '                float4 vertex : SV_POSITION;' + nl +
       '                float3 worldPos : TEXCOORD1;' + nl +
       '            };')
new = ('            struct v2f {' + nl +
       '                float2 uv : TEXCOORD0;' + nl +
       '                float4 vertex : SV_POSITION;' + nl +
       '                float3 worldPos : TEXCOORD1;' + nl +
       '                fixed4 color : COLOR;' + nl +
       '            };')
assert s.count(old) == 1, ('v2f', s.count(old))
s = s.replace(old, new, 1)

# 3) vert 里传顶点色
old = ('                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;' + nl +
       '                return o;')
new = ('                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;' + nl +
       '                o.color = v.color;' + nl +
       '                return o;')
assert s.count(old) == 1, ('vert', s.count(old))
s = s.replace(old, new, 1)

# 4) frag 里乘上顶点色（在预乘 alpha 之前，RGB/A 同步）
old = ('                fixed4 col = tex2D(_MainTex, i.uv);' + nl)
new = ('                fixed4 col = tex2D(_MainTex, i.uv);' + nl +
       '                // SpriteRenderer.color：RGB 和 A 一起乘，alpha 才能真正淡出' + nl +
       '                col *= i.color;' + nl)
assert s.count(old) == 1, ('frag', s.count(old))
s = s.replace(old, new, 1)

d = s.encode('utf-8')
if bom:
    d = b'\xef\xbb\xbf' + d
open(P, 'wb').write(d)
print('patched shader: COLOR support added; braces', s.count('{'), s.count('}'), 'endcg', s.count('ENDCG'))

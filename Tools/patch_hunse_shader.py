import io, os

p = r'Assets\Resources\着色器\sha_hunse.shader'
raw = open(p, 'rb').read()
s = raw.decode('gb18030')
orig = s

# ---------- 1) add _BloomMip0/1/2 properties ----------
old = '        _BloomRadius ("Bloom Radius", Range(0, 30)) = 6.0\r\n'
new = ('        _BloomRadius ("Bloom Radius", Range(0, 30)) = 6.0\r\n'
       '        _BloomMip0 ("Mip0 Weight (Near/Sharp)", Range(0, 2)) = 1.0\r\n'
       '        _BloomMip1 ("Mip1 Weight (Mid)", Range(0, 2)) = 0.55\r\n'
       '        _BloomMip2 ("Mip2 Weight (Far/Soft)", Range(0, 2)) = 0.3\r\n')
assert s.count(old) == 1
s = s.replace(old, new)

# ---------- 2) uniforms ----------
old = '            float _BloomThreshold, _BloomSoftness, _BloomRadius, _BloomIntensity;\r\n'
new = ('            float _BloomThreshold, _BloomSoftness, _BloomRadius, _BloomIntensity;\r\n'
       '            float _BloomMip0, _BloomMip1, _BloomMip2;\r\n')
assert s.count(old) == 1
s = s.replace(old, new)

# ---------- 3) AccumBloom with per-level weight + premultiplied taps ----------
old = '''            void AccumBloom(float2 uv, float2 texel, float radius, inout float3 rgbAcc, inout float wAcc) {
                [unroll]
                for (int t = 0; t < 8; t++) {
                    float ang = 0.7853982 * t;
                    float2 dir = float2(cos(ang), sin(ang));
                    float4 c = tex2D(_MainTex, uv + dir * texel * radius);
                    float w = BrightWeight(c.rgb, c.a);
                    rgbAcc += c.rgb * w;
                    wAcc += w;
                }
            }
'''.replace('\n', '\r\n')
new = '''            void AccumBloom(float2 uv, float2 texel, float radius, float levelWeight, inout float3 rgbAcc, inout float wAcc) {
                [unroll]
                for (int t = 0; t < 8; t++) {
                    float ang = 0.7853982 * t;
                    float2 dir = float2(cos(ang), sin(ang));
                    float4 c = tex2D(_MainTex, uv + dir * texel * radius);
                    // 与 Spine 的 RT 内容保持一致：先预乘 alpha 再取亮度
                    float3 pm = c.rgb * c.a;
                    float w = BrightWeight(pm, c.a) * levelWeight;
                    rgbAcc += pm * w;
                    wAcc += w;
                }
            }
'''.replace('\n', '\r\n')
assert s.count(old) == 1, s.count(old)
s = s.replace(old, new)

# ---------- 4) effect block: exact port of NeonGlowQuad ----------
old = '''                #ifdef _EFFECT_ON
                float2 texel = _MainTex_TexelSize.xy;
                float3 rgbAcc = 0; float wAcc = 0;
                AccumBloom(i.uv, texel, _BloomRadius * 0.35, rgbAcc, wAcc);
                AccumBloom(i.uv, texel, _BloomRadius * 1.00, rgbAcc, wAcc);
                AccumBloom(i.uv, texel, _BloomRadius * 2.60, rgbAcc, wAcc);
                float3 bloomColor = rgbAcc / max(wAcc, 1e-4);
                float bloomStrength = wAcc / 24.0;
                float pulse = 1.0 + sin(_Time.y * _PulseSpeed) * _PulseAmount;
                float3 bloomTerm = bloomColor * _BloomColor.rgb * _BloomIntensity * pulse;

                float gray = dot(col.rgb, float3(0.299, 0.587, 0.114));
                float3 tintedRGB = gray * _TintColor.rgb;
                float3 inner = lerp(col.rgb, tintedRGB, _Desaturate) * _InnerIntensity;

                col.rgb = inner * finalAlpha + bloomTerm * bloomStrength;
                finalAlpha = saturate(finalAlpha + saturate(bloomStrength));
                #endif
'''.replace('\n', '\r\n')
new = '''                #ifdef _EFFECT_ON
                float2 texel = _MainTex_TexelSize.xy;
                float3 rgbAcc = 0; float wAcc = 0;
                AccumBloom(i.uv, texel, _BloomRadius * 0.35, _BloomMip0, rgbAcc, wAcc);
                AccumBloom(i.uv, texel, _BloomRadius * 1.00, _BloomMip1, rgbAcc, wAcc);
                AccumBloom(i.uv, texel, _BloomRadius * 2.60, _BloomMip2, rgbAcc, wAcc);
                float3 bloomColor = rgbAcc / max(wAcc, 1e-4);
                float bloomStrength = wAcc / (_BloomMip0 + _BloomMip1 + _BloomMip2) / 8.0;
                float pulse = 1.0 + sin(_Time.y * _PulseSpeed) * _PulseAmount;
                float3 bloomTerm = bloomColor * _BloomColor.rgb * _BloomIntensity * pulse;

                float gray = dot(col.rgb, float3(0.299, 0.587, 0.114));
                float3 tintedRGB = gray * _TintColor.rgb;
                float3 inner = lerp(col.rgb, tintedRGB, _Desaturate) * _InnerIntensity;
                col.rgb = inner * finalAlpha + bloomTerm * bloomStrength;
                finalAlpha = saturate(finalAlpha + saturate(bloomStrength));
                #endif
'''.replace('\n', '\r\n')
assert s.count(old) == 1, s.count(old)
s = s.replace(old, new)

assert s != orig
open(p, 'wb').write(s.encode('gb18030'))
print('patched', p, 'lines', len(s.split('\n')))

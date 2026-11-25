Shader "Custom/sha_hunse_spine_style" {
    Properties {
        _MainTex ("Main Texture", 2D) = "white" {}
        _Color ("Color ", Color) = (1,1,1,1)
        _Fade ("Fade ", Range(0,1)) = 1.0

        Intensity ("Intensity", Range(0, 3)) = 1
        RedMult ("Red Multiply", Range(0, 2)) = 1
        GreenMult ("Green Multiply", Range(0, 2)) = 1
        BlueMult ("Blue Multiply", Range(0, 2)) = 1

        [Header(World Space Clip)]
        [Toggle] _EnableClip ("Enable Clip", Float) = 0
        _ClipBottomY ("xiabian_y", Float) = 0
        [Toggle] _ClipBelow ("is_xiabian", Float) = 1

        [Toggle] _IsEnable ("Is Enable", Float) = 1
        [Toggle] _IsWhite ("Is White", Float) = 0
        [Toggle] _isGray ("isgray", Float) = 0.0
        _GrayColor ("Tint", Color) = (0.82,0.41,0.82,1)
        _Grayscale ("Grayscale", Range(0, 1)) = 1.0
        GrayIntensity ("GrayIntensity", Range(0, 1)) = 1
        [Header(Advanced)]
        _RValue ("Red Weight", Range(0, 1)) = 0
        _GValue ("Green Weight", Range(0, 1)) = 0.2
        _BValue ("Blue Weight", Range(0, 1)) = 0.16

        // ===== 可选 NeonGlow（对应 Spine RT quad 的效果）=====
        [Header(Neon Glow (Spine RT style))]
        _EnableEffect ("Enable Neon Effect (0/1)", Float) = 0.0
        _TintColor ("Tint Color", Color) = (1.0, 0.2, 0.8, 1.0)
        _Desaturate ("Force Tint (0-1)", Range(0, 1)) = 1.0
        _InnerIntensity ("Inner Brightness", Range(0, 5)) = 1.5
        _BloomColor ("Bloom Color", Color) = (1.0, 0.1, 0.8, 1.0)
        _BloomThreshold ("Bloom Threshold", Range(0, 1)) = 0.1
        _BloomSoftness ("Threshold Softness", Range(0.01, 1.0)) = 0.3
        _BloomRadius ("Bloom Radius", Range(0, 30)) = 6.0
        _BloomMip0 ("Mip0 Weight (Near/Sharp)", Range(0, 2)) = 1.0
        _BloomMip1 ("Mip1 Weight (Mid)", Range(0, 2)) = 0.55
        _BloomMip2 ("Mip2 Weight (Far/Soft)", Range(0, 2)) = 0.3
        _BloomIntensity ("Bloom Intensity", Range(0, 10)) = 3.0
        _AlphaCutoff ("Alpha Cutoff (noise filter)", Range(0, 0.5)) = 0.08
        _PulseSpeed ("Pulse Speed", Range(0, 10)) = 3.0
        _PulseAmount ("Pulse Amount", Range(0, 1)) = 0.2
    }

    SubShader {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "PreviewType"="Plane" }
        Cull Off
        ZWrite Off
        // 与 Spine 相同的 PMA 混合
        Blend One OneMinusSrcAlpha

        Pass {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };
            struct v2f {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float3 worldPos : TEXCOORD1;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _MainTex_TexelSize;
            fixed4 _Color;
            float _Fade;

            float _EnableClip, _ClipBottomY, _ClipBelow;
            float _IsEnable, _IsWhite, _isGray;
            fixed4 _GrayColor;
            float _Grayscale, GrayIntensity;
            float _RValue, _GValue, _BValue;
            float Intensity, RedMult, GreenMult, BlueMult;

            float4 _TintColor;
            float _Desaturate, _InnerIntensity;
            float4 _BloomColor;
            float _BloomThreshold, _BloomSoftness, _BloomRadius, _BloomIntensity;
            float _BloomMip0, _BloomMip1, _BloomMip2;
            float _AlphaCutoff, _PulseSpeed, _PulseAmount;
            float _EnableEffect;

            v2f vert (appdata v) {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            float BrightWeight(float3 rgb, float a) {
                float lum = dot(rgb, float3(0.299, 0.587, 0.114));
                float coverageMask = smoothstep(_AlphaCutoff * 0.5, _AlphaCutoff * 2.0, a);
                return smoothstep(_BloomThreshold, _BloomThreshold + _BloomSoftness, lum) * coverageMask;
            }

            void AccumBloom(float2 uv, float2 texel, float radius, float levelWeight, inout float3 rgbAcc, inout float wAcc) {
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

            fixed4 frag (v2f i) : SV_Target {
                // ===== 世界坐标Y轴裁剪 =====
                if (_EnableClip > 0.5) {
                    if (_ClipBelow > 0.5) {
                        if (i.worldPos.y < _ClipBottomY) discard;
                    } else {
                        if (i.worldPos.y > _ClipBottomY) discard;
                    }
                }

                fixed4 col = tex2D(_MainTex, i.uv);

                // ===== 透明度：_Color.a 和 _Fade，RGB 与 A 必须同步乘 =====
                float fade = _Color.a * _Fade;
                // 普通(直通alpha)贴图 → 预乘
                col.rgb *= col.a;
                col.rgb *= _Color.rgb;
                float finalAlpha = col.a;

                if (_IsEnable > 0.5) {
                    if (_IsWhite < 0.5) {
                        if (_isGray > 0.5) {
                            float grayValue = dot(col.rgb, float3(_RValue, _GValue, _BValue)) * GrayIntensity;
                            float3 grayColor = _GrayColor.rgb * grayValue;
                            col.rgb = lerp(col.rgb, grayColor, _Grayscale);
                            col.rgb = min(col.rgb, finalAlpha);
                        }

                        float3 adjusted = col.rgb * float3(RedMult, GreenMult, BlueMult) * Intensity;
                        adjusted = min(adjusted, finalAlpha);
                        col.rgb = adjusted;
                    } else {
                        // 白色：PMA 下 rgb = alpha，才会跟着一起淡出
                        col.rgb = finalAlpha;
                        if (_isGray > 0.5) col.rgb *= _GrayColor.rgb;
                    }
                } else {
                    col.rgb = 0;
                    finalAlpha = 0;
                }

                // ===== 可选 NeonGlow 效果（与 Spine 的 RT quad 一致，用属性开关，支持 MaterialPropertyBlock）=====
                if (_EnableEffect > 0.5) {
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
                }

                // ===== 关键：fade 同时作用于 RGB 和 A =====
                col.rgb *= fade;
                finalAlpha *= fade;

                return fixed4(col.rgb, finalAlpha);
            }
            ENDCG
        }
    }
    FallBack "Unlit/Transparent"
}

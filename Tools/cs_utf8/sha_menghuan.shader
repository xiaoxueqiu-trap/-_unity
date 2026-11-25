Shader "Custom/NeonGlowQuad"
{
    Properties
    {
        [Toggle(_EFFECT_ON)] _EnableEffect ("Enable Neon Effect", Float) = 1.0

        _MainTex ("Render Texture (Spine)", 2D) = "white" {}

        [Header(Global Settings)]
        _Alpha ("Global Alpha", Range(0, 1)) = 1.0

        [Header(Color Settings)]
        _TintColor ("Tint Color", Color) = (1.0, 0.2, 0.8, 1.0)
        _Desaturate ("Force Pink (0-1)", Range(0, 1)) = 1.0
        _InnerIntensity ("Inner Brightness", Range(0, 5)) = 1.5

        [Header(Bloom Settings)]
        _BloomColor ("Bloom Color", Color) = (1.0, 0.1, 0.8, 1.0)
        _BloomThreshold ("Bloom Threshold", Range(0, 1)) = 0.1
        _BloomSoftness ("Threshold Softness", Range(0.01, 1.0)) = 0.3
        _BloomRadius ("Bloom Radius", Range(0, 30)) = 6.0
        _BloomMip0 ("Mip0 Weight (Near/Sharp)", Range(0, 2)) = 1.0
        _BloomMip1 ("Mip1 Weight (Mid)", Range(0, 2)) = 0.55
        _BloomMip2 ("Mip2 Weight (Far/Soft)", Range(0, 2)) = 0.3
        _BloomIntensity ("Bloom Intensity (HDR)", Range(0, 10)) = 3.0
        _AlphaCutoff ("Alpha Cutoff (noise filter)", Range(0, 0.5)) = 0.08

        [Header(Animation)]
        _PulseSpeed ("Pulse Speed", Range(0, 10)) = 3.0
        _PulseAmount ("Pulse Amount", Range(0, 1)) = 0.2
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature _EFFECT_ON
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _MainTex_TexelSize;

            float _Alpha;

            float4 _TintColor;
            float _Desaturate;
            float _InnerIntensity;

            float4 _BloomColor;
            float _BloomThreshold;
            float _BloomSoftness;
            float _BloomRadius;
            float _BloomMip0;
            float _BloomMip1;
            float _BloomMip2;
            float _BloomIntensity;
            float _AlphaCutoff;

            float _PulseSpeed;
            float _PulseAmount;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            float BrightWeight(float3 rgb, float a)
            {
                float lum = dot(rgb, float3(0.299, 0.587, 0.114));
                float coverageMask = smoothstep(_AlphaCutoff * 0.5, _AlphaCutoff * 2.0, a);
                return smoothstep(_BloomThreshold, _BloomThreshold + _BloomSoftness, lum) * coverageMask;
            }

            void AccumBloom(float2 uv, float2 texel, float radius, float levelWeight,
                            inout float3 rgbAcc, inout float wAcc)
            {
                [unroll]
                for (int t = 0; t < 8; t++)
                {
                    float ang = 0.7853982 * t;
                    float2 dir = float2(cos(ang), sin(ang));
                    float4 c = tex2D(_MainTex, uv + dir * texel * radius);

                    float w = BrightWeight(c.rgb, c.a) * levelWeight;
                    rgbAcc += c.rgb * w;
                    wAcc   += w;
                }
            }

            float4 frag (v2f i) : SV_Target
            {
                float4 centerCol = tex2D(_MainTex, i.uv);

                #ifdef _EFFECT_ON
                float2 texel = _MainTex_TexelSize.xy;

                float3 rgbAcc = 0;
                float  wAcc   = 0;

                AccumBloom(i.uv, texel, _BloomRadius * 0.35, _BloomMip0, rgbAcc, wAcc);
                AccumBloom(i.uv, texel, _BloomRadius * 1.00, _BloomMip1, rgbAcc, wAcc);
                AccumBloom(i.uv, texel, _BloomRadius * 2.60, _BloomMip2, rgbAcc, wAcc);

                float3 bloomColor    = rgbAcc / max(wAcc, 1e-4);
                float  bloomStrength = wAcc / (_BloomMip0 + _BloomMip1 + _BloomMip2) / 8.0;

                float pulse = 1.0 + sin(_Time.y * _PulseSpeed) * _PulseAmount;
                float3 bloomTerm = bloomColor * _BloomColor.rgb * _BloomIntensity * pulse;

                float gray = dot(centerCol.rgb, float3(0.299, 0.587, 0.114));
                float3 tintedRGB = gray * _TintColor.rgb;
                float3 finalInnerRGB = lerp(centerCol.rgb, tintedRGB, _Desaturate);
                finalInnerRGB *= _InnerIntensity;

                float3 finalRGB = finalInnerRGB * centerCol.a + bloomTerm * bloomStrength;
                float bloomCoverage = saturate(bloomStrength);
                float finalAlpha = saturate(centerCol.a + bloomCoverage);

                finalRGB  *= _Alpha;
                finalAlpha *= _Alpha;

                return float4(finalRGB, finalAlpha);
                #else
                // 关闭效果：原图，仅乘全局透明度
                float4 outCol = centerCol;
                outCol.rgb *= _Alpha;
                outCol.a *= _Alpha;
                return outCol;
                #endif
            }
            ENDCG
        }
    }
    FallBack "Unlit/Transparent"
}


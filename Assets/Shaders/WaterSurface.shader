Shader "Custom/2D/WaterSurface"
{
    Properties
    {
        [MainTexture] _MainTex ("水面纹理", 2D) = "white" {}
        [MainColor]   _BaseColor ("整体色调", Color) = (1,1,1,1)
        _WaterColor        ("水体颜色", Color) = (0.2, 0.55, 0.85, 1)
        _WaterColorStrength("水色混合强度", Range(0,1)) = 0.3

        [Header(Distortion)]
        _DistortTex      ("扰动图 dudv/噪声 (可留空)", 2D) = "gray" {}
        _DistortStrength ("扭曲强度", Range(0, 0.15)) = 0.03
        _DistortTiling   ("扰动密度", Float) = 3.0
        _DistortTexWeight("扰动图权重 (0=纯程序噪声)", Range(0,1)) = 0.0
        _ScrollA         ("A层滚动 XY", Vector) = (0.03, 0.02, 0, 0)
        _ScrollB         ("B层滚动 XY", Vector) = (-0.025, 0.03, 0, 0)

        [Header(Edge)]
        _EdgeAlphaRemap ("边缘 Alpha 重映射 (0=不处理)", Range(0,1)) = 0.0

        [Header(Caustics Highlight)]
        [Toggle(_CAUSTIC_ON)] _CausticEnabled ("启用波光", Float) = 1
        _CausticScale     ("波光密度", Float) = 8.0
        _CausticSpeed     ("波光速度", Float) = 0.6
        _CausticIntensity ("波光强度", Range(0, 1)) = 0.25
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline"  = "UniversalPipeline"
            "RenderType"      = "Transparent"
            "Queue"           = "Transparent"
            "IgnoreProjector" = "True"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Name "WaterSurface"
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            // 波光开关关键字
            #pragma shader_feature_local _CAUSTIC_ON

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
                float4 color      : COLOR;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv          : TEXCOORD0;
                float4 color       : COLOR;
            };

            TEXTURE2D(_MainTex);     SAMPLER(sampler_MainTex);
            TEXTURE2D(_DistortTex);  SAMPLER(sampler_DistortTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half4  _BaseColor;
                half4  _WaterColor;
                half   _WaterColorStrength;
                float  _DistortStrength;
                float  _DistortTiling;
                half   _DistortTexWeight;
                float4 _ScrollA;
                float4 _ScrollB;
                half   _EdgeAlphaRemap;
                float  _CausticEnabled;
                float  _CausticScale;
                float  _CausticSpeed;
                half   _CausticIntensity;
            CBUFFER_END

            float hash21(float2 p)
            {
                p = frac(p * float2(123.34, 345.45));
                p += dot(p, p + 34.345);
                return frac(p.x * p.y);
            }

            float vnoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = hash21(i);
                float b = hash21(i + float2(1, 0));
                float c = hash21(i + float2(0, 1));
                float d = hash21(i + float2(1, 1));
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            float fbm2(float2 p)
            {
                return vnoise(p) * 0.65 + vnoise(p * 2.13 + 7.3) * 0.35;
            }

            float2 FlowDistort(float2 baseUV, float t)
            {
                float2 uvA = baseUV * _DistortTiling + _ScrollA.xy * t;
                float2 uvB = baseUV * _DistortTiling + _ScrollB.xy * t;

                float2 proc;
                proc.x = fbm2(uvA)        - 0.5;
                proc.y = fbm2(uvB + 4.7)  - 0.5;

                float2 tA  = SAMPLE_TEXTURE2D(_DistortTex, sampler_DistortTex, uvA).rg - 0.5;
                float2 tB  = SAMPLE_TEXTURE2D(_DistortTex, sampler_DistortTex, uvB).rg - 0.5;
                float2 tex = tA + tB;

                return lerp(proc, tex, _DistortTexWeight);
            }

            Varyings vert (Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv    = TRANSFORM_TEX(IN.uv, _MainTex);
                OUT.color = IN.color;
                return OUT;
            }

            half4 frag (Varyings IN) : SV_Target
            {
                float  t       = _Time.y;
                float2 distort = FlowDistort(IN.uv, t) * _DistortStrength;
                float2 uv      = IN.uv + distort;

                // 颜色：扭曲 UV
                half4 colDistort = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);

                // Alpha：原始 UV
                half alphaMask = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv).a;

                if (_EdgeAlphaRemap > 0.0)
                {
                    half threshold = 0.5 * _EdgeAlphaRemap;
                    alphaMask = saturate((alphaMask - threshold) / max(0.0001, 1.0 - threshold));
                }

                half4 col = colDistort;
                col.a     = alphaMask;
                col      *= _BaseColor * IN.color;

                col.rgb = lerp(col.rgb, col.rgb * _WaterColor.rgb, _WaterColorStrength);

                // 波光：由开关控制
                #ifdef _CAUSTIC_ON
                    float ct = t * _CausticSpeed;
                    float caustic = sin(uv.x * _CausticScale + ct)
                                  * sin(uv.y * _CausticScale - ct * 1.3);
                    caustic = pow(saturate(caustic), 3.0) * _CausticIntensity;
                    col.rgb += caustic * col.a;
                #endif

                return col;
            }
            ENDHLSL
        }
    }
}

Shader "Custom/UIGlow"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        
        [HDR] _GlowColor ("Glow Color (HDR)", Color) = (0, 1, 2, 1) // 外部光晕颜色
        _CoreWidth ("Core Width (0-1)", Range(0.0, 1.0)) = 0.6
        _GlowPower ("Glow Softness", Range(1.0, 10.0)) = 3.0

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }

        Stencil { Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask] }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha One // 叠加模式

        Pass
        {
            Name "Default"
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS   : POSITION;
                float4 color        : COLOR;
                float2 uv           : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS   : SV_POSITION;
                float4 color        : COLOR;
                float2 uv           : TEXCOORD0;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _Color;
                float4 _GlowColor;
                float _CoreWidth;
                float _GlowPower;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                output.color = input.color * _Color; // 这里的 input.color 就是 C# 里设置的 Image.color
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 center = float2(0.5, 0.5);
                float2 distVec = abs(input.uv - center) * 2.0; 
                float dist = max(distVec.x, distVec.y);

                // 核心层（实心区域）
                float core = 1.0 - smoothstep(_CoreWidth - 0.1, _CoreWidth, dist);
                // 光晕层（边缘羽化）
                float glow = 1.0 - smoothstep(_CoreWidth, 1.0, dist);
                glow = pow(glow, _GlowPower);

                // 最终颜色 = 本体颜色(core) + 外部HDR光晕(glow)
                half4 coreColor = input.color; 
                half4 glowColor = _GlowColor;

                half4 finalColor = coreColor * core + glowColor * glow;
                
                // 保证透明度正确，防止边缘发黑
                finalColor.a = max(core * input.color.a, glow * _GlowColor.a);

                return finalColor;
            }
            ENDHLSL
        }
    }
}
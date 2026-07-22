Shader "Custom/MaskShader_TripleMask"
{
    Properties
    {
        _MainTex ("Main Texture (RGB)", 2D) = "white" {}
        _MainTexSize ("Main Texture Size (Width, Height)", Vector) = (721, 162, 0, 0)
        
        _MaskTexA ("Mask A (Movable, B/W)", 2D) = "white" {}
        _MaskSizeA ("Mask A Size (Width, Height)", Vector) = (256, 256, 0, 0)
        _OffsetA ("Mask A Offset (X,Y)", Vector) = (0, 0, 0, 0)
        _ScrollSpeedA ("Mask A Scroll Speed (X,Y)", Vector) = (0, 0, 0, 0)
        
        _MaskTexB ("Mask B (Fixed, 1:1)", 2D) = "white" {}
        
        _MaskTexC ("Mask C (Movable, B/W)", 2D) = "white" {}
        _MaskSizeC ("Mask C Size (Width, Height)", Vector) = (256, 256, 0, 0)
        _OffsetC ("Mask C Offset (X,Y)", Vector) = (0, 0, 0, 0)
        _ScrollSpeedC ("Mask C Scroll Speed (X,Y)", Vector) = (0, 0, 0, 0)
        
        _BlendMode ("Blend Mode", Float) = 0
        _Strength ("Display Strength", Range(0, 1)) = 1.0
        [Toggle]_InvertMask ("Invert Final Mask", Float) = 0
    }
    
    SubShader
    {
        Tags { 
            "Queue" = "Transparent" 
            "RenderType" = "Transparent" 
        }
        
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _INVERTMASK_ON
            #pragma multi_compile _ _BLENDMODE_MULTIPLY _BLENDMODE_ADD _BLENDMODE_MAX _BLENDMODE_MIN
            
            #include "UnityCG.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };
            
            struct v2f
            {
                float2 uv : TEXCOORD0;
                float2 maskUV_A : TEXCOORD1;
                float2 maskUV_B : TEXCOORD2;
                float2 maskUV_C : TEXCOORD3;
                float4 vertex : SV_POSITION;
            };
            
            sampler2D _MainTex;
            sampler2D _MaskTexA;
            sampler2D _MaskTexB;
            sampler2D _MaskTexC;
            float4 _MainTex_ST;
            
            float4 _MainTexSize;
            
            float4 _MaskSizeA;
            float4 _OffsetA;
            float2 _ScrollSpeedA;
            
            float4 _MaskSizeC;
            float4 _OffsetC;
            float2 _ScrollSpeedC;
            
            float _Strength;
            float _BlendMode;
            
            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                
                // Main texture UV
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                
                // Mask A UV: frac( UV ¡Á (MainTexSize / MaskSizeA) )
                float2 scaleA = _MainTexSize.xy / _MaskSizeA.xy;
                float2 maskUV_A = v.uv * scaleA;
                float2 scrollOffsetA = _ScrollSpeedA * _Time.y;
                maskUV_A = maskUV_A + _OffsetA.xy + scrollOffsetA;
                o.maskUV_A = maskUV_A;
                
                // Mask B: 1:1 with main texture
                o.maskUV_B = v.uv;
                
                // Mask C UV: frac( UV ¡Á (MainTexSize / MaskSizeC) )
                float2 scaleC = _MainTexSize.xy / _MaskSizeC.xy;
                float2 maskUV_C = v.uv * scaleC;
                float2 scrollOffsetC = _ScrollSpeedC * _Time.y;
                maskUV_C = maskUV_C + _OffsetC.xy + scrollOffsetC;
                o.maskUV_C = maskUV_C;
                
                return o;
            }
            
            float BlendMasks(float maskA, float maskB, float maskC)
            {
                // First blend A and B
                float ab = 0;
                #ifdef _BLENDMODE_MULTIPLY
                    ab = maskA * maskB;
                #elif defined(_BLENDMODE_ADD)
                    ab = min(1.0, maskA + maskB);
                #elif defined(_BLENDMODE_MAX)
                    ab = max(maskA, maskB);
                #elif defined(_BLENDMODE_MIN)
                    ab = min(maskA, maskB);
                #else
                    ab = maskA * maskB;
                #endif
                
                // Then blend with C using the same mode
                float result = 0;
                #ifdef _BLENDMODE_MULTIPLY
                    result = ab * maskC;
                #elif defined(_BLENDMODE_ADD)
                    result = min(1.0, ab + maskC);
                #elif defined(_BLENDMODE_MAX)
                    result = max(ab, maskC);
                #elif defined(_BLENDMODE_MIN)
                    result = min(ab, maskC);
                #else
                    result = ab * maskC;
                #endif
                
                return result;
            }
            
            fixed4 frag (v2f i) : SV_Target
            {
                // Sample main texture
                fixed4 col = tex2D(_MainTex, i.uv);
                
                // Sample Mask A
                float maskValueA = tex2D(_MaskTexA, i.maskUV_A).r;
                
                // Sample Mask B (1:1 with main texture)
                float maskValueB = 0;
                if (i.maskUV_B.x >= 0 && i.maskUV_B.x <= 1 && i.maskUV_B.y >= 0 && i.maskUV_B.y <= 1)
                {
                    maskValueB = tex2D(_MaskTexB, i.maskUV_B).r;
                }
                
                // Sample Mask C
                float maskValueC = tex2D(_MaskTexC, i.maskUV_C).r;
                
                // Blend all three masks
                float blendedMask = BlendMasks(maskValueA, maskValueB, maskValueC);
                
                #ifdef _INVERTMASK_ON
                    blendedMask = 1 - blendedMask;
                #endif
                
                col.a = blendedMask * _Strength;
                
                return col;
            }
            ENDCG
        }
    }
    
    Fallback "Transparent/VertexLit"
}
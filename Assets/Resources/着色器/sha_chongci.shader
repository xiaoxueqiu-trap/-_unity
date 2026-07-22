Shader "Custom/HorizontalBlurSprite_Gaussian"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        _BlurAmount ("Blur Amount", Range(0, 10)) = 3
        _BlurStrength ("Blur Strength", Range(0, 1)) = 1.0
    }
    
    SubShader
    {
        Tags 
        { 
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
        }

        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _Color;
            float _BlurAmount;
            float _BlurStrength;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = TransformObjectToHClip(v.vertex.xyz);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color * _Color;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                // 获取纹理大小
                float2 texelSize = 1.0 / _ScreenParams.xy;
                
                // 计算高斯模糊的权重和偏移
                float offset = texelSize.x * _BlurAmount;
                
                // 获取原始颜色
                float4 original = tex2D(_MainTex, i.uv);
                
                // 如果模糊强度为0，直接返回原始颜色
                if (_BlurStrength < 0.01)
                {
                    return original * i.color;
                }
                
                // 水平方向9次采样（更高质量的模糊）
                float4 color = 0;
                
                // 高斯权重（归一化后的）
                // 使用高斯分布: exp(-x^2/(2*sigma^2))
                float weights[9] = {
                    0.05, 0.08, 0.12, 0.15, 0.20, 0.15, 0.12, 0.08, 0.05
                };
                
                // 计算权重总和
                float weightSum = 0;
                for (int w = 0; w < 9; w++)
                {
                    weightSum += weights[w];
                }
                
                // 采样并加权
                for (int s = -4; s <= 4; s++)
                {
                    float2 sampleUV = i.uv;
                    sampleUV.x += s * offset;
                    
                    // 边界检查
                    sampleUV.x = clamp(sampleUV.x, 0.001, 0.999);
                    
                    float4 sampleColor = tex2D(_MainTex, sampleUV);
                    color += sampleColor * weights[s + 4];
                }
                
                // 归一化
                color /= weightSum;
                
                // 根据模糊强度混合
                float4 finalColor = lerp(original, color, _BlurStrength);
                
                // 应用颜色
                finalColor *= i.color;
                
                return finalColor;
            }
            ENDHLSL
        }
    }
    
    Fallback "Sprites/Default"
}
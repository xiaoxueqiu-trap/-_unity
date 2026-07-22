Shader "Custom/RadialBlurURP"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _BlurCenter ("Blur Center", Vector) = (0.5, 0.5, 0, 0)
        _BlurStrength ("Blur Strength", Float) = 0.05
        _BlurWidth ("Blur Width", Float) = 1.0
        _SampleCount ("Sample Count", Range(4, 16)) = 8
        _BlurRadius ("Blur Radius", Range(0, 0.5)) = 0.1
        _BlurFeather ("Blur Feather", Range(0, 0.2)) = 0.05
        _MaxBlurDistance ("Max Blur Distance", Range(0.1, 1)) = 0.5
    }
    
    SubShader
    {
        Tags 
        { 
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
        }
        
        Pass
        {
            Cull Off
            ZWrite Off
            ZTest Always
            
            HLSLPROGRAM
            
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            // 纹理声明
            sampler2D _MainTex;
            
            // 变量声明
            float4 _BlurCenter;
            float _BlurStrength;
            float _BlurWidth;
            float _SampleCount;
            float _BlurRadius;
            float _BlurFeather;
            float _MaxBlurDistance;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = TransformObjectToHClip(v.vertex.xyz);
                o.uv = v.uv;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;
                float2 center = saturate(_BlurCenter.xy);
                
                // 计算从中心到当前像素的距离
                float2 dir = uv - center;
                float distFromCenter = length(dir);
                
                // 计算到圆边缘的距离
                // 如果点在圆内，distFromEdge = 半径 - 距离（负值表示在圆内）
                // 如果点在圆外，distFromEdge = 距离 - 半径（正值表示在圆外）
                float distFromEdge = distFromCenter - _BlurRadius;
                
                // 计算模糊强度因子 - 基于到边缘的距离
                float blurFactor = 0;
                
                // 如果点在圆内或刚好在边缘上
                if (distFromEdge <= 0)
                {
                    // 圆内区域完全不模糊
                    return tex2D(_MainTex, uv);
                }
                // 如果在羽化区域内
                else if (distFromEdge < _BlurFeather)
                {
                    // 从边缘开始渐变模糊
                    blurFactor = distFromEdge / _BlurFeather;
                }
                // 完全在羽化区域外
                else
                {
                    // 计算超出羽化区域的距离比例
                    float extraDist = distFromEdge - _BlurFeather;
                    float maxExtraDist = _MaxBlurDistance - _BlurRadius - _BlurFeather;
                    
                    if (maxExtraDist > 0)
                    {
                        // 超出羽化区域越远，模糊强度越大，但不超过1
                        blurFactor = 1.0 + extraDist / maxExtraDist;
                        blurFactor = min(blurFactor, 2.0); // 限制最大模糊因子
                    }
                    else
                    {
                        blurFactor = 1.0;
                    }
                }
                
                // 归一化方向
                dir = normalize(dir);
                
                // 计算基础模糊强度 - 基于到边缘的距离而不是到中心的距离
                float baseBlurAmount = distFromEdge * _BlurStrength * _BlurWidth;
                baseBlurAmount = min(baseBlurAmount, 0.5);
                
                // 根据模糊因子调整模糊强度
                float blurAmount = baseBlurAmount * blurFactor;
                
                // 如果模糊强度太小，直接返回原图
                if (blurAmount < 0.001)
                {
                    return tex2D(_MainTex, uv);
                }
                
                // 获取采样次数
                int sampleCount = clamp((int)_SampleCount, 4, 16);
                
                float4 blurredColor = 0;
                float totalWeight = 0;
                
                // 径向模糊采样
                for (int s = 0; s < sampleCount; s++)
                {
                    float t = (float)s / (float)(sampleCount - 1);
                    
                    // 模糊方向：从边缘向外扩散的效果
                    // 对于圆外的点，我们沿径向向外采样，产生向外扩散的模糊效果
                    float offset = t * blurAmount;
                    float2 sampleUV = uv + dir * offset; // 注意这里是+号，向外采样
                    
                    sampleUV = clamp(sampleUV, 0.0, 1.0);
                    
                    float weight = 1.0 - t * 0.5;
                    blurredColor += tex2D(_MainTex, sampleUV) * weight;
                    totalWeight += weight;
                }
                
                // 获取原始颜色
                float4 originalColor = tex2D(_MainTex, uv);
                
                // 根据blurFactor混合
                if (blurFactor >= 2.0)
                {
                    return blurredColor / totalWeight;
                }
                else if (blurFactor <= 1.0)
                {
                    float4 finalBlurColor = blurredColor / totalWeight;
                    return lerp(originalColor, finalBlurColor, blurFactor);
                }
                else
                {
                    // blurFactor在1-2之间时，增加模糊强度
                    float4 finalBlurColor = blurredColor / totalWeight;
                    float extraBlur = blurFactor - 1.0;
                    
                    // 额外混合一次更强的模糊
                    float4 extraBlurColor = 0;
                    for (int s = 0; s < sampleCount; s++)
                    {
                        float t = (float)s / (float)(sampleCount - 1);
                        float offset = t * blurAmount * 1.5; // 更大的采样步长
                        float2 sampleUV = uv + dir * offset;
                        sampleUV = clamp(sampleUV, 0.0, 1.0);
                        extraBlurColor += tex2D(_MainTex, sampleUV);
                    }
                    extraBlurColor /= sampleCount;
                    
                    return lerp(finalBlurColor, extraBlurColor, extraBlur);
                }
            }
            
            ENDHLSL
        }
    }
    
    Fallback Off
}
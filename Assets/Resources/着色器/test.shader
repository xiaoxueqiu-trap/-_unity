Shader "Custom/test"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _RegionCenter ("Region Center", Vector) = (0.5, 0.5, 0, 0)
        _RegionSize ("Region Size", Vector) = (0.3, 0.3, 0, 0)
        _RegionFeather ("Region Feather", Range(0, 0.5)) = 0.1
        
        // 只在区域内应用的参数
        [Header(Region Settings)]
        _InRegionIntensity ("Intensity", Range(0, 3)) = 1.0
        _InRegionRedAdd ("Red Add", Range(-1, 1)) = 0
        _InRegionGreenAdd ("Green Add", Range(-1, 1)) = 0
        _InRegionBlueAdd ("Blue Add", Range(-1, 1)) = 0
        _InRegionRedMult ("Red Multiply", Range(0, 2)) = 1
        _InRegionGreenMult ("Green Multiply", Range(0, 2)) = 1
        _InRegionBlueMult ("Blue Multiply", Range(0, 2)) = 1
        
        [Toggle]_UseCircleRegion ("Use Circle Region", Float) = 0
        _CircleRadius ("Circle Radius", Range(0, 1)) = 0.3
    }
    
    SubShader
    {
        Tags { 
            "RenderType"="Transparent" 
            "Queue"="Transparent"
        }
        
        Blend SrcAlpha OneMinusSrcAlpha
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float2 _RegionCenter;
            float2 _RegionSize;
            float _RegionFeather;
            
            float _InRegionIntensity;
            float _InRegionRedAdd;
            float _InRegionGreenAdd;
            float _InRegionBlueAdd;
            float _InRegionRedMult;
            float _InRegionGreenMult;
            float _InRegionBlueMult;
            
            float _UseCircleRegion;
            float _CircleRadius;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // 获取原始颜色并乘以顶点颜色(Spine动画需要)
                fixed4 col = tex2D(_MainTex, i.uv) * i.color;
                
                // 检查是否在区域内
                float regionBlend = 0.0;
                
                if (_UseCircleRegion > 0.5)
                {
                    // 圆形区域
                    float dist = distance(i.uv, _RegionCenter);
                    float radiusWithFeather = _CircleRadius + _RegionFeather * 0.5;
                    
                    if (dist <= _CircleRadius)
                    {
                        regionBlend = 1.0;
                    }
                    else if (dist <= radiusWithFeather)
                    {
                        // 羽化边缘
                        regionBlend = 1.0 - (dist - _CircleRadius) / (_RegionFeather * 0.5);
                    }
                }
                else
                {
                    // 矩形区域
                    float2 halfSize = _RegionSize * 0.5;
                    float2 minBounds = _RegionCenter - halfSize;
                    float2 maxBounds = _RegionCenter + halfSize;
                    
                    if (i.uv.x >= minBounds.x && i.uv.x <= maxBounds.x &&
                        i.uv.y >= minBounds.y && i.uv.y <= maxBounds.y)
                    {
                        regionBlend = 1.0;
                    }
                    else if (_RegionFeather > 0)
                    {
                        // 计算到边界的距离
                        float2 edgeDist = float2(
                            min(i.uv.x - minBounds.x, maxBounds.x - i.uv.x),
                            min(i.uv.y - minBounds.y, maxBounds.y - i.uv.y)
                        );
                        // 如果在外围羽化区域内
                        if (edgeDist.x > -_RegionFeather && edgeDist.x < 0 ||
                            edgeDist.y > -_RegionFeather && edgeDist.y < 0)
                        {
                            float minDist = min(edgeDist.x, edgeDist.y);
                            regionBlend = saturate(1.0 + minDist / _RegionFeather);
                        }
                    }
                }
                
                // 如果在区域内，应用颜色调整
                if (regionBlend > 0)
                {
                    // 应用加法调整
                    col.r += _InRegionRedAdd * regionBlend;
                    col.g += _InRegionGreenAdd * regionBlend;
                    col.b += _InRegionBlueAdd * regionBlend;
                    
                    // 应用乘法调整
                    col.r *= lerp(1.0, _InRegionRedMult, regionBlend);
                    col.g *= lerp(1.0, _InRegionGreenMult, regionBlend);
                    col.b *= lerp(1.0, _InRegionBlueMult, regionBlend);
                    
                    // 应用强度调整
                    col.rgb = saturate(col.rgb * lerp(1.0, _InRegionIntensity, regionBlend));
                }
                
                return col;
            }
            ENDCG
        }
    }
}
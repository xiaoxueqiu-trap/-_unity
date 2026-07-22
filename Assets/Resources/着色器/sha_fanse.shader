Shader "Custom/sha_fanse"
{
    Properties
    {
        _MainTex("Mask Texture (Alpha)", 2D) = "white" {}
        _Color("Invert Color", Color) = (1,1,1,1)
        _AlphaThreshold("Alpha Threshold", Range(0, 1)) = 0.01
    }
    SubShader
    {
        Tags { "Queue"="Transparent+100" "RenderType"="Transparent" "IgnoreProjector"="True" }

        Pass
        {
            Fog { Mode Off }
            ZWrite Off
            ZTest Always
            Cull Off
            
            // 使用 Alpha 测试：Alpha <= 0 的部分直接丢弃
            AlphaTest Greater [_AlphaThreshold]
            
            // 混合模式：只在 Alpha > 0 的区域进行反色
            Blend OneMinusDstColor Zero

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _AlphaThreshold;

            v2f vert (appdata v) {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target {
                // 采样遮罩纹理
                fixed4 mask = tex2D(_MainTex, i.uv);
                
                // Alpha 测试：如果 Alpha <= 阈值，直接丢弃像素
                // 注意：AlphaTest 指令在 fragment shader 中通过 clip() 实现
                clip(mask.a - _AlphaThreshold);
                
                // 返回颜色（Alpha 通道会被忽略，因为混合模式只使用 RGB）
                return _Color;
            }
            ENDCG
        }
    }
}
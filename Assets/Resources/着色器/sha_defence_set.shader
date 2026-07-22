Shader "Custom/sha_defence_set"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        Defence_Intensity ("Defence_Intensity", Range(0, 3)) = 1.0
        Defence_RedAdd ("Defence_Red Add", Range(-1, 1)) = 0
        Defence_GreenAdd ("Defence_Green Add", Range(-1, 1)) = 0
        Defence_BlueAdd ("Defence_Blue Add", Range(-1, 1)) = 0
        Defence_RedMult ("Defence_Red Multiply", Range(0, 2)) = 1
        Defence_GreenMult ("Defence_Green Multiply", Range(0, 2)) = 1
        Defence_BlueMult ("Defence_Blue Multiply", Range(0, 2)) = 1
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
            float Defence_Intensity;
            float Defence_RedAdd;
            float Defence_GreenAdd;
            float Defence_BlueAdd;
            float Defence_RedMult;
            float Defence_GreenMult;
            float Defence_BlueMult;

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
                
                // 对每个通道进行加减和乘法操作
                float r = saturate(col.r * Defence_RedMult + Defence_RedAdd);
                float g = saturate(col.g * Defence_GreenMult + Defence_GreenAdd);
                float b = saturate(col.b * Defence_BlueMult + Defence_BlueAdd);
                col.rgb = float3(r,g,b);
                
                // 只对RGB通道进行增强，保持Alpha通道不变
                col.rgb = saturate(col.rgb * Defence_Intensity);
                
                return col;
            }
            ENDCG
        }
    }
}
Shader "Custom/SpriteClipWorldPos"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        
        // 世界空间中的左右边界（单位：米）
        _WorldLeft ("World Left Bound", Float) = -2.0
        _WorldRight ("World Right Bound", Float) = 2.0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
        CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float2 texcoord : TEXCOORD0;
                float4 color    : COLOR;
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                float2 texcoord : TEXCOORD0;
                float4 color    : COLOR;
                float3 worldPos : TEXCOORD1;  // 传递世界坐标
            };

            sampler2D _MainTex;
            float4 _Color;
            float _WorldLeft;
            float _WorldRight;

            v2f vert(appdata_t IN)
            {
                v2f OUT;
                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                OUT.texcoord = IN.texcoord;
                OUT.color = IN.color * _Color;
                
                // 计算世界坐标
                OUT.worldPos = mul(unity_ObjectToWorld, IN.vertex).xyz;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                // 获取像素在世界空间中的X坐标
                float worldX = IN.worldPos.x;

                // 根据世界坐标裁剪
                clip(worldX - _WorldLeft);   // 大于左边界保留
                clip(_WorldRight - worldX);  // 小于右边界保留

                fixed4 c = tex2D(_MainTex, IN.texcoord) * IN.color;
                c.rgb *= c.a;
                return c;
            }
        ENDCG
        }
    }
}

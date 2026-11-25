Shader "Custom/SpriteColorFade"
{
    Properties
    {
         [NoScaleOffset] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _ColorA ("Color A", Color) = (1,0,0,1)
        _ColorB ("Color B", Color) = (1,1,0,1)
        _Progress ("Progress", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent"
               "IgnoreProjector"="True" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
        Cull Off Lighting Off ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
        CGPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #include "UnityCG.cginc"

        struct appdata { float4 vertex : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
        struct v2f     { float4 pos : SV_POSITION; fixed4 color : COLOR; float2 uv : TEXCOORD0; };

        sampler2D _MainTex;
        fixed4 _Color;
        fixed4 _ColorA;
        fixed4 _ColorB;
        float _Progress;

        v2f vert (appdata v)
        {
            v2f o;
            o.pos = UnityObjectToClipPos(v.vertex);
            o.uv = v.uv;
            o.color = v.color * _Color;
            return o;
        }

        fixed4 frag (v2f i) : SV_Target
        {
            fixed4 c = tex2D(_MainTex, i.uv) * i.color;

            // 用原图的最亮通道作为亮度系数（纯色图标 = 1，暗部 < 1）
            float v = max(max(c.r, c.g), c.b);

            // A → B 直接 RGB 插值，中间只会出现两者混合色
            float3 target = lerp(_ColorA.rgb, _ColorB.rgb, _Progress);

            return fixed4(target * v, c.a);
        }
        ENDCG
        }
    }
}
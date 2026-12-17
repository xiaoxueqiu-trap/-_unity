Shader "Custom/sha_edge_fade"
{
    Properties
    {
        _MainTex ("Main Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)

        _LeftHide ("Left Hide", Range(0, 0.5)) = 0
        _LeftFade ("Left Fade", Range(0, 0.5)) = 0.15
        _RightHide ("Right Hide", Range(0, 0.5)) = 0
        _RightFade ("Right Fade", Range(0, 0.5)) = 0.15
        _FadePower ("Fade Power", Range(0.2, 4)) = 1
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "PreviewType"="Plane" "IgnoreProjector"="True" "CanUseSpriteAtlas"="True" }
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

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _LeftHide;
            float _LeftFade;
            float _RightHide;
            float _RightFade;
            float _FadePower;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv) * i.color * _Color;

                // 直通 alpha 贴图 -> 预乘（和 sha_hunse 一致的混合约定）
                col.rgb *= col.a;

                // 左右两边：先隐藏 _LeftHide/_RightHide 距离，再在后面的 _LeftFade/_RightFade 距离里淡化
                float u = i.uv.x;
                float lh = clamp(_LeftHide, 0.0, 0.5);
                float lf = max(_LeftFade, 0.0001);
                float rh = clamp(_RightHide, 0.0, 0.5);
                float rf = max(_RightFade, 0.0001);

                // 左边：u < lh 完全透明，lh ~ lh+lf 之间淡入
                float leftMask = smoothstep(lh, lh + lf, u);
                // 右边：u > 1-rh 完全透明，1-rh-rf ~ 1-rh 之间淡出
                float rightMask = 1.0 - smoothstep(1.0 - rh - rf, 1.0 - rh, u);
                float mask = saturate(leftMask * rightMask);
                mask = pow(mask, _FadePower);

                col.a *= mask;
                col.rgb *= mask;
                return col;
            }
            ENDCG
        }
    }
    FallBack "Sprites/Default"
}

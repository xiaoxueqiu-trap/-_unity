Shader "Custom/FogTileRandom"
{
    Properties
    {
        _MainTex ("MainTex", 2D) = "white" {}
        _Color ("Color", Color) = (0,0,0,0.8)
        _TileColumns ("TileColumns", float) = 9
        _TileRows ("TileRows", float) = 1
        _TileWidth ("TileWidth", float) = 0.111
        _TileHeight ("TileHeight", float) = 1.0
        _PaddingLeft ("PaddingLeft", float) = 0.0
        _PaddingTop ("PaddingTop", float) = 0.0
        _SpacingX ("SpacingX", float) = 0.0
        _SpacingY ("SpacingY", float) = 0.0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _TileColumns;
            float _TileRows;
            float _TileWidth;
            float _TileHeight;
            float _PaddingLeft;
            float _PaddingTop;
            float _SpacingX;
            float _SpacingY;

            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(float, _Alpha)
                UNITY_DEFINE_INSTANCED_PROP(float, _TileIndex)
            UNITY_INSTANCING_BUFFER_END(Props)

            v2f vert (appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                
                float alpha = UNITY_ACCESS_INSTANCED_PROP(Props, _Alpha);
                float tileIndex = UNITY_ACCESS_INSTANCED_PROP(Props, _TileIndex);
                
                float colIndex = fmod(tileIndex, _TileColumns);
                float rowIndex = floor(tileIndex / _TileColumns);
                
                float startX = _PaddingLeft + colIndex * (_TileWidth + _SpacingX);
                float startY = _PaddingTop + rowIndex * (_TileHeight + _SpacingY);
                
                float2 tileUV;
                tileUV.x = startX + i.uv.x * _TileWidth;
                tileUV.y = startY + i.uv.y * _TileHeight;
                
                fixed4 col = tex2D(_MainTex, tileUV) * _Color;
                col.a = col.a * alpha;
                return col;
            }
            ENDCG
        }
    }
}
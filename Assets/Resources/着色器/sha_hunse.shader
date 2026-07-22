Shader "Custom/sha_hunse"
{
    Properties
    {
        _MainTex ("Main Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)

        Intensity ("Intensity", Range(0, 3)) = 1
        RedMult ("Red Multiply", Range(0, 2)) = 1
        GreenMult ("Green Multiply", Range(0, 2)) = 1
        BlueMult ("Blue Multiply", Range(0, 2)) = 1
        
        // ÊÀ½ç×ø±ê²Ã¼ô
        [Header(World Space Clip)]
        [Toggle] _EnableClip ("Enable Clip", Float) = 0
        _ClipBottomY ("xiabian_y", Float) = 0
        [Toggle] _ClipBelow ("is_xiabian", Float) = 1
        
        [Toggle] _IsEnable ("Is Enable", Float) = 1
        [Toggle] _IsWhite ("Is White", Float) = 0
        [Toggle] _isGray ("isgray", Float) = 0.0
        _GrayColor ("Tint", Color) = (0.82,0.41,0.82,1)
        _Grayscale ("Grayscale", Range(0, 1)) = 1.0
        GrayIntensity ("GrayIntensity", Range(0, 1)) = 1
        
        [Header(Advanced)]
        _RValue ("Red Weight", Range(0, 1)) = 0
        _GValue ("Green Weight", Range(0, 1)) = 0.2
        _BValue ("Blue Weight", Range(0, 1)) = 0.16
    }
    
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off
        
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
            };
            
            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float3 worldPos : TEXCOORD1;
            };
            
            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _Color;

            float _EnableClip;
            float _ClipBottomY;
            float _ClipBelow;
            
            float _IsEnable;
            float _isGray;
            float _IsWhite;
            fixed4 _GrayColor;
            float _Grayscale;
            float GrayIntensity;
            float _RValue, _GValue, _BValue;

            float Intensity;
            float RedMult;
            float GreenMult;
            float BlueMult;
            
            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }
            
            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv) * _Color;

                // ===== ÊÀ½ç×ø±êYÖá²Ã¼ô£¨Ó²±ßÔµ£© =====
                if (_EnableClip > 0.5)
                {
                    if (_ClipBelow > 0.5)
                    {
                        if (i.worldPos.y < _ClipBottomY)
                            discard;
                    }
                    else
                    {
                        if (i.worldPos.y > _ClipBottomY)
                            discard;
                    }
                }

                if(_IsEnable > 0.5)
                {
                    if(_IsWhite < 0.5)
                    {
                        if (_isGray > 0.5)
                        {
                            float grayValue = dot(col.rgb, float3(_RValue, _GValue, _BValue))* GrayIntensity;
                            col.rgb = lerp(col.rgb, grayValue * _GrayColor.rgb, _Grayscale);
                        }
        
                        col.rgb = saturate(col.rgb * float3(RedMult, GreenMult, BlueMult) * Intensity);
                        return col;
                    }
                    else 
                        return fixed4(1,1,1,col.a);
                }
                else
                    return fixed4(0,0,0,0);
            }
            ENDCG
        }
    }
}
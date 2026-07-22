Shader "Spine/Skeleton2" {
	Properties {
		_Cutoff ("Shadow alpha cutoff", Range(0,1)) = 0.1
		[NoScaleOffset] _MainTex ("Main Texture", 2D) = "black" {}
		[Toggle(_STRAIGHT_ALPHA_INPUT)] _StraightAlphaInput("Straight Alpha Texture", Int) = 0
		[HideInInspector] _StencilRef("Stencil Reference", Float) = 1.0
		[HideInInspector][Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp("Stencil Comparison", Float) = 8

		[HideInInspector] _OutlineWidth("Outline Width", Range(0,8)) = 3.0
		[HideInInspector][MaterialToggle(_USE_SCREENSPACE_OUTLINE_WIDTH)] _UseScreenSpaceOutlineWidth("Width in Screen Space", Float) = 0
		[HideInInspector] _OutlineColor("Outline Color", Color) = (1,1,0,1)
		[HideInInspector][MaterialToggle(_OUTLINE_FILL_INSIDE)]_Fill("Fill", Float) = 0
		[HideInInspector] _OutlineReferenceTexWidth("Reference Texture Width", Int) = 1024
		[HideInInspector] _ThresholdEnd("Outline Threshold", Range(0,1)) = 0.25
		[HideInInspector] _OutlineSmoothness("Outline Smoothness", Range(0,1)) = 1.0
		[HideInInspector][MaterialToggle(_USE8NEIGHBOURHOOD_ON)] _Use8Neighbourhood("Sample 8 Neighbours", Float) = 1
		[HideInInspector] _OutlineOpaqueAlpha("Opaque Alpha", Range(0,1)) = 1.0
		[HideInInspector] _OutlineMipLevel("Outline Mip Level", Range(0,3)) = 0

        Intensity2 ("Intensity2", Range(0, 3)) = 1
        RedMult2 ("Red Multiply", Range(0, 2)) = 1
        GreenMult2 ("Green Multiply", Range(0, 2)) = 1
        BlueMult2 ("Blue Multiply", Range(0, 2)) = 1

        [Toggle] _IsEnable ("Is Enable", Float) = 1
		_GrayColor2 ("Tint", Color) = (0.82,0.41,0.82,1)
        [Toggle] _isGray2 ("isgray", Float) = 0.0
		_Grayscale2 ("Grayscale", Range(0, 1)) = 1.0
		GrayIntensity2 ("GrayIntensity", Range(0, 1)) = 1
        
        [Header(Advanced)]
        _RValue2 ("Red Weight", Range(0, 1)) = 0
        _GValue2 ("Green Weight", Range(0, 1)) = 0.2
        _BValue2 ("Blue Weight", Range(0, 1)) = 0.16

		// ===== 世界坐标裁剪 =====
		[Header(World Space Clip)]
		[Toggle] _EnableClip ("Enable Clip", Float) = 0
		_ClipBottomY ("xiabian_y", Float) = 0
		[Toggle] _ClipBelow ("is_xiabian", Float) = 1
	}

	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }

		Fog { Mode Off }
		Cull Off
		ZWrite Off
		Blend One OneMinusSrcAlpha
		Lighting Off

		Stencil {
			Ref[_StencilRef]
			Comp[_StencilComp]
			Pass Keep
		}

		Pass {
			Name "Normal"

			CGPROGRAM
			#pragma shader_feature _ _STRAIGHT_ALPHA_INPUT
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			#include "CGIncludes/Spine-Common.cginc"
			sampler2D _MainTex;
			float4 _MainTex_ST;

            float Intensity2;
            float RedMult2;
            float GreenMult2;
            float BlueMult2;

            float _IsEnable;
			float _isGray2;
            fixed4 _GrayColor2;
            float _Grayscale2;
			float GrayIntensity2;
            float _RValue2, _GValue2, _BValue2;

			float _EnableClip;
			float _ClipBottomY;
			float _ClipBelow;

			struct VertexInput {
				float4 vertex : POSITION;
				float2 uv : TEXCOORD0;
				float4 vertexColor : COLOR;
			};

			struct VertexOutput {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float4 vertexColor : COLOR;
				float3 worldPos : TEXCOORD1;  // 世界坐标
			};

			VertexOutput vert (VertexInput v) {
				VertexOutput o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.uv;
				o.vertexColor = PMAGammaToTargetSpace(v.vertexColor);
				// 计算世界空间坐标
				o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				return o;
			}

			float4 frag (VertexOutput i) : SV_Target 
			{
				// ===== 世界空间裁剪 =====
				if (_EnableClip > 0.5)
				{
					if (_ClipBelow > 0.5)
					{
						// 低于下边界的不显示
						if (i.worldPos.y < _ClipBottomY)
							discard;
					}
					else
					{
						// 高于下边界的不显示（裁剪上方）
						if (i.worldPos.y > _ClipBottomY)
							discard;
					}
				}

				float4 rawColor = tex2D(_MainTex, i.uv);
    
				#if defined(_STRAIGHT_ALPHA_INPUT)
					rawColor.rgb *= rawColor.a;
				#endif
    
				float finalAlpha = rawColor.a * i.vertexColor.a;
				rawColor.rgb *= i.vertexColor.rgb;

				if(_IsEnable > 0.5)
				{
					if (_isGray2 > 0)
					{
						float grayValue = dot(rawColor.rgb, float3(_RValue2, _GValue2, _BValue2));
						float3 grayColor = _GrayColor2.rgb * grayValue * GrayIntensity2;
						rawColor.rgb = lerp(rawColor.rgb, grayColor, _Grayscale2);
						rawColor.rgb = min(rawColor.rgb, finalAlpha);
					}

					float3 adjustedRGB = rawColor.rgb * float3(RedMult2, GreenMult2, BlueMult2) * Intensity2;
					adjustedRGB = min(adjustedRGB, finalAlpha);
					rawColor.rgb = adjustedRGB;
				}
				else
				{
					rawColor.rgb = 0;
					finalAlpha = 0;
				}
    
				return fixed4(rawColor.rgb, finalAlpha);
			}
			ENDCG
		}

		Pass {
			Name "Caster"
			Tags { "LightMode"="ShadowCaster" }
			Offset 1, 1
			ZWrite On
			ZTest LEqual

			Fog { Mode Off }
			Cull Off
			Lighting Off

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_shadowcaster
			#pragma fragmentoption ARB_precision_hint_fastest
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			fixed _Cutoff;
			float4 _MainTex_ST;

			float _EnableClip;
			float _ClipBottomY;
			float _ClipBelow;

			struct VertexOutput {
				V2F_SHADOW_CASTER;
				float4 uvAndAlpha : TEXCOORD1;
				float3 worldPos : TEXCOORD2;
			};

			VertexOutput vert (appdata_base v, float4 vertexColor : COLOR) {
				VertexOutput o;
				o.uvAndAlpha = v.texcoord;
				o.uvAndAlpha.a = vertexColor.a;
				TRANSFER_SHADOW_CASTER(o)
				o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				return o;
			}

			float4 frag (VertexOutput i) : SV_Target {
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

				fixed4 texcol = tex2D(_MainTex, i.uvAndAlpha.xy);
				clip(texcol.a * i.uvAndAlpha.a - _Cutoff);
				SHADOW_CASTER_FRAGMENT(i)
			}
			ENDCG
		}
	}
	CustomEditor "SpineShaderWithOutlineGUI"
}

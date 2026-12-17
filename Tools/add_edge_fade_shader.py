import os, uuid, re

SHADER = r'Assets\Resources\着色器\sha_edge_fade.shader'
SHADER_META = SHADER + '.meta'
MAT = r'Assets\Resources\着色器\mat_boss_bg_fade.mat'
MAT_META = MAT + '.meta'
SCENE = r'Assets\Resources\房间\boss挑战.unity'

shader_guid = uuid.uuid4().hex
mat_guid = uuid.uuid4().hex

shader_src = '''Shader "Custom/sha_edge_fade"
{
    Properties
    {
        _MainTex ("Main Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)

        [Header(Edge Fade (UV 0-0.5))]
        _LeftFade ("Left Fade", Range(0, 0.5)) = 0.15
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
            float _LeftFade;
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

                // 左右两边按 UV 淡化，两边的距离分别由 _LeftFade / _RightFade 控制
                float u = i.uv.x;
                float lf = max(_LeftFade, 0.0001);
                float rf = max(_RightFade, 0.0001);

                float leftMask = smoothstep(0.0, lf, u);
                float rightMask = 1.0 - smoothstep(1.0 - rf, 1.0, u);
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
'''

open(SHADER, 'wb').write(b'\xef\xbb\xbf' + shader_src.replace('\r\n', '\n').replace('\n', '\r\n').encode('utf-8'))
open(SHADER_META, 'w', encoding='utf-8', newline='\n').write(
    'fileFormatVersion: 2\n'
    'guid: %s\n'
    'ShaderImporter:\n'
    '  externalObjects: {}\n'
    '  defaultTextures: []\n'
    '  nonModifiableTextures: []\n'
    '  userData: \n'
    '  assetBundleName: \n'
    '  assetBundleVariant: \n' % shader_guid)

mat = '''%%YAML 1.1
%%TAG !u! tag:unity3d.com,2011:
--- !u!21 &2100000
Material:
  serializedVersion: 8
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_Name: mat_boss_bg_fade
  m_Shader: {fileID: 4800000, guid: %s, type: 3}
  m_Parent: {fileID: 0}
  m_ModifiedSerializedProperties: 0
  m_ValidKeywords: []
  m_InvalidKeywords: []
  m_LightmapFlags: 4
  m_EnableInstancingVariants: 0
  m_DoubleSidedGI: 0
  m_CustomRenderQueue: -1
  stringTagMap: {}
  disabledShaderPasses: []
  m_LockedProperties: 
  m_SavedProperties:
    serializedVersion: 3
    m_TexEnvs:
    - _MainTex:
        m_Texture: {fileID: 0}
        m_Scale: {x: 1, y: 1}
        m_Offset: {x: 0, y: 0}
    m_Ints: []
    m_Floats:
    - _FadePower: 1
    - _LeftFade: 0.15
    - _RightFade: 0.15
    m_Colors:
    - _Color: {r: 1, g: 1, b: 1, a: 1}
''' % shader_guid
open(MAT, 'w', encoding='utf-8', newline='\n').write(mat)
open(MAT_META, 'w', encoding='utf-8', newline='\n').write(
    'fileFormatVersion: 2\n'
    'guid: %s\n'
    'NativeFormatImporter:\n'
    '  externalObjects: {}\n'
    '  mainObjectFileID: 2100000\n'
    '  userData: \n'
    '  assetBundleName: \n'
    '  assetBundleVariant: \n' % mat_guid)

print('shader guid', shader_guid)
print('mat guid   ', mat_guid)

# ---- 场景里把 background2 (1) 的 SpriteRenderer 材质换成新材质 ----
s = open(SCENE, encoding='utf-8', errors='ignore').read()
old = ('--- !u!212 &952815344\n'
       'SpriteRenderer:\n')
i = s.find(old)
assert i > 0, 'sprite renderer not found'
j = s.find('  m_Materials:\n', i)
assert j > 0
k = s.find('\n  m_StaticBatchInfo:', j)
assert k > 0
block = s[j:k]
print('old material block:', block.strip()[:120])
new_block = ('  m_Materials:\n'
             '  - {fileID: 2100000, guid: %s, type: 2}' % mat_guid)
s2 = s[:j] + new_block + s[k:]
open(SCENE, 'w', encoding='utf-8', newline='').write(s2)
print('scene patched; braces', s2.count('{'), s2.count('}'))

import os, re, uuid

TMP_SHADER = r'Assets\TextMesh Pro\Shaders\TMP_SDF.shader'
NEW_SHADER = r'Assets\TextMesh Pro\Shaders\TMP_SDF-TextGlow.shader'
MAT_PATH = r'Assets\Resources\着色器\mat_text_glow.mat'
PREFAB = r'Assets\Resources\物体\boss\obj_boss_spark.prefab'
FONT_GUID = 'cd685d57309e64a4f83cb58d1f062069'
FONT_MAT_FILEID = 1702663830682196475
ATLAS_FILEID = -891314221592485540

def read(p, enc=None):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e, b[:3] == b'\xef\xbb\xbf'
        except Exception:
            pass
    raise RuntimeError('decode ' + p)

def write(p, s, enc, bom):
    d = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
    if bom and enc == 'utf-8-sig':
        d = b'\xef\xbb\xbf' + d
    open(p, 'wb').write(d)

# ---------- 1) 生成 shader：复制 TMP_SDF，强制开启 glow ----------
s, enc, bom = read(TMP_SHADER)
nl = '\r\n' if '\r\n' in s else '\n'

s = s.replace('Shader "TextMeshPro/Distance Field" {', 'Shader "Custom/TMP_TextGlow" {', 1)
# 强制发光：不需要 GLOW_ON 关键字
s = s.replace('#if GLOW_ON', '#if 1', 2)
# 顶部加说明
head = ('// 文字发光（基于 TextMeshPro/Distance Field 修改）' + nl +
        '// _GlowColor / _GlowOuter / _GlowPower / _GlowOffset 控制蓝色外发光；不需要勾选 GLOW_ON，始终生效' + nl)
s = head + s
write(NEW_SHADER, s, enc, bom)
shader_guid = uuid.uuid4().hex
open(NEW_SHADER + '.meta', 'w', encoding='utf-8', newline='\n').write(
    'fileFormatVersion: 2\n'
    'guid: %s\n'
    'ShaderImporter:\n'
    '  externalObjects: {}\n'
    '  defaultTextures: []\n'
    '  nonModifiableTextures: []\n'
    '  preprocessorOverride: 0\n'
    '  userData: \n'
    '  assetBundleName: \n'
    '  assetBundleVariant: \n' % shader_guid)
print('shader ->', NEW_SHADER, shader_guid, '| #if 1 count', s.count('#if 1'))

# ---------- 2) 生成材质：复制字体材质的属性，换 shader，调发光参数 ----------
s, enc, bom = read(r'Assets\Resources\font\华文行楷 SDF.asset')
m = re.search(r'--- !u!21 &-?\d+\nMaterial:\n(.*?)(?=\n--- !u!|\Z)', s, re.S)
assert m, 'material block not found'
body = m.group(1)

body = body.replace('m_Name: "\\u534E\\u6587\\u884C\\u6977 Atlas Material"', 'm_Name: mat_text_glow')
body = re.sub(r'm_Shader: \{fileID: 4800000, guid: \w+, type: 3\}',
              'm_Shader: {fileID: 4800000, guid: %s, type: 3}' % shader_guid, body, count=1)
# 字体图集引用补上字体资源 guid
body = body.replace('m_Texture: {fileID: %d}' % ATLAS_FILEID,
                    'm_Texture: {fileID: %d, guid: %s, type: 2}' % (ATLAS_FILEID, FONT_GUID), 1)

# 发光参数
body = re.sub(r'- _GlowColor: \{[^}]*\}', '- _GlowColor: {r: 0.45, g: 0.78, b: 1, a: 0.85}', body, count=1)
body = re.sub(r'- _GlowOffset: [-\d.]+', '- _GlowOffset: 0.1', body, count=1)
body = re.sub(r'- _GlowInner: [-\d.]+', '- _GlowInner: 0', body, count=1)
body = re.sub(r'- _GlowOuter: [-\d.]+', '- _GlowOuter: 0.5', body, count=1)
body = re.sub(r'- _GlowPower: [-\d.]+', '- _GlowPower: 0.45', body, count=1)
body = re.sub(r'- _OutlineColor: \{[^}]*\}', '- _OutlineColor: {r: 1, g: 1, b: 1, a: 1}', body, count=1)
body = re.sub(r'- _FaceColor: \{[^}]*\}', '- _FaceColor: {r: 1, g: 1, b: 1, a: 1}', body, count=1)

mat = '%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n--- !u!21 &2100000\nMaterial:\n' + body
open(MAT_PATH, 'w', encoding='utf-8', newline='\n').write(mat)
mat_guid = uuid.uuid4().hex
open(MAT_PATH + '.meta', 'w', encoding='utf-8', newline='\n').write(
    'fileFormatVersion: 2\n'
    'guid: %s\n'
    'NativeFormatImporter:\n'
    '  externalObjects: {}\n'
    '  mainObjectFileID: 2100000\n'
    '  userData: \n'
    '  assetBundleName: \n'
    '  assetBundleVariant: \n' % mat_guid)
print('material ->', MAT_PATH, mat_guid)

# ---------- 3) 把 prefab 里那个文字的材质换成新材质 ----------
s, enc, bom = read(PREFAB)
old_shared = 'm_sharedMaterial: {fileID: %d, guid: %s, type: 2}' % (FONT_MAT_FILEID, FONT_GUID)
new_shared = 'm_sharedMaterial: {fileID: 2100000, guid: %s, type: 2}' % mat_guid
assert old_shared in s, 'sharedMaterial not found'
s = s.replace(old_shared, new_shared)

old_mat = '- {fileID: %d, guid: %s, type: 2}' % (FONT_MAT_FILEID, FONT_GUID)
new_mat = '- {fileID: 2100000, guid: %s, type: 2}' % mat_guid
assert old_mat in s, 'meshrenderer material not found'
s = s.replace(old_mat, new_mat)
write(PREFAB, s, enc, bom)
print('prefab patched')

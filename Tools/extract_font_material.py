import re, os

p = r'Assets\Resources\font\华文行楷 SDF.asset'
s = open(p, encoding='utf-8', errors='ignore').read()
m = re.search(r'--- !u!21 &-?\d+\nMaterial:\n(.*?)(?=\n--- !u!|\Z)', s, re.S)
print('found:', bool(m))
if m:
    body = m.group(0)
    print('block size:', len(body))
    print(body[:900])
    print('...')
    # 关键属性
    for key in ['_MainTex', '_GlowColor', '_GlowOuter', '_GlowPower', '_OutlineWidth', '_FaceColor', '_GradientScale', '_TextureWidth', '_ScaleRatioA', 'm_ValidKeywords']:
        mm = re.search(key + r'.{0,120}', body, re.S)
        print('---', key, ':', mm.group(0).replace('\n', ' | ')[:160] if mm else 'NONE')
    open(r'Tools\font_material_block.txt', 'w', encoding='utf-8').write(body)
    print('saved to Tools/font_material_block.txt')

import os, re, shutil, random

def read(p):
    b = open(p, 'rb').read()
    bom = b[:3] == b'\xef\xbb\xbf'
    try:
        s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
    except Exception:
        s = b.decode('gb18030'); enc = 'gb18030'
    sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
    return s.replace('\r\n', '\n').replace('\r', '\n'), enc, bom, sep

def write(p, t, enc, bom, sep):
    d = t.replace('\n', sep).encode('gb18030' if enc == 'gb18030' else 'utf-8')
    if bom and enc == 'utf-8-sig':
        d = b'\xef\xbb\xbf' + d
    open(p, 'wb').write(d)

bak = r'Tools\BeforeConveyorBeltPrefabMaskConfig'
os.makedirs(bak, exist_ok=True)

# ---- 1) 生成 TMP 遮罩材质（复制 LiberationSans SDF 的材质，改模板参数） ----
mat_path = r'Assets\Resources\物体\卡片\mat_conveyor_belt_text_mask.mat'
new_guid = None
if not os.path.exists(mat_path):
    font = r'Assets\TextMesh Pro\Resources\Fonts & Materials\LiberationSans SDF.asset'
    fs = open(font, 'rb').read().decode('utf-8-sig', errors='replace').replace('\r\n', '\n')
    L = fs.split('\n')
    starts = [i for i, l in enumerate(L) if l.startswith('--- !u!')]
    blk = None
    for idx, st in enumerate(starts):
        if '&2180264' in L[st]:
            en = starts[idx + 1]
            blk = '\n'.join(L[st:en])
            break
    assert blk, 'font material block not found'
    out = blk.replace('--- !u!21 &2180264', '--- !u!21 &2100000')
    out = out.replace('m_Name: LiberationSans SDF Material', 'm_Name: mat_conveyor_belt_text_mask')
    out = out.replace('m_Texture: {fileID: 28684132378477856}',
                      'm_Texture: {fileID: 28684132378477856, guid: 8f586378b4e144a9851e7b34d9b748ee, type: 2}')
    assert '    - _Stencil: 0' in out
    out = out.replace('    - _Stencil: 0', '    - _Stencil: 1', 1)
    out = out.replace('    - _StencilComp: 8', '    - _StencilComp: 3', 1)
    assert '    - _StencilOp: 0' in out
    # 保证末尾有换行
    content = '%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n' + out.rstrip('\n') + '\n'
    open(mat_path, 'wb').write(content.encode('utf-8'))
    # 新 guid
    used = set()
    for dp, dn, fss in os.walk('Assets'):
        for f in fss:
            if f.endswith('.meta'):
                try:
                    s = open(os.path.join(dp, f), 'rb').read().decode('utf-8', errors='ignore')
                    used.update(re.findall(r'guid: ([0-9a-f]{32})', s))
                except Exception:
                    pass
    while True:
        g = ''.join(random.choice('0123456789abcdef') for _ in range(32))
        if g not in used:
            new_guid = g; break
    meta = ('fileFormatVersion: 2\nguid: ' + new_guid + '\n'
            'NativeFormatImporter:\n  externalObjects: {}\n  mainObjectFileID: 2100000\n'
            '  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
    open(mat_path + '.meta', 'wb').write(meta.encode('utf-8'))
    print('created material', mat_path, 'guid', new_guid)
else:
    m = re.search(r'guid: ([0-9a-f]{32})', open(mat_path + '.meta', 'r', encoding='utf-8').read())
    new_guid = m.group(1)
    print('material exists', mat_path, new_guid)

# ---- 2) prefab: SpriteRenderer maskInteraction = 1, TMP 换用遮罩材质 ----
p = r'Assets\Resources\物体\卡片\obj_cardfight_conveyor_belt.prefab'
if not os.path.exists(os.path.join(bak, 'obj_cardfight_conveyor_belt.prefab')):
    shutil.copy2(p, os.path.join(bak, 'obj_cardfight_conveyor_belt.prefab'))
t, enc, bom, sep = read(p)
n = t.count('  m_MaskInteraction: 0\n')
print('maskInteraction 0 count', n)
assert n == 3, n
t = t.replace('  m_MaskInteraction: 0\n', '  m_MaskInteraction: 1\n')
old = '{fileID: 2180264, guid: 8f586378b4e144a9851e7b34d9b748ee, type: 2}'
new = '{fileID: 2100000, guid: ' + new_guid + ', type: 2}'
c = t.count(old)
print('font material refs', c)
assert c == 2, c
t = t.replace(old, new)
write(p, t, enc, bom, sep)
print('prefab patched')

# ---- 3) Event_conveyorbelt.cs: 删掉调用与两个不再用的函数 ----
p = r'Assets\Resources\物体\杂项\Event_conveyorbelt.cs'
if not os.path.exists(os.path.join(bak, 'Event_conveyorbelt.cs')):
    shutil.copy2(p, os.path.join(bak, 'Event_conveyorbelt.cs'))
t, enc, bom, sep = read(p)
old = '            SetupChildrenRenderers(o.transform);\n'
assert t.count(old) == 1
t = t.replace(old, '')
start = t.find('    void SetupChildrenRenderers(Transform tra)')
assert start >= 0
# 括号匹配找到 SetupChildrenRenderers 方法结束
b0 = t.find('{', start)
depth = 0; i = b0
while i < len(t):
    c = t[i]
    if c == '{': depth += 1
    elif c == '}':
        depth -= 1
        if depth == 0: break
    i += 1
end1 = i + 1
# 接着找 SetupTMPForMask
s2 = t.find('    void SetupTMPForMask(TMPro.TextMeshPro tmp)', end1)
assert s2 >= 0
b0 = t.find('{', s2)
depth = 0; i = b0
while i < len(t):
    c = t[i]
    if c == '{': depth += 1
    elif c == '}':
        depth -= 1
        if depth == 0: break
    i += 1
end2 = i + 1
# 删除 [start, end2) 以及中间多余空行
t2 = t[:start] + t[end2:]
t2 = re.sub(r'\n{3,}', '\n\n', t2)
assert t2.count('{') == t2.count('}'), (t2.count('{'), t2.count('}'))
write(p, t2, enc, bom, sep)
print('script patched, braces', t2.count('{'), t2.count('}'))

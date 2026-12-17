import re, uuid, os

NL = '\n'

def blocks(text):
    out = {}
    for m in re.finditer(r'--- !u!(\d+) &(-?\d+)\n(\w+):\n(.*?)(?=\n--- |\Z)', text, re.S):
        out[m.group(2)] = (m.group(3), m.group(4), m.group(0))
    return out

def go_name(bl, t, goid):
    if goid not in bl:
        return ''
    m = re.search(r'm_Name:\s*(.*)', bl[goid][1])
    return m.group(1).strip() if m else ''

def find_go_by_name(bl, name):
    for fid, (cls, body, raw) in bl.items():
        if cls == 'GameObject' and re.search(r'm_Name:\s*' + re.escape(name) + r'\s*$', body, re.M):
            return fid
    return None

def transform_of(bl, goid):
    for fid, (cls, body, raw) in bl.items():
        if cls == 'Transform' and re.search(r'm_GameObject:\s*\{fileID:\s*' + goid + r'\}', body):
            return fid
    return None

def main_transform_children(body):
    m = re.search(r'm_Children:\n((?:  - \{fileID: -?\d+\}\n)+)', body)
    return m.group(1) if m else None

def build_transform(go_id, father, pos, scale, children=''):
    return (
        '--- !u!4 &%d\nTransform:\n'
        '  m_ObjectHideFlags: 0\n'
        '  m_CorrespondingSourceObject: {fileID: 0}\n'
        '  m_PrefabInstance: {fileID: 0}\n'
        '  m_PrefabAsset: {fileID: 0}\n'
        '  m_GameObject: {fileID: %d}\n'
        '  serializedVersion: 2\n'
        '  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}\n'
        '  m_LocalPosition: {%s}\n'
        '  m_LocalScale: {%s}\n'
        '  m_ConstrainProportionsScale: 0\n'
        '  m_Children:%s\n'
        '  m_Father: {fileID: %d}\n'
        '  m_LocalEulerAnglesHint: {x: 0, y: 0, z: 0}\n' % (tid, go_id, pos, scale, (' ' + children) if children else ' []', father)
    )

def build_go(go_id, name, comps, layer=0):
    lines = ['--- !u!1 &%d\nGameObject:' % go_id,
             '  m_ObjectHideFlags: 0',
             '  m_CorrespondingSourceObject: {fileID: 0}',
             '  m_PrefabInstance: {fileID: 0}',
             '  m_PrefabAsset: {fileID: 0}',
             '  serializedVersion: 6',
             '  m_Component:']
    for c in comps:
        lines.append('  - component: {fileID: %d}' % c)
    lines += ['  m_Layer: %d' % layer,
              '  m_Name: %s' % name,
              '  m_TagString: Untagged',
              '  m_Icon: {fileID: 0}',
              '  m_NavMeshLayer: 0',
              '  m_StaticEditorFlags: 0',
              '  m_IsActive: 1\n']
    return NL.join(lines)

def build_sr(go_id, template_body, sorting_order, material_guid):
    body = template_body
    body = re.sub(r'm_GameObject: \{fileID: -?\d+\}', 'm_GameObject: {fileID: %d}' % go_id, body, count=1)
    body = re.sub(r'm_SortingOrder: -?\d+', 'm_SortingOrder: %d' % sorting_order, body, count=1)
    # 替换材质列表里的第一条
    body = re.sub(r'(m_Materials:\n  - \{fileID: \d+, guid: )\w+(, type: \d+\})',
                  r'\g<1>' + material_guid + r'\g<2>', body, count=1)
    return '--- !u!212 &%d\nSpriteRenderer:\n' % sid + body

def build_mask(go_id, template_body):
    body = re.sub(r'm_GameObject: \{fileID: -?\d+\}', 'm_GameObject: {fileID: %d}' % go_id, body, count=1)
    return '--- !u!331 &%d\nSpriteMask:\n' % mid + body


def patch(path, bar_name, white_mat_guid):
    t = open(path, encoding='utf-8', errors='ignore').read()
    bl = blocks(t)
    main_go = find_go_by_name(bl, 'main')
    bar_go = find_go_by_name(bl, bar_name)
    mask_go = find_go_by_name(bl, 'mask')
    assert main_go and bar_go and mask_go, (path, main_go, bar_go, mask_go)
    main_tf = transform_of(bl, main_go)
    bar_tf = transform_of(bl, bar_go)
    mask_tf = transform_of(bl, mask_go)
    bar_sr = None
    for fid, (cls, body, raw) in bl.items():
        if cls == 'SpriteRenderer' and re.search(r'm_GameObject:\s*\{fileID:\s*' + bar_go + r'\}', body):
            bar_sr = fid
            break
    mask_comp = None
    for fid, (cls, body, raw) in bl.items():
        if cls == 'SpriteMask' and re.search(r'm_GameObject:\s*\{fileID:\s*' + mask_go + r'\}', body):
            mask_comp = fid
            break
    assert bar_sr and mask_comp, (path, bar_sr, mask_comp)

    bar_sr_body = bl[bar_sr][1]
    mask_body = bl[mask_comp][1]

    # 新 fileID
    base = -900000000000000000
    ids = [base - i for i in range(10)]
    global tid, sid, mid
    go_white, tid, sid = ids[0], ids[1], ids[2]
    go_mask, tid2, mid = ids[3], ids[4], ids[5]
    tid = tid2

    # 黄条位置/缩放、排序
    bar_pos = re.search(r'm_LocalPosition: \{([^}]*)\}', bl[bar_tf][1]).group(1)
    bar_scale = re.search(r'm_LocalScale: \{([^}]*)\}', bl[bar_tf][1]).group(1)
    mask_pos = re.search(r'm_LocalPosition: \{([^}]*)\}', bl[mask_tf][1]).group(1)
    mask_scale = re.search(r'm_LocalScale: \{([^}]*)\}', bl[mask_tf][1]).group(1)
    bar_order = int(re.search(r'm_SortingOrder: (-?\d+)', bar_sr_body).group(1))

    tid = ids[1]
    white_tf = build_transform(ids[1], int(main_tf), bar_pos, bar_scale)
    white_sr = build_sr(ids[2], bar_sr_body, bar_order - 1, white_mat_guid)
    tid = ids[4]
    mask1_tf = build_transform(ids[4], int(main_tf), mask_pos, mask_scale)
    mask1 = build_mask(ids[5], mask_body)

    # GO 块
    go_white_block = build_go(ids[0], 'white_xuetiao', [ids[1], ids[2]])
    go_mask_block = build_go(ids[3], 'mask (1)', [ids[4], ids[5]])

    # 插到 main 的 children（黄条之前）
    main_body = bl[main_tf][1]
    ch = main_transform_children(main_body)
    assert ch, 'no children'
    newch = ch.replace('  - {fileID: %d}' % int(bar_tf),
                       '  - {fileID: %d}\n  - {fileID: %d}\n  - {fileID: %d}' % (ids[1], ids[4], int(bar_tf)), 1)
    new_main_body = main_body.replace(ch, newch, 1)
    t = t.replace(main_body, new_main_body, 1)

    # 追加新块
    t = t.rstrip('\n') + '\n' + go_white_block + go_mask_block + white_tf + white_sr + mask1_tf + mask1

    # 脚本 white_mask 字段
    m = re.search(r'(  mask: \{fileID: -?\d+\}\n)', t)
    assert m, 'mask field'
    t = t.replace(m.group(1), m.group(1) + '  white_mask: {fileID: %d}\n' % ids[4], 1)

    open(path, 'w', encoding='utf-8', newline='\n').write(t)
    print('patched', path, '| white go', ids[0], 'mask tf', ids[4], 'bar order', bar_order, '->', bar_order - 1)


# ---------- 1) 白色血条材质（复用 mat_hunse，_IsWhite=1 变白） ----------
ms = open(r'Assets\Resources\着色器\mat_hunse.mat', encoding='utf-8').read()
mat = ms.replace('m_Name: mat_hunse', 'm_Name: mat_white_bar')
mat = re.sub(r'- _IsWhite: [-\d.]+', '- _IsWhite: 1', mat, count=1)
wguid = uuid.uuid4().hex
mp = r'Assets\Resources\着色器\mat_white_bar.mat'
open(mp, 'w', encoding='utf-8', newline='\n').write(mat)
open(mp + '.meta', 'w', encoding='utf-8', newline='\n').write(
    'fileFormatVersion: 2\nguid: %s\nNativeFormatImporter:\n  externalObjects: {}\n  mainObjectFileID: 2100000\n'
    '  userData: \n  assetBundleName: \n  assetBundleVariant: \n' % wguid)
print('material', mp, wguid)

# ---------- 2) 两个 prefab ----------
patch(r'Assets\Resources\物体\boss\第1期\obj_boss1blood.prefab', 'xuetiao', wguid)
patch(r'Assets\Resources\物体\boss\第4期\骚灵三姐妹\obj_boss7blood.prefab', '\\u6761', wguid)

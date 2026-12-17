import re, uuid

NL = '\n'


def read(p):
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


def blocks(text):
    out = {}
    for m in re.finditer(r'--- !u!(\d+) &(-?\d+)\n(\w+):\n(.*?)(?=\n--- |\Z)', text, re.S):
        out[m.group(2)] = (m.group(3), m.group(4))
    return out


def make_transform(tid, go_id, father, pos, scale):
    return ('--- !u!4 &%d\nTransform:\n'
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
            '  m_Children: []\n'
            '  m_Father: {fileID: %d}\n'
            '  m_LocalEulerAnglesHint: {x: 0, y: 0, z: 0}\n' % (tid, go_id, pos, scale, father))


def make_go(go_id, name, comps):
    lines = ['--- !u!1 &%d\nGameObject:' % go_id,
             '  m_ObjectHideFlags: 0',
             '  m_CorrespondingSourceObject: {fileID: 0}',
             '  m_PrefabInstance: {fileID: 0}',
             '  m_PrefabAsset: {fileID: 0}',
             '  serializedVersion: 6',
             '  m_Component:']
    for c in comps:
        lines.append('  - component: {fileID: %d}' % c)
    lines += ['  m_Layer: 0',
              '  m_Name: %s' % name,
              '  m_TagString: Untagged',
              '  m_Icon: {fileID: 0}',
              '  m_NavMeshLayer: 0',
              '  m_StaticEditorFlags: 0',
              '  m_IsActive: 1\n']
    return NL.join(lines)


def make_sr(sid, go_id, template_body, sorting_order, material_guid):
    body = re.sub(r'm_GameObject: \{fileID: -?\d+\}', 'm_GameObject: {fileID: %d}' % go_id, template_body, count=1)
    body = re.sub(r'm_SortingOrder: -?\d+', 'm_SortingOrder: %d' % sorting_order, body, count=1)
    body = re.sub(r'm_Materials:\n  - \{fileID: \d+, guid: \w+, type: \d+\}',
                  'm_Materials:\n  - {fileID: 2100000, guid: %s, type: 2}' % material_guid, body, count=1)
    return '--- !u!212 &%d\nSpriteRenderer:\n' % sid + body


def make_mask(mid, go_id, template_body):
    body = re.sub(r'm_GameObject: \{fileID: -?\d+\}', 'm_GameObject: {fileID: %d}' % go_id, template_body, count=1)
    return '--- !u!331 &%d\nSpriteMask:\n' % mid + body


def patch(path, white_mat_guid):
    s, enc, bom = read(path)
    bl = blocks(s)

    # 找到血条脚本，拿 mask / xuetiao_sr
    mb_fid = None
    for fid, (cls, body) in bl.items():
        if cls == 'MonoBehaviour' and 'xuetiao_sr:' in body and re.search(r'^  mask: \{fileID', body, re.M):
            mb_fid = fid
            break
    assert mb_fid, 'script not found ' + path
    mb = bl[mb_fid][1]
    mask_tf = int(re.search(r'^  mask: \{fileID: (-?\d+)\}', mb, re.M).group(1))
    bar_sr = int(re.search(r'^  xuetiao_sr: \{fileID: (-?\d+)\}', mb, re.M).group(1))

    bar_sr_body = bl[str(bar_sr)][1]
    bar_go = re.search(r'm_GameObject: \{fileID: (-?\d+)\}', bar_sr_body).group(1)
    bar_tf_body = None
    bar_tf = None
    for fid, (cls, body) in bl.items():
        if cls == 'Transform' and re.search(r'm_GameObject: \{fileID: ' + bar_go + r'\}', body):
            bar_tf, bar_tf_body = int(fid), body
            break
    mask_tf_body = bl[str(mask_tf)][1]
    mask_go = re.search(r'm_GameObject: \{fileID: (-?\d+)\}', mask_tf_body).group(1)
    mask_comp_body = None
    for fid, (cls, body) in bl.items():
        if cls == 'SpriteMask' and re.search(r'm_GameObject: \{fileID: ' + mask_go + r'\}', body):
            mask_comp_body = body
            break

    main_tf = int(re.search(r'm_Father: \{fileID: (-?\d+)\}', mask_tf_body).group(1))
    main_body = bl[str(main_tf)][1]

    bar_pos = re.search(r'm_LocalPosition: \{([^}]*)\}', bar_tf_body).group(1)
    bar_scale = re.search(r'm_LocalScale: \{([^}]*)\}', bar_tf_body).group(1)
    mask_pos = re.search(r'm_LocalPosition: \{([^}]*)\}', mask_tf_body).group(1)
    mask_scale = re.search(r'm_LocalScale: \{([^}]*)\}', mask_tf_body).group(1)
    bar_order = int(re.search(r'm_SortingOrder: (-?\d+)', bar_sr_body).group(1))

    base = -880000000000000000
    ids = [base - i * 7 for i in range(6)]
    go_white, white_tf, white_sr, go_mask, mask1_tf, mask1_comp = ids

    add = NL.join([
        make_go(go_white, 'white_xuetiao', [white_tf, white_sr]),
        make_go(go_mask, 'mask (1)', [mask1_tf, mask1_comp]),
        make_transform(white_tf, go_white, main_tf, bar_pos, bar_scale),
        make_sr(white_sr, go_white, bar_sr_body, bar_order - 1, white_mat_guid),
        make_transform(mask1_tf, go_mask, main_tf, mask_pos, mask_scale),
        make_mask(mask1_comp, go_mask, mask_comp_body),
    ])

    # main 的 children 里，把两个新节点插到黄条前面
    ch = re.search(r'm_Children:\n((?:  - \{fileID: -?\d+\}\n)+)', main_body)
    assert ch, 'children not found'
    old_ch = ch.group(1)
    new_ch = old_ch.replace('  - {fileID: %d}\n' % bar_tf,
                            '  - {fileID: %d}\n  - {fileID: %d}\n  - {fileID: %d}\n' % (white_tf, mask1_tf, bar_tf), 1)
    assert new_ch != old_ch, 'bar transform not in main children'
    s = s.replace(main_body, main_body.replace(old_ch, new_ch, 1), 1)

    # 追加新块 + 脚本 white_mask 字段
    s = s.rstrip('\n') + '\n' + add + '\n'
    s = s.replace('  mask: {fileID: %d}\n' % mask_tf,
                  '  mask: {fileID: %d}\n  white_mask: {fileID: %d}\n' % (mask_tf, mask1_tf), 1)
    write(path, s, enc, bom)
    print('patched %s | white=%d mask=%d bar_order %d->%d' % (path, go_white, mask1_tf, bar_order, bar_order - 1))


# 白色血条材质
ms, menc, mbom = read(r'Assets\Resources\着色器\mat_hunse.mat')
mat = ms.replace('m_Name: mat_hunse', 'm_Name: mat_white_bar')
mat = re.sub(r'- _IsWhite: [-\d.]+', '- _IsWhite: 1', mat, count=1)
wguid = uuid.uuid4().hex
mp = r'Assets\Resources\着色器\mat_white_bar.mat'
write(mp, mat, menc, mbom)
open(mp + '.meta', 'w', encoding='utf-8', newline='\n').write(
    'fileFormatVersion: 2\nguid: %s\nNativeFormatImporter:\n  externalObjects: {}\n  mainObjectFileID: 2100000\n'
    '  userData: \n  assetBundleName: \n  assetBundleVariant: \n' % wguid)
print('material', mp, wguid, '| _IsWhite:', re.search(r'- _IsWhite: [-\d.]+', mat).group(0))

patch(r'Assets\Resources\物体\boss\第1期\obj_boss1blood.prefab', wguid)
patch(r'Assets\Resources\物体\boss\第4期\骚灵三姐妹\obj_boss7blood.prefab', wguid)

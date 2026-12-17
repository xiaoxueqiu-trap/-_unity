import re, os

WHITE_SPRITE = '307b928342d10ec47818b8239d67c492'   # 芙兰/白血量.png
WHITE_GO = '-880000000000000000'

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

def sr_block(s, go_id):
    for m in re.finditer(r'--- !u!212 &(-?\d+)\nSpriteRenderer:\n(.*?)(?=\n--- |\Z)', s, re.S):
        if re.search(r'm_GameObject: \{fileID: ' + re.escape(go_id) + r'\}', m.group(2)):
            return m
    return None

for path, bar_go, new_scale in [
        (r'Assets\Resources\物体\boss\第1期\obj_boss1blood.prefab', '5730825499575915143', None),
        (r'Assets\Resources\物体\boss\第4期\骚灵三姐妹\obj_boss7blood.prefab', None, '(x: 0.9916666, y: 1.9076923, z: 1)')]:
    s, enc, bom = read(path)
    # 黄条 SR 的材质
    yellow = sr_block(s, bar_go) if bar_go else None
    if yellow is None:
        # boss7：白条的父级里，排序 0 且 sprite 是 581x31 的那条 = 条
        for m in re.finditer(r'--- !u!212 &(-?\d+)\nSpriteRenderer:\n(.*?)(?=\n--- |\Z)', s, re.S):
            if 'b5c1f0371bd1ac54691b8ce84977b17b' in m.group(2):
                yellow = m
                break
    assert yellow, ('yellow bar not found', path)
    ybody = yellow.group(2)
    ymat = re.search(r'm_Materials:\n(  - \{[^}]*\}\n)', ybody).group(1)
    print(path)
    print('  yellow material:', ymat.strip())

    white = sr_block(s, WHITE_GO)
    assert white, ('white SR not found', path)
    wbody = white.group(2)
    newbody = re.sub(r'm_Materials:\n  - \{[^}]*\}\n', 'm_Materials:\n' + ymat, wbody, count=1)
    newbody = re.sub(r'm_Sprite: \{fileID: \d+, guid: \w+, type: 3\}',
                     'm_Sprite: {fileID: 21300000, guid: %s, type: 3}' % WHITE_SPRITE, newbody, count=1)
    s = s.replace(wbody, newbody, 1)

    if new_scale:
        # 白条 Transform 的缩放，撑到跟黄条一样的世界尺寸
        wtf = None
        for m in re.finditer(r'--- !u!4 &(-?\d+)\nTransform:\n(.*?)(?=\n--- |\Z)', s, re.S):
            if re.search(r'm_GameObject: \{fileID: ' + WHITE_GO + r'\}', m.group(2)):
                wtf = m
                break
        assert wtf, 'white transform'
        tb = wtf.group(2)
        ntb = re.sub(r'm_LocalScale: \{[^}]*\}', 'm_LocalScale: ' + new_scale, tb, count=1)
        s = s.replace(tb, ntb, 1)
        print('  white scale ->', new_scale)

    write(path, s, enc, bom)
    print('  white sprite ->', WHITE_SPRITE, '| material swapped')

# 删掉不再使用的白色材质
for p in [r'Assets\Resources\着色器\mat_white_bar.mat', r'Assets\Resources\着色器\mat_white_bar.mat.meta']:
    if os.path.exists(p):
        os.remove(p)
        print('removed', p)

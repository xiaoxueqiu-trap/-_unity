import os, re, random

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e, b[:3] == b'\xef\xbb\xbf'
        except Exception:
            pass
    return None, None, False

def write(p, s, enc, bom):
    d = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
    if bom and enc == 'utf-8-sig':
        d = b'\xef\xbb\xbf' + d
    open(p, 'wb').write(d)

PREFABS = [
    'GameObject.prefab', 'obj_bigwave.prefab', 'obj_bos10paqiuli.prefab',
    'obj_boss10_laiwanting.prefab', 'obj_boss10_qiang.prefab', 'obj_boss10_relang.prefab',
    'obj_boss1_huanwei.prefab', 'obj_boss6fx_flower.prefab', 'obj_boss7_3fenyin_card.prefab',
    'obj_cardshadow.prefab', 'obj_gameover_ui.prefab', 'obj_huimieguexplosion.prefab',
    'obj_jianongpao_bullet.prefab', 'obj_lastwave.prefab', 'obj_mopao.prefab',
    'obj_setcar.prefab', '发光.prefab',
    'obj_boss10_zhaohuan.prefab', 'obj_boss1_cardchange.prefab', 'obj_boss1bayunchen.prefab',
    'obj_boss1hudie.prefab', 'obj_boss7_2_changdi.prefab',
    'obj_afterimage.prefab', 'obj_boss10_fenshen.prefab', 'obj_boss10_xianzhezhishi.prefab',
    'obj_boss10hongmeiling.prefab', 'obj_boss10huomiao.prefab', 'obj_boss1_chuansong.prefab',
    'obj_boss1_jinzhitongxing.prefab', 'obj_boss1_throwsun.prefab', 'obj_boss1_zhaohuan.prefab',
    'obj_boss1nosun.prefab', 'obj_boss1noyangguang.prefab', 'obj_boss4huomiao.prefab',
    'obj_boss8fuhuo.prefab', 'obj_boss8fuhuopartical.prefab', 'obj_boss_font.prefab',
    'obj_boss_image.prefab', 'obj_ciligu_fangju.prefab', 'obj_jianongpao_mubiao.prefab',
    'obj_plant_squash.prefab', 'obj_stuff_throw.prefab', 'obj_zombieboom.prefab',
    'zombie_death.prefab', '白屏.prefab',
]

def find_prefab(name):
    for dp, dn, fs in os.walk(r'Assets'):
        if name in fs:
            return os.path.join(dp, name)
    return None

done = []
skipped = []
for name in PREFABS:
    p = find_prefab(name)
    if not p:
        skipped.append((name, 'not found'))
        continue
    s, enc, bom = read(p)
    if s is None:
        skipped.append((name, 'decode'))
        continue
    nl = '\r\n' if '\r\n' in s else '\n'
    t = s.replace('\r\n', '\n')
    if 'SortingGroup:' in t:
        skipped.append((name, 'already'))
        continue
    # 找根 Transform（m_Father 0）
    go_id = None
    for m in re.finditer(r'--- !u!4 &(\d+)\nTransform:\n(.*?)(?=\n--- |\Z)', t, re.S):
        body = m.group(2)
        if re.search(r'm_Father:\s*\{fileID:\s*0\}', body):
            gm = re.search(r'm_GameObject:\s*\{fileID:\s*(\d+)\}', body)
            if gm:
                go_id = gm.group(1)
                break
    if not go_id:
        skipped.append((name, 'no root transform'))
        continue
    # GameObject block
    gstart = t.find('--- !u!1 &' + go_id)
    if gstart < 0:
        skipped.append((name, 'no GO block'))
        continue
    gend = t.find('\n--- ', gstart + 5)
    if gend < 0:
        gend = len(t)
    block = t[gstart:gend]
    # 在 m_Component 列表末尾插入
    comp_lines = list(re.finditer(r'\n(  - component: \{fileID: \d+\})', block))
    if not comp_lines:
        skipped.append((name, 'no component list'))
        continue
    new_id = random.randint(10**15, 9 * 10**15)
    last = comp_lines[-1]
    ins_at = gstart + last.end(1)
    t = t[:ins_at] + '\n  - component: {fileID: ' + str(new_id) + '}' + t[ins_at:]
    # 追加 SortingGroup
    sg = ('--- !u!210 &' + str(new_id) + '\n'
          'SortingGroup:\n'
          '  m_ObjectHideFlags: 0\n'
          '  m_CorrespondingSourceObject: {fileID: 0}\n'
          '  m_PrefabInstance: {fileID: 0}\n'
          '  m_PrefabAsset: {fileID: 0}\n'
          '  m_GameObject: {fileID: ' + go_id + '}\n'
          '  m_Enabled: 1\n'
          '  m_SortingLayerID: 0\n'
          '  m_SortingLayer: 0\n'
          '  m_SortingOrder: 0\n'
          '  m_SortAtRoot: 0\n')
    if not t.endswith('\n'):
        t += '\n'
    t += sg
    out = t.replace('\n', nl) if nl == '\r\n' else t
    write(p, out, enc, bom)
    done.append(name)

print('已添加 SortingGroup:', len(done))
for d in done:
    print('  ', d)
print('跳过:', skipped)

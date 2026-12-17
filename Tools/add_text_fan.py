import os, re, uuid

CS = r'Assets\Resources\脚本\Event_text_fan.cs'
META = CS + '.meta'

# 1) 代码文件改成 UTF-8 带 BOM + CRLF（和 Unity 习惯一致，中文注释不乱码）
raw = open(CS, 'rb').read()
text = raw.decode('utf-8-sig').replace('\r\n', '\n').replace('\n', '\r\n')
open(CS, 'wb').write(b'\xef\xbb\xbf' + text.encode('utf-8'))
print('cs written:', len(text), 'chars')

# 2) meta
guid = uuid.uuid4().hex
meta = ('fileFormatVersion: 2\n'
        'guid: %s\n'
        'MonoImporter:\n'
        '  externalObjects: {}\n'
        '  serializedVersion: 2\n'
        '  defaultReferences: []\n'
        '  executionOrder: 0\n'
        '  icon: {instanceID: 0}\n'
        '  userData: \n'
        '  assetBundleName: \n'
        '  assetBundleVariant: \n' % guid)
open(META, 'w', encoding='utf-8', newline='\n').write(meta)
print('guid:', guid)

# 3) 把组件加到 prefab 的 obj_text 上
PF = r'Assets\Resources\物体\boss\第3期\芙兰\obj_boss10baobao.prefab'
s = open(PF, encoding='utf-8', errors='ignore').read()
if 'Event_text_fan' in s or guid in s:
    print('prefab already has component')
else:
    go = '5942338225750298910'   # obj_text
    assert s.count('m_GameObject: {fileID: %s}' % go) >= 1
    used = set(int(x) for x in re.findall(r'--- !u!\d+ &(-?\d+)', s))
    fid = -8000000000000000000 + (abs(hash(guid)) % 1000000000)
    while fid in used or fid == 0:
        fid -= 7
    block = ('\n--- !u!114 &%d\n'
             'MonoBehaviour:\n'
             '  m_ObjectHideFlags: 0\n'
             '  m_CorrespondingSourceObject: {fileID: 0}\n'
             '  m_PrefabInstance: {fileID: 0}\n'
             '  m_PrefabAsset: {fileID: 0}\n'
             '  m_GameObject: {fileID: %s}\n'
             '  m_Enabled: 1\n'
             '  m_EditorHideFlags: 0\n'
             '  m_Script: {fileID: 11500000, guid: %s, type: 3}\n'
             '  m_Name: \n'
             '  m_EditorClassIdentifier: \n'
             '  arc_angle: 90\n'
             '  radius: 0\n'
             '  invert: 0\n'
             '  offset: {x: 0, y: 0, z: 0}\n'
             '  only_runtime: 0\n' % (fid, go, guid))
    s2 = s.rstrip('\n') + '\n' + block
    open(PF, 'w', encoding='utf-8', newline='').write(s2)
    print('component added, fileID', fid)
    print('braces', s2.count('{'), s2.count('}'))

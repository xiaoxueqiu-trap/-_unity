import re, random

P = r'Assets\Resources\物体\植物\obj_languatou.prefab'
GUID = '1f1113138e9ee2342bde1c6ccf4b58e3'          # SkeletonPartRenderTexture.cs
MAT = '0ebccf423d7ca9a44b87f850dbea5121'           # mat_menghuan

src = open(P, encoding='utf-8').read()
assert src.count('SkeletonPartRenderTexture') == 0, 'already patched?'

t = src

# part renderer component ids (SkeletonPartsRenderer MonoBehaviour) on children "0" and "1"
parts = [
    ('0', '4849738494122435874'),   # back  half
    ('1', '7141515288449126629'),   # front half
]

existing_ids = set(re.findall(r'&(-?\d+)', t))
rnd = random.Random(20241123)

def new_id():
    while True:
        v = rnd.randint(10**17, 9 * 10**17)
        if str(v) not in existing_ids:
            existing_ids.add(str(v))
            return v

blocks = []
for name, sprid in parts:
    # find the GameObject that owns this SkeletonPartsRenderer component
    m = re.search(r'--- !u!114 &' + sprid + r'\nMonoBehaviour:\n(.*?)(?=\n--- |\Z)', t, re.S)
    assert m, 'parts renderer not found ' + sprid
    go = re.search(r'm_GameObject: \{fileID: (-?\d+)\}', m.group(1)).group(1)

    nid = new_id()
    block = f'''--- !u!114 &{nid}
MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {{fileID: 0}}
  m_PrefabInstance: {{fileID: 0}}
  m_PrefabAsset: {{fileID: 0}}
  m_GameObject: {{fileID: {go}}}
  m_Enabled: 0
  m_EditorHideFlags: 0
  m_Script: {{fileID: 11500000, guid: {GUID}, type: 3}}
  m_Name: 
  m_EditorClassIdentifier: 
  color: {{r: 1, g: 1, b: 1, a: 1}}
  maxRenderTextureSize: 1024
  quad: {{fileID: 0}}
  quadMaterial: {{fileID: 2100000, guid: {MAT}, type: 2}}
  renderTexture: {{fileID: 0}}
  targetCamera: {{fileID: 0}}
  texture_size_add: {{x: 0, y: 0, z: 0, w: 0}}
  shaderPasses: 00000000
  partsRenderer: {{fileID: {sprid}}}
'''
    blocks.append((go, nid, block))

# register the new component on each GameObject
for go, nid, block in blocks:
    gm = re.search(r'(--- !u!1 &' + go + r'\nGameObject:\n)(.*?)(?=\n--- |\Z)', t, re.S)
    assert gm, 'gameobject not found ' + go
    body = gm.group(2)
    # insert after the last "- component:" line of m_Component
    comp_lines = list(re.finditer(r'  - component: \{fileID: -?\d+\}\n', body))
    assert comp_lines
    last = comp_lines[-1]
    idx = gm.start(2) + last.end()
    body = body[:last.end()] + f'  - component: {{fileID: {nid}}}\n' + body[last.end():]
    t = t[:gm.start(2)] + body + t[gm.end(2):]

# append new component blocks before the final newline
assert t.endswith('\n')
t = t + ''.join(b[2] for b in blocks)

open(P, 'w', encoding='utf-8', newline='\n').write(t)
print('patched', P)
for go, nid, _ in blocks:
    print('  go', go, '-> component', nid)

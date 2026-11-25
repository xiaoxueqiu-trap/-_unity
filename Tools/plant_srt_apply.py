import os, re, sys, hashlib, zipfile

PLANT_ROOT = r'Assets\Resources\物体\植物'
SRT_GUID = '25e6ceb271c9af848ae53f2af1073d0d'
SKEL_GUIDS = {'d247ba06193faa74d9335f5481b2b56c', 'e075b9a3e08e2f74fbd651c858ab16ed'}
QUAD_MAT = '4c507f887c6274a44a603d96e0eabf2a'

BLOCK = '''--- !u!114 &{id}
MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {{fileID: 0}}
  m_PrefabInstance: {{fileID: 0}}
  m_PrefabAsset: {{fileID: 0}}
  m_GameObject: {{fileID: {go}}}
  m_Enabled: 0
  m_EditorHideFlags: 0
  m_Script: {{fileID: 11500000, guid: {guid}, type: 3}}
  m_Name: 
  m_EditorClassIdentifier: 
  color: {{r: 1, g: 1, b: 1, a: 1}}
  maxRenderTextureSize: 1024
  quad: {{fileID: 0}}
  quadMaterial: {{fileID: 2100000, guid: {mat}, type: 2}}
  renderTexture: {{fileID: 0}}
  targetCamera: {{fileID: 0}}
  texture_size_add: {{x: 0, y: 0, z: 0, w: 0}}
  shaderPasses: 00000000
'''


def go_blocks(text):
    for m in re.finditer(r'--- !u!1 &(-?\d+)\nGameObject:\n(.*?)(?=\n--- |\Z)', text, re.S):
        yield m.group(1), m.start(), m.end(), m.group(2)


def component_guids(text, go_body):
    out = {}
    for c in re.findall(r'component: \{fileID: (-?\d+)\}', go_body):
        mm = re.search(r'--- !u!114 &' + re.escape(c) + r'\nMonoBehaviour:\n(.*?)(?=\n--- |\Z)', text, re.S)
        if mm:
            g = re.search(r'm_Script:\s*\{fileID: \d+, guid: (\w+)', mm.group(1))
            out[c] = g.group(1) if g else None
    return out


def make_id(path, go, used):
    base = int(hashlib.md5((path + '|' + go).encode('utf-8')).hexdigest()[:15], 16)
    cand = base
    while cand in used or cand == 0:
        cand += 1
    used.add(cand)
    return cand


def process(path, text):
    used = set(int(x) for x in re.findall(r'^--- !u!\d+ &(-?\d+)', text, re.M))
    srt_go = None
    spine_gos = []
    for go, start, end, body in go_blocks(text):
        guids = component_guids(text, body)
        if SRT_GUID in guids.values():
            srt_go = go
        if any(g in SKEL_GUIDS for g in guids.values()):
            spine_gos.append((go, start, end, body))
    results = []
    new_text = text
    inserts = []
    for go, start, end, body in spine_gos:
        # re-read body from the current text later; offsets shift only at file end
        new_id = make_id(path, go, used)
        inserts.append((go, new_id))
    if not inserts:
        return text, []
    # add component entries into m_Component lists (from bottom to top to keep offsets)
    edits = []
    for go, new_id in inserts:
        m = re.search(r'--- !u!1 &' + re.escape(go) + r'\nGameObject:\n(.*?)(?=\n--- |\Z)', new_text, re.S)
        body = m.group(1)
        comp_lines = list(re.finditer(r'^  - component: \{fileID: -?\d+\}$', body, re.M))
        if not comp_lines:
            return text, [('ERROR no m_Component', go)]
        last = comp_lines[-1]
        abs_pos = m.start(1) + last.end()
        edits.append((abs_pos, '\n  - component: {fileID: %d}' % new_id, go, new_id))
    for pos, ins, go, new_id in sorted(edits, reverse=True):
        new_text = new_text[:pos] + ins + new_text[pos:]
    # append component blocks
    block_txt = ''
    for go, new_id in inserts:
        block_txt += BLOCK.format(id=new_id, go=go, guid=SRT_GUID, mat=QUAD_MAT)
    if not new_text.endswith('\n'):
        new_text += '\n'
    new_text += block_txt
    return new_text, inserts


if __name__ == '__main__':
    apply = '--apply' in sys.argv
    targets = []
    for dp, dn, fs in os.walk(PLANT_ROOT):
        for f in sorted(fs):
            if f.endswith('.prefab'):
                targets.append(os.path.join(dp, f))
    plans = []
    for p in targets:
        text = open(p, encoding='utf-8').read()
        new_text, inserts = process(p, text)
        if inserts:
            plans.append((p, text, new_text, inserts))
    print(f'prefabs to modify: {len(plans)}')
    for p, _, _, ins in plans:
        print('  ', os.path.relpath(p, PLANT_ROOT), [(g, i) for g, i in ins])
    if not apply:
        print('(dry run)')
        sys.exit(0)
    os.makedirs('Tools/plant_srt_backup', exist_ok=True)
    zpath = 'Tools/plant_srt_backup/prefabs_before.zip'
    with zipfile.ZipFile(zpath, 'w', zipfile.ZIP_DEFLATED) as z:
        for p, old, new, ins in plans:
            zstr = os.path.relpath(p, PLANT_ROOT)
            z.writestr(zstr, old.encode('utf-8'))
            with open(p, 'w', encoding='utf-8', newline='\n') as fh:
                fh.write(new)
    print(f'wrote {len(plans)} prefabs, backup -> {zpath}')

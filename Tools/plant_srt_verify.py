import os, re, zipfile

PLANT_ROOT = r'Assets\Resources\物体\植物'
SRT_GUID = '25e6ceb271c9af848ae53f2af1073d0d'
SKEL_GUIDS = {'d247ba06193faa74d9335f5481b2b56c', 'e075b9a3e08e2f74fbd651c858ab16ed'}

z = zipfile.ZipFile('Tools/plant_srt_backup/prefabs_before.zip')
print('backup entries', len(z.namelist()))

bad = 0
checked = 0
for rel in z.namelist():
    p = os.path.join(PLANT_ROOT, rel)
    old = z.read(rel).decode('utf-8')
    new = open(p, encoding='utf-8').read()
    checked += 1
    # 1) no duplicate anchors
    ids = re.findall(r'^--- !u!\d+ &(-?\d+)', new, re.M)
    if len(ids) != len(set(ids)):
        print('DUP IDS', rel); bad += 1
    # 2) find SRT component blocks
    srt = []
    for m in re.finditer(r'--- !u!114 &(-?\d+)\nMonoBehaviour:\n(.*?)(?=\n--- |\Z)', new, re.S):
        if SRT_GUID in m.group(2):
            srt.append((m.group(1), m.group(2)))
    if len(srt) != 1:
        print('SRT COUNT', rel, len(srt)); bad += 1; continue
    cid, body = srt[0]
    go = re.search(r'm_GameObject: \{fileID: (-?\d+)\}', body).group(1)
    if 'm_Enabled: 0' not in body:
        print('ENABLED?', rel); bad += 1
    # 3) component listed in the GO
    gm = re.search(r'--- !u!1 &' + re.escape(go) + r'\nGameObject:\n(.*?)(?=\n--- |\Z)', new, re.S)
    if not gm:
        print('NO GO', rel, go); bad += 1; continue
    comps = re.findall(r'component: \{fileID: (-?\d+)\}', gm.group(1))
    if cid not in comps:
        print('NOT LISTED', rel); bad += 1
    # 4) that GO is a spine object
    guids = []
    for c in comps:
        mm = re.search(r'--- !u!114 &' + re.escape(c) + r'\nMonoBehaviour:\n(.*?)(?=\n--- |\Z)', new, re.S)
        if mm:
            g = re.search(r'm_Script:\s*\{fileID: \d+, guid: (\w+)', mm.group(1))
            if g: guids.append(g.group(1))
    if not any(g in SKEL_GUIDS for g in guids):
        print('GO NOT SPINE', rel); bad += 1
    # 5) line diff: only additions
    old_lines = old.split('\n'); new_lines = new.split('\n')
    import difflib
    removed = [l for l in difflib.unified_diff(old_lines, new_lines, lineterm='') if l.startswith('-') and not l.startswith('---')]
    if removed:
        print('REMOVED LINES', rel, removed[:3]); bad += 1
print('checked', checked, 'bad', bad)

import os, re, sys, hashlib

PLANT_ROOT = r'Assets\Resources\物体\植物'
SRT_GUID = '25e6ceb271c9af848ae53f2af1073d0d'
SKEL_ANIM_GUID = 'd247ba06193faa74d9335f5481b2b56c'
SKEL_RENDERER_GUID = 'e075b9a3e08e2f74fbd651c858ab16ed'

def analyze(path):
    t = open(path, encoding='utf-8', errors='ignore').read()
    gos = {}
    for m in re.finditer(r'--- !u!1 &(-?\d+)\nGameObject:\n(.*?)(?=\n--- |\Z)', t, re.S):
        body = m.group(2)
        nm = re.search(r'm_Name:\s*(.*)', body)
        comps = re.findall(r'component: \{fileID: (-?\d+)\}', body)
        gos[m.group(1)] = dict(name=nm.group(1).strip() if nm else '?', comps=comps, body=body)
    spines = []
    has_srt = False
    for fid, g in gos.items():
        for c in g['comps']:
            mm = re.search(r'--- !u!114 &' + re.escape(c) + r'\nMonoBehaviour:\n(.*?)(?=\n--- |\Z)', t, re.S)
            if not mm:
                continue
            gd = re.search(r'm_Script:\s*\{fileID: \d+, guid: (\w+)', mm.group(1))
            if not gd:
                continue
            if gd.group(1) == SKEL_ANIM_GUID or gd.group(1) == SKEL_RENDERER_GUID:
                spines.append((fid, g['name'], c))
            if gd.group(1) == SRT_GUID:
                has_srt = True
    return t, gos, spines, has_srt

if __name__ == '__main__':
    rows = []
    for dp, dn, fs in os.walk(PLANT_ROOT):
        for f in sorted(fs):
            if not f.endswith('.prefab'):
                continue
            p = os.path.join(dp, f)
            t, gos, spines, has_srt = analyze(p)
            rows.append((os.path.relpath(p, PLANT_ROOT), len(spines), has_srt,
                         '|'.join(s[1] for s in spines)))
    for r in rows:
        print(f'{r[0]:40s} spineGos={r[1]} srt={r[2]} {r[3]}')
    print('total prefabs', len(rows), 'with srt', sum(1 for r in rows if r[2]))

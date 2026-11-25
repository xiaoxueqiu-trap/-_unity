import os, re, sys, zipfile

ROOT = r'Assets\Resources\物体\植物'
SRT = '25e6ceb271c9af848ae53f2af1073d0d'
OLD = '4c507f887c6274a44a603d96e0eabf2a'
NEW = '0ebccf423d7ca9a44b87f850dbea5121'   # Assets/Resources/着色器/mat_menghuan.mat

def patch(text):
    out = []
    last = 0
    changed = 0
    for m in re.finditer(r'--- !u!114 &-?\d+\nMonoBehaviour:\n(.*?)(?=\n--- |\Z)', text, re.S):
        body = m.group(1)
        if SRT not in body:
            continue
        start = m.start(1)
        new_body = body.replace('quadMaterial: {fileID: 2100000, guid: %s, type: 2}' % OLD,
                                'quadMaterial: {fileID: 2100000, guid: %s, type: 2}' % NEW)
        if new_body != body:
            out.append((start, m.end(1), new_body))
            changed += 1
    for start, end, body in sorted(out, reverse=True):
        text = text[:start] + body + text[end:]
    return text, changed

if __name__ == '__main__':
    apply = '--apply' in sys.argv
    plans = []
    for dp, dn, fs in os.walk(ROOT):
        for f in sorted(fs):
            if not f.endswith('.prefab'):
                continue
            p = os.path.join(dp, f)
            t = open(p, encoding='utf-8').read()
            if SRT not in t:
                continue
            nt, c = patch(t)
            if c:
                plans.append((p, t, nt, c))
    print('prefabs to patch:', len(plans), 'total SRT:', sum(c for _, _, _, c in plans))
    if not apply:
        print('(dry run)')
        raise SystemExit(0)
    os.makedirs('Tools/plant_srt_backup', exist_ok=True)
    zpath = 'Tools/plant_srt_backup/prefabs_before_mat.zip'
    with zipfile.ZipFile(zpath, 'w', zipfile.ZIP_DEFLATED) as z:
        for p, old, new, c in plans:
            z.writestr(os.path.relpath(p, ROOT), old.encode('utf-8'))
            with open(p, 'w', encoding='utf-8', newline='\n') as fh:
                fh.write(new)
    print('patched', len(plans), 'backup ->', zpath)

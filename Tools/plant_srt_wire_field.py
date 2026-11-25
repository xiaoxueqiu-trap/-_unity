import os, re, sys, zipfile

ROOT = r'Assets\Resources\物体\植物'
SRT = '25e6ceb271c9af848ae53f2af1073d0d'


def process(path, text):
    """wire skeletonRenderTexture on the plant script component"""
    srt_id = None
    for m in re.finditer(r'--- !u!114 &(-?\d+)\nMonoBehaviour:\n(.*?)(?=\n--- |\Z)', text, re.S):
        if SRT in m.group(2):
            srt_id = m.group(1)
            break
    if srt_id is None:
        return text, 0, 'no-srt'
    # plant script block: contains plant_prefab and is not the SRT block
    candidates = []
    for m in re.finditer(r'--- !u!114 &(-?\d+)\nMonoBehaviour:\n(.*?)(?=\n--- |\Z)', text, re.S):
        if SRT in m.group(2):
            continue
        if '  plant_prefab:' in m.group(2):
            candidates.append(m)
    if len(candidates) != 1:
        return text, len(candidates), 'candidates=%d' % len(candidates)
    m = candidates[0]
    body = m.group(2)
    if 'skeletonRenderTexture:' in body:
        new_body = re.sub(r'  skeletonRenderTexture: \{fileID: -?\d+\}',
                          '  skeletonRenderTexture: {fileID: %s}' % srt_id, body)
        changed = new_body != body
    else:
        pm = re.search(r'^  plant_prefab: .*$', body, re.M)
        assert pm
        new_body = body[:pm.end()] + '\n  skeletonRenderTexture: {fileID: %s}' % srt_id + body[pm.end():]
        changed = True
    if not changed:
        return text, 1, 'already'
    text = text[:m.start(2)] + new_body + text[m.end(2):]
    return text, 1, 'ok'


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
            nt, n, st = process(p, t)
            if st == 'ok':
                plans.append((p, t, nt))
            elif st != 'already':
                print('SKIP', os.path.relpath(p, ROOT), st)
    print('prefabs to wire:', len(plans))
    if not apply:
        print('(dry run)')
        raise SystemExit(0)
    with zipfile.ZipFile('Tools/plant_srt_backup/prefabs_before_wire.zip', 'w', zipfile.ZIP_DEFLATED) as z:
        for p, old, new in plans:
            z.writestr(os.path.relpath(p, ROOT), old.encode('utf-8'))
            with open(p, 'w', encoding='utf-8', newline='\n') as fh:
                fh.write(new)
    print('wired', len(plans))

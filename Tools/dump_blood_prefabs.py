import re, sys

def dump(path):
    t = open(path, encoding='utf-8', errors='ignore').read()
    objs = {}
    for m in re.finditer(r'--- !u!(\d+) &(-?\d+)\n(\w+):\n(.*?)(?=\n--- |\Z)', t, re.S):
        objs[m.group(2)] = (m.group(3), m.group(4))
    print('=' * 90)
    print(path)
    # GameObject -> components
    go_comps = {}
    for fid, (cls, body) in objs.items():
        if cls == 'GameObject':
            go_comps[fid] = re.findall(r'- component:\s*\{fileID:\s*(-?\d+)\}', body)
    # transform parent
    for fid, (cls, body) in objs.items():
        if cls != 'Transform':
            continue
        go = re.search(r'm_GameObject:\s*\{fileID:\s*(-?\d+)\}', body)
        fa = re.search(r'm_Father:\s*\{fileID:\s*(-?\d+)\}', body)
        lp = re.search(r'm_LocalPosition:\s*\{([^}]+)\}', body)
        ls = re.search(r'm_LocalScale:\s*\{([^}]+)\}', body)
        name = ''
        if go and go.group(1) in objs:
            nm = re.search(r'm_Name:\s*(.*)', objs[go.group(1)][1])
            name = nm.group(1).strip() if nm else ''
        parent = ''
        if fa and fa.group(1) in objs:
            pg = re.search(r'm_GameObject:\s*\{fileID:\s*(-?\d+)\}', objs[fa.group(1)][1])
            if pg and pg.group(1) in objs:
                nm = re.search(r'm_Name:\s*(.*)', objs[pg.group(1)][1])
                parent = nm.group(1).strip() if nm else ''
        comps = []
        if go:
            for cid in go_comps.get(go.group(1), []):
                if cid in objs:
                    comps.append(objs[cid][0])
        print('TF %-20s pos=%-22s scale=%-18s parent=%-16s comps=%s' % (
            name, lp.group(1) if lp else '?', ls.group(1) if ls else '?', parent or 'ROOT', comps))
    # MonoBehaviour fields (mask/white_mask/...)
    for fid, (cls, body) in objs.items():
        if cls == 'MonoBehaviour':
            g = re.search(r'm_Script:\s*\{fileID: \d+, guid: (\w+)', body)
            keys = re.findall(r'^  (\w+): \{fileID: (-?\d+)\}', body, re.M)
            if keys:
                print('MB', fid, 'script', g.group(1) if g else '?', keys)

for p in sys.argv[1:]:
    dump(p)

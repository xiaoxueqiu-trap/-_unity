import re, sys

def hierarchy(path):
    t = open(path, encoding='utf-8', errors='ignore').read()
    name = {}
    for m in re.finditer(r'--- !u!1 &(-?\d+)\nGameObject:\n(.*?)(?=\n--- |\Z)', t, re.S):
        nm = re.search(r'm_Name:\s*(.*)', m.group(2))
        name[m.group(1)] = nm.group(1).strip() if nm else '?'
    trs = {}
    for m in re.finditer(r'--- !u!4 &(-?\d+)\nTransform:\n(.*?)(?=\n--- |\Z)', t, re.S):
        body = m.group(2)
        go = re.search(r'm_GameObject:\s*\{fileID: (-?\d+)', body)
        father = re.search(r'm_Father:\s*\{fileID: (-?\d+)', body)
        kids = re.findall(r'- \{fileID: (-?\d+)\}', body)
        trs[m.group(1)] = dict(go=go.group(1) if go else None, father=father.group(1) if father else None, kids=kids)

    def walk(fid, depth=0):
        tr = trs.get(fid)
        if not tr:
            print('  ' * depth + f'<stripped/prefab {fid}>')
            return
        print('  ' * depth + f'{name.get(tr["go"], "?")}  [tr {fid}]')
        for k in tr['kids']:
            walk(k, depth + 1)

    roots = [fid for fid, tr in trs.items() if tr['father'] in (None, '0')]
    for r in roots:
        walk(r)

if __name__ == '__main__':
    hierarchy(sys.argv[1])

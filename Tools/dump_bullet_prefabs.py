import os, re

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass

def parse(s):
    lines = s.split('\n')
    starts = [i for i, l in enumerate(lines) if l.startswith('--- !u!')]
    blocks = {}
    order = []
    for idx, st in enumerate(starts):
        en = starts[idx + 1] if idx + 1 < len(starts) else len(lines)
        m = re.match(r'--- !u!(\d+) &(-?\d+)( stripped)?', lines[st])
        if m:
            blocks[m.group(2)] = (int(m.group(1)), bool(m.group(3)), '\n'.join(lines[st:en]))
            order.append(m.group(2))
    return blocks, order

def ref(bt, key):
    m = re.search(r'^\s*' + re.escape(key) + r':\s*\{fileID:\s*(-?\d+)\}', bt, re.M)
    return m.group(1) if m else None

def children(b, tid):
    m = re.search(r'm_Children:\s*\n((?:[ \t]*-[ \t]*\{fileID:[ \t]*-?\d+\}[ \t]*\n)*)', b[tid][2])
    return re.findall(r'-\s*\{fileID:\s*(-?\d+)\}', m.group(1)) if m else []

def go(b, tid):
    return ref(b[tid][2], 'm_GameObject')

def comps(b, gid):
    m = re.search(r'm_Component:\s*\n((?:[ \t]*-[ \t]*component:[ \t]*\{fileID:[ \t]*-?\d+\}[ \t]*\n)*)', b[gid][2])
    return re.findall(r'component:\s*\{fileID:\s*(-?\d+)\}', m.group(1)) if m else []

def name_of(b, gid):
    m = re.search(r'^\s*m_Name:\s*(.*)$', b[gid][2], re.M)
    return m.group(1).strip() if m else '?'

CLASS = {1: 'GO', 4: 'T', 23: 'MeshR', 33: 'MF', 65: 'Box', 114: 'MB', 210: 'SG', 212: 'SR', 1001: 'PI'}

root = r'Assets\Resources\物体\子弹'
for f in sorted(os.listdir(root)):
    if not f.endswith('.prefab'):
        continue
    s = read(os.path.join(root, f))
    blocks, order = parse(s)
    roots = []
    for fid in order:
        cid, st, bt = blocks[fid]
        if cid == 4 and not st and ref(bt, 'm_Father') == '0':
            roots.append(fid)
    print('=====', f, 'roots', len(roots))
    def walk(t, depth):
        g = go(blocks, t)
        if g and g in blocks:
            cs = [CLASS.get(blocks[c][0], str(blocks[c][0])) for c in comps(blocks, g)]
            nm = name_of(blocks, g)
        else:
            cs = ['STRIPPED']
            nm = '?'
        print('  ' * depth + '%s %s %s' % (t, nm, cs))
        for c in children(blocks, t):
            walk(c, depth + 1)
    for r in roots[:1]:
        walk(r, 0)

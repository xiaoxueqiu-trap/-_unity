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

def children(blocks, tid):
    m = re.search(r'm_Children:\s*\n((?:[ \t]*-[ \t]*\{fileID:[ \t]*-?\d+\}[ \t]*\n)*)', blocks[tid][2])
    return re.findall(r'-\s*\{fileID:\s*(-?\d+)\}', m.group(1)) if m else []

def go(blocks, tid):
    return ref(blocks[tid][2], 'm_GameObject')

def name(blocks, goid):
    m = re.search(r'^\s*m_Name:\s*(.*)$', blocks[goid][2], re.M)
    return m.group(1).strip() if m else '?'

def comps(blocks, goid):
    m = re.search(r'm_Component:\s*\n((?:[ \t]*-[ \t]*component:[ \t]*\{fileID:[ \t]*-?\d+\}[ \t]*\n)*)', blocks[goid][2])
    return re.findall(r'component:\s*\{fileID:\s*(-?\d+)\}', m.group(1)) if m else []

root = r'Assets\Resources\物体\僵尸'
for dp, dn, fs in os.walk(root):
    for f in sorted(fs):
        if not f.endswith('.prefab') or not f.startswith('obj_'):
            continue
        p = os.path.join(dp, f)
        s = read(p)
        blocks, order = parse(s)
        # 找 zombie 组件：脚本名包含 zombie_normal 子类的 guid 太麻烦，这里直接找有 sorting_group/main 字段的 MonoBehaviour
        zmono = None
        for fid in order:
            cid, stripped, bt = blocks[fid]
            if cid == 114 and not stripped and 'sorting_group:' in bt and 'main:' in bt:
                zmono = fid
                break
        print('==', f, 'zmono', zmono)
        if not zmono:
            continue
        main_id = ref(blocks[zmono][2], 'main')
        print('   main', main_id, name(blocks, go(blocks, main_id)))
        for ch in children(blocks, main_id)[:6]:
            g = go(blocks, ch)
            if g is None or g not in blocks:
                print('     child', ch, 'STRIPPED')
                continue
            cs = [blocks[c][0] for c in comps(blocks, g)]
            print('     child', ch, name(blocks, g), cs)
        print('   sorting_group', ref(blocks[zmono][2], 'sorting_group'), 'skel', ref(blocks[zmono][2], 'skeletonAnimation'))
        # 嵌套 prefab 实例
        for fid in order:
            cid, stripped, bt = blocks[fid]
            if cid == 1001:
                src = re.search(r'm_SourcePrefab: \{fileID: 100100000, guid: ([0-9a-f]{32})', bt)
                nm = re.findall(r'propertyPath: m_Name\n\s*value: (.*)', bt)
                act = re.findall(r'propertyPath: m_IsActive\n\s*value: (\d)', bt)
                par = re.search(r'm_TransformParent: \{fileID: (-?\d+)\}', bt)
                print('   nested', fid, src.group(1) if src else '?', nm[:1], 'active=', act[:1], 'parent', par.group(1) if par else '?')

import os, re, struct

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass

def parse(s):
    """返回 blocks: fileID -> (classId, text)"""
    blocks = {}
    lines = s.split('\n')
    starts = [i for i, l in enumerate(lines) if l.startswith('--- !u!')]
    for idx, st in enumerate(starts):
        en = starts[idx + 1] if idx + 1 < len(starts) else len(lines)
        head = lines[st]
        m = re.match(r'--- !u!(\d+) &(-?\d+)', head)
        if not m:
            continue
        cid, fid = int(m.group(1)), m.group(2)
        blocks[fid] = (cid, '\n'.join(lines[st:en]))
    return blocks

def ref(block_text, key):
    m = re.search(r'^\s*' + re.escape(key) + r':\s*\{fileID:\s*(-?\d+)\}', block_text, re.M)
    return m.group(1) if m else None

def children(blocks, tid):
    cid, t = blocks[tid]
    m = re.search(r'm_Children:\s*\n((?:\s*-\s*\{fileID:\s*-?\d+\}\s*\n)*)', t)
    if not m:
        return []
    return re.findall(r'-\s*\{fileID:\s*(-?\d+)\}', m.group(1))

def go_of(blocks, tid):
    cid, t = blocks[tid]
    return ref(t, 'm_GameObject')

def comps_of_go(blocks, go):
    cid, t = blocks[go]
    m = re.search(r'm_Component:\s*\n((?:\s*-\s*component:\s*\{fileID:\s*-?\d+\}\s*\n)*)', t)
    if not m:
        return []
    return re.findall(r'component:\s*\{fileID:\s*(-?\d+)\}', m.group(1))

def name_of_go(blocks, go):
    cid, t = blocks[go]
    m = re.search(r'm_Name:\s*(.*)', t)
    return m.group(1).strip() if m else '?'

if __name__ == '__main__':
    p = None
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if 'obj_languatou.prefab' in fs:
            p = os.path.join(dp, 'obj_languatou.prefab')
    s = read(p)
    blocks = parse(s)
    # 找植物脚本组件
    plant_guid = None
    meta = p.replace('.prefab', '.cs.meta')
    for dp, dn, fs in os.walk(r'Assets\Resources\物体\植物'):
        if 'Event_languatou.cs.meta' in fs:
            meta = os.path.join(dp, 'Event_languatou.cs.meta')
    m = re.search(r'guid:\s*([0-9a-f]{32})', read(meta))
    plant_guid = m.group(1)
    mono = None
    for fid, (cid, t) in blocks.items():
        if cid == 114 and plant_guid in t:
            mono = fid
            break
    print('plant mono', mono)
    main_id = ref(blocks[mono][1], 'main')
    print('main', main_id, name_of_go(blocks, go_of(blocks, main_id)))
    mc = children(blocks, main_id)[0]
    print('main_child', mc, name_of_go(blocks, go_of(blocks, mc)))
    goc = go_of(blocks, mc)
    for c in comps_of_go(blocks, goc):
        print('   comp', c, blocks[c][0], 'SortingGroup' if blocks[c][0] == 210 else '')
    for ch in children(blocks, mc):
        go = go_of(blocks, ch)
        print('   child', ch, name_of_go(blocks, go), [blocks[c][0] for c in comps_of_go(blocks, go)])
    # 当前 sorting_group
    sg = ref(blocks[mono][1], 'sorting_group')
    print('sorting_group', sg)

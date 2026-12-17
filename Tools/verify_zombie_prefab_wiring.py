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

def tf_of_go(b, goid):
    for fid, (cid, st, bt) in b.items():
        if cid == 4 and ref(bt, 'm_GameObject') == goid:
            return fid
    return None

SA_GUID = 'd247ba06193faa74d9335f5481b2b56c'
root = r'Assets\Resources\物体\僵尸'

# 僵尸脚本 guid
zg = {}
for dp, dn, fs in os.walk(root):
    for f in fs:
        if f.endswith('.cs.meta'):
            s = read(os.path.join(dp, f))
            m = re.search(r'guid:\s*([0-9a-f]{32})', s)
            if m:
                zg[m.group(1)] = f[:-8]

issues = []
count = 0
for dp, dn, fs in os.walk(root):
    for f in sorted(fs):
        if not f.endswith('.prefab') or not f.startswith('obj_'):
            continue
        p = os.path.join(dp, f)
        s = read(p)
        blocks, order = parse(s)
        z = None
        for fid in order:
            cid, st, bt = blocks[fid]
            if cid == 114 and not st and 'sorting_group:' in bt and 'main:' in bt:
                z = fid
                break
        if not z:
            continue
        count += 1
        bt = blocks[z][2]
        zgo = re.search(r'^\s*m_GameObject:\s*\{fileID:\s*(-?\d+)\}', bt, re.M).group(1)
        ztf = tf_of_go(blocks, zgo)
        root_ch = children(blocks, ztf)
        expected_main = root_ch[0] if root_ch else None
        main = ref(bt, 'main')
        if main != expected_main:
            issues.append((f, 'main %s expected %s' % (main, expected_main)))
        if not main or main not in blocks:
            continue
        mc = ref(bt, 'main_child')
        ch = children(blocks, main)
        expected_mc = ch[0] if ch else None
        if mc != expected_mc:
            issues.append((f, 'main_child %s expected %s' % (mc, expected_mc)))
        # sorting_group: bengji 特例
        sg = ref(bt, 'sorting_group')
        if f == 'obj_bengji.prefab':
            gch = children(blocks, mc) if mc in blocks else []
            exp_sg = None
            if len(gch) > 1:
                g2 = go(blocks, gch[1])
                for c in comps(blocks, g2):
                    if blocks[c][0] == 210:
                        exp_sg = c
            if sg != exp_sg:
                issues.append((f, 'sorting_group %s expected %s' % (sg, exp_sg)))
        else:
            mg = go(blocks, main)
            exp_sg = None
            for c in comps(blocks, mg):
                if blocks[c][0] == 210:
                    exp_sg = c
            if sg != exp_sg:
                issues.append((f, 'sorting_group %s expected %s' % (sg, exp_sg)))
        # renderer / skeletonAnimation
        if mc and mc in blocks:
            mcg = go(blocks, mc)
            r = ref(bt, '_renderer')
            if not r or r not in blocks or blocks[r][0] not in (23, 212):
                issues.append((f, '_renderer bad %s' % r))
            sa = ref(bt, 'skeletonAnimation')
            if not sa or sa not in blocks or SA_GUID not in blocks[sa][2]:
                issues.append((f, 'skeletonAnimation bad %s' % sa))

print('zombie prefabs checked:', count)
for x in issues:
    print('  ', x)

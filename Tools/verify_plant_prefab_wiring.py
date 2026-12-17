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
        m = re.match(r'--- !u!(\d+) &(-?\d+)', lines[st])
        if not m:
            continue
        fid = m.group(2)
        blocks[fid] = (int(m.group(1)), '\n'.join(lines[st:en]))
        order.append(fid)
    return blocks, order

def ref(bt, key):
    m = re.search(r'^\s*' + re.escape(key) + r':\s*\{fileID:\s*(-?\d+)\}', bt, re.M)
    return m.group(1) if m else None

root = r'Assets\Resources\物体\植物'
SA_GUID = 'd247ba06193faa74d9335f5481b2b56c'
script_guid = {}
for dp, dn, fs in os.walk(root):
    for f in fs:
        if f.endswith('.cs.meta'):
            s = read(os.path.join(dp, f))
            m = re.search(r'guid:\s*([0-9a-f]{32})', s)
            if m:
                script_guid[m.group(1)] = f[:-8]

problems = []
checked = 0
for dp, dn, fs in os.walk(root):
    for f in sorted(fs):
        if not f.endswith('.prefab'):
            continue
        p = os.path.join(dp, f)
        s = read(p)
        blocks, order = parse(s)
        pm = None
        for fid in order:
            cid, bt = blocks[fid]
            if cid == 114:
                m = re.search(r'm_Script: \{fileID: 11500000, guid: ([0-9a-f]{32})', bt)
                if m and script_guid.get(m.group(1), '').startswith('Event_'):
                    pm = fid
                    break
        if not pm:
            continue
        bt = blocks[pm][1]
        if 'main_child:' not in bt:
            continue
        checked += 1
        mc = ref(bt, 'main_child')
        r = ref(bt, '_renderer')
        sa = ref(bt, 'skeletonAnimation')
        main = ref(bt, 'main')
        sg = ref(bt, 'sorting_group')
        if mc in (None, '0'):
            problems.append((f, 'main_child missing'))
        else:
            if mc not in blocks:
                problems.append((f, 'main_child block missing'))
        if main in (None, '0'):
            problems.append((f, 'main missing'))
        if sg in (None, '0'):
            problems.append((f, 'sorting_group missing'))
        if r:
            if r not in blocks or blocks[r][0] not in (23, 212):
                problems.append((f, '_renderer invalid %s' % r))
        if sa:
            if sa not in blocks or SA_GUID not in blocks[sa][1]:
                problems.append((f, 'skeletonAnimation invalid %s' % sa))
print('checked plant prefabs:', checked, 'problems:', len(problems))
for x in problems:
    print('  ', x)

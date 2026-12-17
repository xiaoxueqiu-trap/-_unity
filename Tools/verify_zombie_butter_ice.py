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
    for idx, st in enumerate(starts):
        en = starts[idx + 1] if idx + 1 < len(starts) else len(lines)
        m = re.match(r'--- !u!(\d+) &(-?\d+)( stripped)?', lines[st])
        if m:
            blocks[m.group(2)] = (int(m.group(1)), bool(m.group(3)), '\n'.join(lines[st:en]))
    return blocks

def ref(bt, key):
    m = re.search(r'^\s*' + re.escape(key) + r':\s*\{fileID:\s*(-?\d+)\}', bt, re.M)
    return m.group(1) if m else None

BUTTER = '5370f855c4d6bd749bd8f61596aa7c15'
ICE = '1226cc826d615cf449a69042613bb947'
root = r'Assets\Resources\物体\僵尸'
issues = []
for dp, dn, fs in os.walk(root):
    for f in sorted(fs):
        if not f.endswith('.prefab') or not f.startswith('obj_'):
            continue
        s = read(os.path.join(dp, f))
        if 'main_child:' not in s:
            continue
        blocks = parse(s)
        mono = None
        for fid, (cid, st, bt) in blocks.items():
            if cid == 114 and not st and 'main:' in bt and 'sorting_group:' in bt:
                mono = bt
                break
        for key, guid, nm in [('butter_hat', BUTTER, 'Cornpult_butter_splat'), ('ice_shadow', ICE, 'icetrap')]:
            v = ref(mono, key)
            if not v or v not in blocks:
                issues.append((f, key, 'missing field/transform', v))
                continue
            cid, st, bt = blocks[v]
            ok = False
            if st:
                ok = guid in bt
            else:
                # 普通子物体：看 GO 名字
                g = ref(bt, 'm_GameObject')
                if g and g in blocks:
                    m = re.search(r'^\s*m_Name:\s*(.*)$', blocks[g][2], re.M)
                    ok = bool(m and m.group(1).strip() == nm)
            if not ok:
                issues.append((f, key, 'wrong target', v))

print('issues:', len(issues))
for x in issues:
    print('  ', x)

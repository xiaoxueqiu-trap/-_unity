import os, re

def read(p):
    b = open(p, 'rb').read()
    bom = b[:3] == b'\xef\xbb\xbf'
    try:
        s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
    except Exception:
        s = b.decode('gb18030'); enc = 'gb18030'
    sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
    return s.replace('\r\n', '\n').replace('\r', '\n'), enc, bom, sep

def write(p, t, enc, bom, sep):
    out = t.replace('\n', sep)
    data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
    if bom and enc == 'utf-8-sig':
        data = b'\xef\xbb\xbf' + data
    open(p, 'wb').write(data)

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

SA_GUID = 'd247ba06193faa74d9335f5481b2b56c'
BUTTER_GUID = '5370f855c4d6bd749bd8f61596aa7c15'
BUTTER_SRC_T = '5837860284288477502'
ICE_GUID = '1226cc826d615cf449a69042613bb947'
ICE_SRC_T = '3626078405796881080'
root = r'Assets\Resources\物体\僵尸'

# 脚本 guid → 源码
script_guid = {}
script_src = {}
for dp, dn, fs in os.walk(root):
    for f in fs:
        if f.endswith('.cs.meta'):
            s, _, _, _ = read(os.path.join(dp, f))
            m = re.search(r'guid:\s*([0-9a-f]{32})', s)
            if m:
                script_guid[m.group(1)] = f[:-8]
        if f.endswith('.cs'):
            s, _, _, _ = read(os.path.join(dp, f))
            script_src[f[:-3]] = s

wired = 0
issues = []
for dp, dn, fs in os.walk(root):
    for f in sorted(fs):
        if not f.endswith('.prefab'):
            continue
        p = os.path.join(dp, f)
        t, enc, bom, sep = read(p)
        blocks, order = parse(t)

        zmono = None
        zname = None
        for fid in order:
            cid, stripped, bt = blocks[fid]
            if cid == 114 and not stripped:
                m = re.search(r'm_Script: \{fileID: 11500000, guid: ([0-9a-f]{32})', bt)
                if m:
                    nm = script_guid.get(m.group(1))
                    if nm and ': zombie_normal' in script_src.get(nm, ''):
                        zmono = fid
                        zname = nm
                        break
        if not zmono:
            continue

        bt = blocks[zmono][2]
        main_id = ref(bt, 'main')
        if not main_id or main_id == '0':
            issues.append((f, 'main missing'))
            continue
        ch = children(blocks, main_id)
        if not ch:
            issues.append((f, 'main no children'))
            continue
        mc = ch[0]
        mc_go = go(blocks, mc)
        mc_comps = comps(blocks, mc_go)

        # _renderer: MeshRenderer / SpriteRenderer on main_child
        r_id = None
        for c in mc_comps:
            if blocks[c][0] == 23:
                r_id = c
                break
        if not r_id:
            for c in mc_comps:
                if blocks[c][0] == 212:
                    r_id = c
                    break
        # skeletonAnimation
        sa_id = None
        for c in mc_comps:
            if blocks[c][0] == 114 and SA_GUID in blocks[c][2]:
                sa_id = c
                break

        # butter/ice
        butter_id = ice_id = None
        if f == 'obj_bengji.prefab':
            gc = children(blocks, mc)
            if len(gc) > 1:
                second = gc[1]
                second_go = go(blocks, second)
                # 找 second 下面的子物体名
                for gch in children(blocks, second):
                    gch_go = go(blocks, gch)
                    nm = name_of(blocks, gch_go) if gch_go else ''
                    if nm == 'Cornpult_butter_splat':
                        butter_id = gch
                    elif nm == 'icetrap':
                        ice_id = gch
                # sorting_group = second 上的 SortingGroup
                sg_id = None
                for c in comps(blocks, second_go):
                    if blocks[c][0] == 210:
                        sg_id = c
                        break
                if sg_id and ref(bt, 'sorting_group') == '0':
                    bt = re.sub(r'^(\s*)sorting_group: \{fileID: 0\}',
                                r'\g<1>sorting_group: {fileID: %s}' % sg_id, bt, flags=re.M)
        else:
            for fid in order:
                cid, stripped, btt = blocks[fid]
                if cid != 4 or not stripped:
                    continue
                if BUTTER_GUID in btt and BUTTER_SRC_T in btt and butter_id is None:
                    butter_id = fid
                if ICE_GUID in btt and ICE_SRC_T in btt and ice_id is None:
                    ice_id = fid

        if not butter_id:
            issues.append((f, 'butter_hat transform not found'))
        if not ice_id:
            issues.append((f, 'ice_shadow transform not found'))
        if not r_id:
            issues.append((f, '_renderer not found'))
        if not sa_id:
            issues.append((f, 'skeletonAnimation not found'))

        # 构造新字段行（插在 main: 之后）
        ins = []
        if 'main_child:' not in bt:
            ins.append('  main_child: {fileID: %s}' % mc)
        if r_id and '_renderer:' not in bt:
            ins.append('  _renderer: {fileID: %s}' % r_id)
        if butter_id and 'butter_hat:' not in bt:
            ins.append('  butter_hat: {fileID: %s}' % butter_id)
        if ice_id and 'ice_shadow:' not in bt:
            ins.append('  ice_shadow: {fileID: %s}' % ice_id)

        if ins:
            out = []
            for l in bt.split('\n'):
                out.append(l)
                if re.match(r'^\s*main: \{fileID:', l):
                    out.extend(ins)
            bt = '\n'.join(out)

        if sa_id:
            bt = re.sub(r'^(\s*)skeletonAnimation: \{fileID: 0\}',
                        r'\g<1>skeletonAnimation: {fileID: %s}' % sa_id, bt, flags=re.M)

        t = t.replace(blocks[zmono][2], bt, 1)
        write(p, t, enc, bom, sep)
        wired += 1

print('zombie prefabs wired:', wired)
for x in issues:
    print('  issue:', x)

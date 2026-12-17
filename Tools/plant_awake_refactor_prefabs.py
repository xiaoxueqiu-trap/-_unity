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
        m = re.match(r'--- !u!(\d+) &(-?\d+)', lines[st])
        if not m:
            continue
        fid = m.group(2)
        blocks[fid] = (int(m.group(1)), '\n'.join(lines[st:en]))
        order.append(fid)
    return blocks, order, lines, starts

def ref(bt, key):
    m = re.search(r'^\s*' + re.escape(key) + r':\s*\{fileID:\s*(-?\d+)\}', bt, re.M)
    return m.group(1) if m else None

def children(blocks, tid):
    t = blocks[tid][1]
    m = re.search(r'm_Children:\s*\n((?:[ \t]*-[ \t]*\{fileID:[ \t]*-?\d+\}[ \t]*\n)*)', t)
    if not m:
        return []
    return re.findall(r'-\s*\{fileID:\s*(-?\d+)\}', m.group(1))

def go_of(blocks, tid):
    return ref(blocks[tid][1], 'm_GameObject')

def comps_of_go(blocks, go):
    t = blocks[go][1]
    m = re.search(r'm_Component:\s*\n((?:[ \t]*-[ \t]*component:[ \t]*\{fileID:[ \t]*-?\d+\}[ \t]*\n)*)', t)
    if not m:
        return []
    return re.findall(r'component:\s*\{fileID:\s*(-?\d+)\}', m.group(1))

SA_GUID = 'd247ba06193faa74d9335f5481b2b56c'
root = r'Assets\Resources\物体\植物'

# 脚本 guid → 脚本名
script_guid = {}
script_src = {}
for dp, dn, fs in os.walk(root):
    for f in fs:
        if f.endswith('.cs.meta'):
            s, _, _, _ = read(os.path.join(dp, f))
            m = re.search(r'guid:\s*([0-9a-f]{32})', s)
            if m:
                script_guid[m.group(1)] = f[:-8]  # remove .cs.meta
        if f.endswith('.cs'):
            s, _, _, _ = read(os.path.join(dp, f))
            script_src[f[:-3]] = s

report = []
for dp, dn, fs in os.walk(root):
    for f in sorted(fs):
        if not f.endswith('.prefab'):
            continue
        p = os.path.join(dp, f)
        t, enc, bom, sep = read(p)
        blocks, order, lines, starts = parse(t)

        # 找植物组件：MonoBehaviour 且 m_Script guid 属于某个 plantparent 脚本
        plant_mono = None
        plant_name = None
        for fid in order:
            cid, bt = blocks[fid]
            if cid != 114:
                continue
            m = re.search(r'm_Script: \{fileID: 11500000, guid: ([0-9a-f]{32})', bt)
            if not m:
                continue
            nm = script_guid.get(m.group(1))
            if nm and 'plantparent' in script_src.get(nm, ''):
                plant_mono = fid
                plant_name = nm
                break
        if not plant_mono:
            continue

        src = script_src.get(plant_name, '')
        want_renderer = '_renderer' in src and re.search(r'\b(Renderer|SpriteRenderer) _renderer;', src)
        renderer_is_sprite = 'SpriteRenderer _renderer;' in src
        want_sa = 'SkeletonAnimation skeletonAnimation;' in src

        cid, bt = blocks[plant_mono]
        main_id = ref(bt, 'main')
        if main_id in (None, '0'):
            report.append((f, 'main missing'))
            continue
        ch = children(blocks, main_id)
        if not ch:
            report.append((f, 'main no children'))
            continue
        mc = ch[0]
        go = go_of(blocks, mc)
        comps = comps_of_go(blocks, go)

        r_id = None
        if want_renderer:
            want_cid = 212 if renderer_is_sprite else 23
            for c in comps:
                if blocks[c][0] == want_cid:
                    r_id = c
                    break
            if not r_id:
                report.append((f, 'renderer not found on main_child'))
        sa_id = None
        if want_sa:
            for c in comps:
                if blocks[c][0] == 114 and SA_GUID in blocks[c][1]:
                    sa_id = c
                    break
            if not sa_id:
                report.append((f, 'skeletonAnimation not found on main_child'))

        # 准备插入行
        ins = []
        if 'main_child:' not in bt:
            ins.append('  main_child: {fileID: %s}' % mc)
        if r_id and '_renderer:' not in bt:
            ins.append('  _renderer: {fileID: %s}' % r_id)
        if sa_id and 'skeletonAnimation:' not in bt:
            ins.append('  skeletonAnimation: {fileID: %s}' % sa_id)

        if not ins:
            continue

        # 插入到 main: 行后面
        block_lines = bt.split('\n')
        out = []
        for l in block_lines:
            out.append(l)
            if re.match(r'^\s*main: \{fileID:', l):
                out.extend(ins)
        new_bt = '\n'.join(out)
        t = t.replace(bt, new_bt, 1)

        # obj_languatou：sorting_group 原为 0，补上（main_child.GetChild(1) 上的 SortingGroup）
        if f == 'obj_languatou.prefab' and ref(new_bt, 'sorting_group') == '0':
            grandchildren = children(blocks, mc)
            if len(grandchildren) > 1:
                g1 = grandchildren[1]
                for c in comps_of_go(blocks, go_of(blocks, g1)):
                    if blocks[c][0] == 210:
                        new_bt2 = re.sub(r'^(\s*)sorting_group: \{fileID: 0\}',
                                         r'\g<1>sorting_group: {fileID: %s}' % c, new_bt, flags=re.M)
                        t = t.replace(new_bt, new_bt2, 1)
                        report.append((f, 'sorting_group wired -> %s' % c))
                        break

        write(p, t, enc, bom, sep)

print('plant prefabs processed, issues:')
for r in report:
    print('  ', r)

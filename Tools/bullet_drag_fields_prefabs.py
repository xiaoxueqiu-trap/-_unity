import os, re, shutil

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

root = r'Assets\Resources\物体\子弹'
bak = r'Tools\BeforeBulletDragFields'

# ---- 0) 给具体子弹的 bullet_list / bullet_part 加 [SerializeField] ----
concrete = ['Event_baozi.cs', 'Event_basketball.cs', 'Event_bean.cs', 'Event_boss_bean.cs',
            'Event_butter.cs', 'Event_corn.cs', 'Event_jianci_bullet.cs', 'Event_juanxincai.cs',
            'Event_melom.cs', 'Event_star.cs', 'Event_wintermelom.cs']
for f in concrete:
    p = os.path.join(root, f)
    t, enc, bom, sep = read(p)
    t2 = re.sub(r'^([ \t]*)private GameObject\[\] bullet_list', r'\1[SerializeField] private GameObject[] bullet_list', t, flags=re.M)
    t2 = re.sub(r'^([ \t]*)private Transform bullet_part;', r'\1[SerializeField] private Transform bullet_part;', t2, flags=re.M)
    if t2 != t:
        write(p, t2, enc, bom, sep)
        print('serialize attrs:', f)

# ---- 1) prefab helpers ----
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

def tf_of_go(b, gid):
    for fid, (cid, st, bt) in b.items():
        if cid == 4 and not st and ref(bt, 'm_GameObject') == gid:
            return fid
    return None

# guid -> script class name for bullet scripts
guids = {}
for f in os.listdir(root):
    if f.endswith('.cs.meta'):
        s, _, _, _ = read(os.path.join(root, f))
        m = re.search(r'guid:\s*([0-9a-f]{32})', s)
        if m:
            guids[m.group(1)] = f[:-8]
print('bullet script guids:', len(guids))

def yaml_list(name, ids):
    if not ids:
        return '  %s: []' % name
    out = ['  %s:' % name]
    for i in ids:
        out.append('  - {fileID: %s}' % i)
    return '\n'.join(out)

prefab_script = {}   # prefab -> script class name
for f in sorted(os.listdir(root)):
    if not f.endswith('.prefab'):
        continue
    p = os.path.join(root, f)
    t, enc, bom, sep = read(p)
    blocks, order = parse(t)

    # 找子弹组件
    zmono = None; zscript = None; zgo = None
    for fid in order:
        cid, st, bt = blocks[fid]
        if cid == 114 and not st:
            m = re.search(r'm_Script: \{fileID: 11500000, guid: ([0-9a-f]{32})', bt)
            if m and m.group(1) in guids:
                zmono = fid; zscript = guids[m.group(1)]
                zgo = ref(bt, 'm_GameObject')
                break
    assert zmono, f
    prefab_script[f] = zscript
    zt = tf_of_go(blocks, zgo)
    zbt = blocks[zmono][2]

    # 读取改前的源码（备份），提取 Awake 里的索引
    src, _, _, _ = read(os.path.join(bak, zscript + '.cs'))
    m = re.search(r'^\s*main = transform\.GetChild\((\d+)\);', src, re.M)
    main_idx = int(m.group(1)) if m else 0
    m = re.search(r'^\s*(?:spriteRenderer|main_sprite) = main\.GetChild\((\d+)\)\.GetComponent<SpriteRenderer>\(\);', src, re.M)
    sprite_idx = int(m.group(1)) if m else None
    bullet_list_idx = {}
    for mm in re.finditer(r'^\s*bullet_list\[(\d+)\] = main\.GetChild\((\d+)\)\.gameObject;', src, re.M):
        bullet_list_idx[int(mm.group(1))] = int(mm.group(2))
    m = re.search(r'^\s*bullet_part = bullet_list\[0\]\.transform\.GetChild\((\d+)\);', src, re.M)
    part_idx = int(m.group(1)) if m else None
    m = re.search(r'^\s*shadow_transform = transform\.Find\("([^"]+)"\);', src, re.M)
    shadow_name = m.group(1) if m else None

    # 层级
    main_t = children(blocks, zt)[main_idx]
    main_go = go(blocks, main_t)
    main_comps = comps(blocks, main_go)

    sg_id = None
    for c in main_comps:
        if blocks[c][0] == 210:
            sg_id = c; break

    sr_id = None
    if sprite_idx is not None:
        sr_go = go(blocks, children(blocks, main_t)[sprite_idx])
        for c in comps(blocks, sr_go):
            if blocks[c][0] == 212:
                sr_id = c; break
    else:
        # throw：main 自己的 SpriteRenderer
        for c in main_comps:
            if blocks[c][0] == 212:
                sr_id = c; break

    shadow_t = None
    if shadow_name:
        for c in children(blocks, zt):
            cg = go(blocks, c)
            if cg and name_of(blocks, cg) == shadow_name:
                shadow_t = c; break

    bl_go_ids = []
    if bullet_list_idx:
        mc = children(blocks, main_t)
        for k in sorted(bullet_list_idx):
            bl_go_ids.append(go(blocks, mc[bullet_list_idx[k]]))

    part_t = None
    if part_idx is not None and bl_go_ids:
        bl0_t = tf_of_go(blocks, bl_go_ids[0])
        part_t = children(blocks, bl0_t)[part_idx]

    # 遍历层级（深度优先）收集组件
    all_tfs = []
    all_srs = []
    all_sgs = []
    all_pss = []
    all_anims = []
    def walk(t):
        all_tfs.append(t)
        g = go(blocks, t)
        if g and g in blocks:
            for c in comps(blocks, g):
                cid = blocks[c][0]
                if cid == 212: all_srs.append(c)
                elif cid == 210: all_sgs.append(c)
                elif cid == 198: all_pss.append(c)
                elif cid == 95: all_anims.append(c)
        for ch in children(blocks, t):
            walk(ch)
    walk(zt)

    lines = []
    lines.append('  main: {fileID: %s}' % main_t)
    lines.append('  sorting_group: {fileID: %s}' % sg_id)
    if sr_id:
        if zscript in ('Event_basketball', 'Event_butter', 'Event_corn', 'Event_juanxincai', 'Event_melom', 'Event_wintermelom'):
            lines.append('  main_sprite: {fileID: %s}' % sr_id)
        else:
            lines.append('  spriteRenderer: {fileID: %s}' % sr_id)
    if shadow_t:
        lines.append('  shadow_transform: {fileID: %s}' % shadow_t)
    if bl_go_ids:
        lines.append(yaml_list('bullet_list', bl_go_ids))
    if part_t:
        lines.append('  bullet_part: {fileID: %s}' % part_t)
    lines.append(yaml_list('_shiting_ps', all_pss))
    lines.append(yaml_list('_shiting_animators', all_anims))
    lines.append(yaml_list('_shiting_srs', all_srs))
    lines.append(yaml_list('_pool_transforms', all_tfs))
    lines.append(yaml_list('_pool_srs', all_srs))
    lines.append(yaml_list('_pool_sgs', all_sgs))

    # 已有同名字段（如 throwbulletparent 的 public main）就替换值，否则追加
    new_bt = zbt.rstrip('\n')
    for ln in lines:
        if ln.startswith('  ') and ':' in ln and ln[2:2+1] != '-':
            key = ln.strip().split(':')[0]
            pat = re.compile(r'^\s*' + re.escape(key) + r':[^\n]*$', re.M)
            if key in ('bullet_list', '_shiting_ps', '_shiting_animators', '_shiting_srs', '_pool_transforms', '_pool_srs', '_pool_sgs'):
                assert not pat.search(new_bt), (f, key)
                new_bt += '\n' + ln
            else:
                if pat.search(new_bt):
                    new_bt = pat.sub(ln, new_bt, count=1)
                else:
                    new_bt += '\n' + ln
        else:
            new_bt += '\n' + ln
    new_bt += '\n'
    t = t.replace(zbt, new_bt, 1)
    write(p, t, enc, bom, sep)
    print('%-26s %-24s main=%s sg=%s sr=%s shadow=%s list=%d part=%s tf=%d sr=%d sg=%d ps=%d anim=%d' % (
        f, zscript, main_t, sg_id, sr_id, shadow_t, len(bl_go_ids), part_t, len(all_tfs), len(all_srs), len(all_sgs), len(all_pss), len(all_anims)))

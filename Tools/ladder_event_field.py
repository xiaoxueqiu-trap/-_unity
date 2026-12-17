import os, re, hashlib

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

def find_file(name, sub):
    for dp, dn, fs in os.walk(sub):
        if name in fs:
            return os.path.join(dp, name)
    return None

# ============ 1) gongyuan_parent.cs ============
p = find_file('gongyuan_parent.cs', r'Assets\Resources')
t, enc, bom, sep = read(p)
old = '''    public SortingGroup sorting_group;
    public Transform main;
'''
new = '''    [SerializeField] protected SortingGroup sorting_group;
    [SerializeField] protected Transform main;
    // main / sorting_group 改为受保护字段后，给外部脚本只读访问（原来 public 的用法）
    public Transform Main => main;
'''
assert t.count(old) == 1, ('gongyuan_parent', t.count(old))
t = t.replace(old, new, 1)
write(p, t, enc, bom, sep)
print('gongyuan_parent.cs patched')

# ============ 2) 外部对 gongyuan_parent.main 的访问 ============
externals = {
    'Event_baozi.cs': [('component.main.', 'component.Main.')],
    'Event_bean.cs': [('component.main.', 'component.Main.')],
    'Event_boss_bean.cs': [('component.main.', 'component.Main.')],
    'Event_jianci_bullet.cs': [('component.main.', 'component.Main.')],
    'Event_star.cs': [('component.main.', 'component.Main.')],
    'Event_shuicao.cs': [('gongyuan[0].main', 'gongyuan[0].Main')],
    'Event_ciligu_fangju.cs': [('main.main.', 'main.Main.')],
    'boss_script.cs': [('plant.main.', 'plant.Main.')],
    'Event_boss9shiting.cs': [('z.main.', 'z.Main.')],
}
for fname, reps in externals.items():
    q = find_file(fname, r'Assets\Resources')
    if not q:
        print('MISSING', fname)
        continue
    tt, e, b, sp = read(q)
    n = 0
    for a, bb in reps:
        n += tt.count(a)
        tt = tt.replace(a, bb)
    print('%-26s replaced %d' % (fname, n))
    assert n > 0, fname
    write(q, tt, e, b, sp)

# ============ 3) plantparent.cs: ladder_event 字段 ============
p = find_file('plantparent.cs', r'Assets\Resources')
t, enc, bom, sep = read(p)
old = '    public Transform ladder;\n'
new = '    public Transform ladder;\n    [SerializeField] private Event_ladder ladder_event;\n'
assert t.count(old) == 1, ('ladder field', t.count(old))
t = t.replace(old, new, 1)
old = '''            var _ladder = ladder.GetComponent<Event_ladder>();
            _ladder.plant = this;
            //创建者赋值完字段后立刻初始化（否则梯子首次被用到时 Awake 可能还没跑，main_child 为空）
            _ladder.Event_Init_Set();'''
new = '''            ladder_event.plant = this;
            //创建者赋值完字段后立刻初始化（否则梯子首次被用到时 Awake 可能还没跑，main_child 为空）
            ladder_event.Event_Init_Set();'''
assert t.count(old) == 1, ('ladder usage', t.count(old))
t = t.replace(old, new, 1)
write(p, t, enc, bom, sep)
print('plantparent.cs ladder_event patched')

# ============ 4) prefabs: wire ladder_event ============
root = r'Assets\Resources\物体\植物'
LAD_PREFAB_GUID = '5ebf9f98e357f04438f16bc9851ae5ac'
EVENT_LADDER_COMP = '1774158027105469349'
SA_GUID = 'd247ba06193faa74d9335f5481b2b56c'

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
for dp, dn, fs in os.walk(root):
    for f in sorted(fs):
        if not f.endswith('.prefab'):
            continue
        p = os.path.join(dp, f)
        t, enc, bom, sep = read(p)

        # 找植物组件块
        blocks = []
        lines = t.split('\n')
        starts = [i for i, l in enumerate(lines) if l.startswith('--- !u!')]
        for idx, st in enumerate(starts):
            en = starts[idx + 1] if idx + 1 < len(starts) else len(lines)
            m = re.match(r'--- !u!(\d+) &(-?\d+)( stripped)?', lines[st])
            if m:
                blocks.append((m.group(1), m.group(2), '\n'.join(lines[st:en]), st, en))

        plant_block = None
        plant_name = None
        for cid, fid, bt, st, en in blocks:
            if cid == '114' and 'stripped' not in lines[st]:
                m = re.search(r'm_Script: \{fileID: 11500000, guid: ([0-9a-f]{32})', bt)
                if m and script_guid.get(m.group(1), '') in script_src:
                    nm = script_guid[m.group(1)]
                    if 'plantparent' in script_src.get(nm, ''):
                        plant_block = bt
                        plant_name = nm
                        break
        if not plant_block:
            continue
        if 'ladder_event:' in plant_block:
            continue
        m = re.search(r'^\s*ladder:\s*\{fileID:\s*(-?\d+)\}', plant_block, re.M)
        if not m:
            continue

        # 找梯子嵌套 prefab 实例
        inst_id = None
        for cid, fid, bt, st, en in blocks:
            if cid == '1001' and ('m_SourcePrefab: {fileID: 100100000, guid: %s' % LAD_PREFAB_GUID) in bt:
                inst_id = fid
                break
        if not inst_id:
            print('no ladder instance:', f)
            continue

        # 生成新的 stripped MonoBehaviour 本地 id
        h = hashlib.md5((f + 'ladder_event').encode()).hexdigest()
        new_id = str(int(h[:15], 16))
        while new_id in t:
            h = hashlib.md5((new_id + 'x').encode()).hexdigest()
            new_id = str(int(h[:15], 16))

        stripped_block = '''--- !u!114 &%s stripped
MonoBehaviour:
  m_CorrespondingSourceObject: {fileID: %s, guid: %s, type: 3}
  m_PrefabInstance: {fileID: %s}
  m_PrefabAsset: {fileID: 0}
''' % (new_id, EVENT_LADDER_COMP, LAD_PREFAB_GUID, inst_id)

        # 在植物组件块里 ladder: 行后面插入
        new_plant_block = plant_block.replace('  ladder: ', '  ladder_event: {fileID: %s}\n  ladder: ' % new_id, 1)
        t = t.replace(plant_block, new_plant_block, 1)

        # 插入 stripped 块（放到文件里所有 block 之后 / 直接在文件末尾前）
        # 找到 ladder 的 PrefabInstance 块，插在它后面
        lines = t.split('\n')
        starts = [i for i, l in enumerate(lines) if l.startswith('--- !u!')]
        ins_at = None
        for idx, st in enumerate(starts):
            if lines[st].startswith('--- !u!1001 &%s' % inst_id):
                en = starts[idx + 1] if idx + 1 < len(starts) else len(lines)
                ins_at = en
                break
        if ins_at is None:
            print('insert point missing:', f)
            continue
        new_lines = lines[:ins_at] + stripped_block.rstrip('\n').split('\n') + lines[ins_at:]
        t = '\n'.join(new_lines)

        write(p, t, enc, bom, sep)
        wired += 1

print('prefabs wired:', wired)

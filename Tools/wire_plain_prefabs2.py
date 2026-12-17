import os, re

APPLY = os.environ.get('APPLY', '0') == '1'

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass
    return None

def write(p, s):
    open(p, 'wb').write(s.encode('utf-8'))

meta = {}
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if f.endswith('.cs.meta'):
            q = os.path.join(dp, f)
            m = re.search(r'guid: (\w+)', read(q) or '')
            if m:
                meta[m.group(1)] = q[:-5]
classes = {}
for g, p in meta.items():
    s = read(p) or ''
    m = re.search(r'\bclass\s+(\w+)\s*:\s*([\w\.]+)', s)
    if m:
        classes[m.group(1)] = (m.group(2), g, p)
desc = set(['gongyuan_parent', 'obstancleparent', 'cardfightparent', 'zombie_normal', 'bossparent', 'plantparent'])
ch = True
while ch:
    ch = False
    for c, (b, g, p) in classes.items():
        if c not in desc and b in desc:
            desc.add(c); ch = True
guid2cls = {classes[c][1]: c for c in desc if c in classes}


def process(t):
    if '--- !u!1001' in t:
        return None
    blocks = {}
    for m in re.finditer(r'--- !u!(\d+) &(-?\d+)\n(\w+):\n(.*?)(?=\n--- |\Z)', t, re.S):
        blocks[m.group(2)] = (m.group(3), m.group(4))

    go2tr = {}
    tr_children = {}
    for bid, (cname, b) in blocks.items():
        if cname != 'Transform':
            continue
        g = re.search(r'm_GameObject: \{fileID: (-?\d+)\}', b)
        if g:
            go2tr[g.group(1)] = bid
        kids = re.findall(r'm_Children:\n((?:  - \{fileID: -?\d+\}\n)*)', b)
        tr_children[bid] = re.findall(r'fileID: (-?\d+)', kids[0]) if kids else []

    go2comp = {}
    for bid, (cname, b) in blocks.items():
        g = re.search(r'm_GameObject: \{fileID: (-?\d+)\}', b)
        if g:
            go2comp.setdefault(g.group(1), []).append((cname, bid))

    names = {}
    for bid, (cname, b) in blocks.items():
        if cname == 'GameObject':
            nm = re.search(r'm_Name: (.*)', b)
            names[bid] = nm.group(1).strip() if nm else ''

    def comp_on(go_id, cls_name):
        for cname, cbid in go2comp.get(go_id, []):
            if cname == cls_name:
                return cbid
        return None

    targets = []
    for bid, (cname, b) in blocks.items():
        if cname != 'MonoBehaviour':
            continue
        sg = re.search(r'm_Script: \{fileID: -?\d+, guid: (\w+)', b)
        if sg and sg.group(1) in guid2cls:
            targets.append((bid, b))
    if not targets:
        return None

    mod = t
    dirty = False

    def set_field(name, value):
        nonlocal mod, dirty
        m = re.search(r'\n  ' + name + r': (.*)', mod)
        if not m:
            return
        if m.group(1).strip() not in ('{fileID: 0}', ''):
            return
        mod = re.sub(r'\n  ' + name + r': [^\n]*',
                     '\n  ' + name + ': {fileID: ' + str(value) + '}', mod, count=1)
        dirty = True

    for bid, body in targets:
        mgo = re.search(r'm_GameObject: \{fileID: (-?\d+)\}', body)
        if not mgo:
            continue
        go = mgo.group(1)
        tr = go2tr.get(go)
        if not tr:
            continue
        kids = tr_children.get(tr, [])
        main_tr = kids[0] if kids else None
        main_go = None
        if main_tr:
            for gid, tid in go2tr.items():
                if tid == main_tr:
                    main_go = gid
                    break

        if main_tr:
            set_field('main', main_tr)
            set_field('card_image', main_tr)
            sg = comp_on(main_go, 'SortingGroup') or comp_on(go, 'SortingGroup')
            if sg:
                set_field('sorting_group', sg)
            an = comp_on(main_go, 'Animator')
            if an:
                set_field('animator', an)
            sr = comp_on(main_go, 'SpriteRenderer')
            if sr:
                set_field('spriteRenderer', sr)

        box = comp_on(go, 'BoxCollider')
        if box:
            set_field('boxcollider', box)
            set_field('this_collider', box)
        else:
            for cname, cbid in go2comp.get(go, []):
                if cname in ('MeshCollider', 'SphereCollider', 'CapsuleCollider'):
                    set_field('this_collider', cbid)
                    break

        for kid in kids:
            for gid, tid in go2tr.items():
                if tid == kid and names.get(gid, '') == 'obj_shadow':
                    set_field('shadow', kid)
                    sr2 = comp_on(gid, 'SpriteRenderer')
                    if sr2:
                        set_field('shadow_sprrenderer', sr2)

    return mod if dirty else None


changed = []
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.prefab'):
            continue
        p = os.path.join(dp, f)
        t = read(p) or ''
        new = process(t)
        if new is not None:
            if APPLY:
                write(p, new)
            changed.append(p)

print('需要修改的普通 prefab:', len(changed))
for c in changed[:25]:
    print('   ', c.replace('Assets\\Resources\\', ''))

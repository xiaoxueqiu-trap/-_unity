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

def arr(bt, key):
    m = re.search(r'^\s*' + re.escape(key) + r':\s*(.*)$', bt, re.M)
    if not m:
        return None
    v = m.group(1).strip()
    if v == '[]':
        return []
    # 收集下面几行
    lines = bt.split('\n')
    for i, l in enumerate(lines):
        if re.match(r'^\s*' + re.escape(key) + r':\s*$', l):
            out = []
            for l2 in lines[i + 1:]:
                mm = re.match(r'^\s*-\s*\{fileID:\s*(-?\d+)\}', l2)
                if not mm:
                    break
                out.append(mm.group(1))
            return out
    return None

root = r'Assets\Resources\物体\子弹'
issue = []
for f in sorted(os.listdir(root)):
    if not f.endswith('.prefab'):
        continue
    s = read(os.path.join(root, f))
    blocks, order = parse(s)
    zmono = None
    for fid in order:
        cid, st, bt = blocks[fid]
        if cid == 114 and not st and ref(bt, 'main') and ref(bt, 'sorting_group'):
            zmono = fid
            break
    if not zmono:
        issue.append((f, 'no bullet mono'))
        continue
    bt = blocks[zmono][2]
    keys = ['main', 'sorting_group', 'shadow_transform', 'spriteRenderer', 'main_sprite',
            'bullet_list', 'bullet_part', '_shiting_ps', '_shiting_animators', '_shiting_srs',
            '_pool_transforms', '_pool_srs', '_pool_sgs']
    for k in keys:
        if k in ('bullet_list', '_shiting_ps', '_shiting_animators', '_shiting_srs',
                 '_pool_transforms', '_pool_srs', '_pool_sgs'):
            v = arr(bt, k)
            if v is None:
                issue.append((f, 'missing ' + k))
            else:
                for x in v:
                    if x not in blocks:
                        issue.append((f, k, 'bad fileID', x))
        else:
            v = ref(bt, k)
            if v is not None and v not in blocks:
                issue.append((f, k, 'bad fileID', v))
    # 校验 bullet_list 是 GO
    bl = arr(bt, 'bullet_list')
    if bl:
        for x in bl:
            if blocks[x][0] != 1:
                issue.append((f, 'bullet_list not GO', x, blocks[x][0]))
    # pool transforms 应含根
    pt = arr(bt, '_pool_transforms')
    print('%-24s fields ok; tf=%s srs=%s sgs=%s ps=%s anim=%s list=%s' % (
        f, len(pt) if pt else pt,
        len(arr(bt, '_pool_srs') or []), len(arr(bt, '_pool_sgs') or []),
        len(arr(bt, '_shiting_ps') or []), len(arr(bt, '_shiting_animators') or []),
        len(bl) if bl else bl))
print('issues:', issue)

print('--- GetComponent left in bullet .cs')
for f in sorted(os.listdir(root)):
    if not f.endswith('.cs'):
        continue
    s = read(os.path.join(root, f))
    for i, l in enumerate(s.replace('\r\n', '\n').replace('\r', '\n').split('\n')):
        if 'GetComponent' in l:
            print('%-24s %4d %s' % (f, i + 1, l.strip()[:120]))

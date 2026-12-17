import os, re, shutil, random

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
    d = t.replace('\n', sep).encode('gb18030' if enc == 'gb18030' else 'utf-8')
    if bom and enc == 'utf-8-sig':
        d = b'\xef\xbb\xbf' + d
    open(p, 'wb').write(d)

p = r'Assets\Resources\物体\world\GameWorld.prefab'
bak = r'Tools\BeforeGameWorldSoundSources'
os.makedirs(bak, exist_ok=True)
if not os.path.exists(os.path.join(bak, 'GameWorld.prefab')):
    shutil.copy2(p, os.path.join(bak, 'GameWorld.prefab'))
t, enc, bom, sep = read(p)

if 'sound_20_audiosource' in t:
    print('already patched'); raise SystemExit

# 提取现有 sound 子物体的 GO / Transform / AudioSource block 作为模板
starts = [i for i, l in enumerate(t.split('\n')) if l.startswith('--- !u!')]
L = t.split('\n')
blocks = {}
for idx, st in enumerate(starts):
    en = starts[idx + 1] if idx + 1 < len(starts) else len(L)
    blk = '\n'.join(L[st:en])
    m = re.match(r'--- !u!(\d+) &(-?\d+)', L[st])
    if m:
        blocks[m.group(2)] = blk

go_tpl = blocks['4928026919713930924']
tf_tpl = blocks['4485326629035990374']
as_tpl = blocks['5981320399863023332']
assert 'm_Name: sound\n' in go_tpl
assert 'Priority: 60' in as_tpl

used = set(re.findall(r'\b\d{16,20}\b', t))
def new_id():
    while True:
        v = str(random.randint(10**18, 9 * 10**18))
        if v not in used:
            used.add(v)
            return v

new_children = []   # (tf_id, ...)
blocks_to_add = []
field_lines = []
for name, prio in [('sound_20', 20), ('sound_40', 40)]:
    go_id = new_id()
    tf_id = new_id()
    as_id = new_id()
    go = go_tpl.replace('&4928026919713930924', '&' + go_id).replace('m_Name: sound', 'm_Name: ' + name)
    go = go.replace('{fileID: 4485326629035990374}', '{fileID: ' + tf_id + '}')
    go = go.replace('{fileID: 5981320399863023332}', '{fileID: ' + as_id + '}')
    tf = tf_tpl.replace('&4485326629035990374', '&' + tf_id)
    tf = tf.replace('m_GameObject: {fileID: 4928026919713930924}', 'm_GameObject: {fileID: ' + go_id + '}')
    # 去掉块最后的空行（块间留一个换行由 join 处理）
    tf = tf.rstrip('\n')
    asrc = as_tpl.replace('&5981320399863023332', '&' + as_id)
    asrc = asrc.replace('m_GameObject: {fileID: 4928026919713930924}', 'm_GameObject: {fileID: ' + go_id + '}')
    asrc = asrc.replace('Priority: 60', 'Priority: ' + str(prio)).rstrip('\n')
    blocks_to_add += [go.rstrip('\n'), tf, asrc]
    new_children.append(tf_id)
    field_lines.append('  %s_audiosource: {fileID: %s}' % (name, as_id))
    print('added', name, 'GO', go_id, 'TF', tf_id, 'AS', as_id, 'priority', prio)

# 1) 根 Transform 的 m_Children 追加
tf_root_id = '6773641284833369891'
root_tf = blocks[tf_root_id]
old = '  m_Children:\n  - {fileID: 4485326629035990374}\n'
new = '  m_Children:\n  - {fileID: 4485326629035990374}\n' + ''.join('  - {fileID: %s}\n' % x for x in new_children)
assert t.count(old) == 1, ('children', t.count(old))
t = t.replace(old, new, 1)

# 2) MonoBehaviour 加字段引用（原 globalsound_audiosource 60 也一起挂上）
mb_id = '5804081066584408238'
m = re.search(r'--- !u!114 &' + mb_id + r'\n(.*?)(?=\n--- !u!|\Z)', t, re.S)
assert m
mb = m.group(0)
if 'globalsound_audiosource:' not in mb:
    add = '  globalsound_audiosource: {fileID: 5981320399863023332}\n' + ''.join(f + '\n' for f in field_lines)
    # 插在 clickableLayer 之前
    anchor = '  clickableLayer:\n'
    assert anchor in mb
    mb_new = mb.replace(anchor, add + anchor, 1)
    t = t.replace(mb, mb_new, 1)

# 3) 追加新的 block
t = t.rstrip('\n') + '\n' + '\n'.join(blocks_to_add) + '\n'
write(p, t, enc, bom, sep)
print('prefab patched')

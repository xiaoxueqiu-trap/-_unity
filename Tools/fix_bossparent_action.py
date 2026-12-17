import os

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e, b[:3] == b'\xef\xbb\xbf'
        except Exception:
            pass
    return None, None, False

def write(p, s, enc, bom):
    d = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
    if bom and enc == 'utf-8-sig':
        d = b'\xef\xbb\xbf' + d
    open(p, 'wb').write(d)

p = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'bossparent.cs' in fs:
        p = os.path.join(dp, 'bossparent.cs')
        break

s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
L = s.split(nl)

def find_line(pred, start=0):
    for i in range(start, len(L)):
        if pred(L[i]):
            return i
    return -1

# 右分支（带 localScale）
i = find_line(lambda l: 'boss_picture_obj = global.instance_create<Event_boss_image>' in l and '+ 5,' in l)
assert i >= 0
indent = L[i][:len(L[i]) - len(L[i].lstrip())]
L[i] = (indent + 'boss_picture_obj = global.instance_create<Event_boss_image>(boss_prefab.obj_boss_image, new Vector2(global.main_camera_pos.x + 5, global.main_camera_pos.y), Quaternion.identity,' + nl +
        indent + '    item => { item.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num]; },' + nl +
        indent + '    o => { global.sorting_set(o, "layer_boss", 0); o.transform.localScale = new Vector3(scale, scale, scale); }).return_obj;')
# 删除后续两行赋值
del L[i + 1:i + 3]

# 左分支（带 localScale）
i = find_line(lambda l: 'boss_picture_obj = global.instance_create<Event_boss_image>' in l and '- 5,' in l)
assert i >= 0
indent = L[i][:len(L[i]) - len(L[i].lstrip())]
L[i] = (indent + 'boss_picture_obj = global.instance_create<Event_boss_image>(boss_prefab.obj_boss_image, new Vector2(global.main_camera_pos.x - 5, global.main_camera_pos.y), Quaternion.identity,' + nl +
        indent + '    item => { item.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num]; item.is_right = false; },' + nl +
        indent + '    o => { global.sorting_set(o, "layer_boss", 0); o.transform.localScale = new Vector3(scale, scale, scale); }).return_obj;')
# 删除后续四行（sprite / is_right / Start_Init / localScale）
del L[i + 1:i + 5]

# no_bool 右分支
i = find_line(lambda l: 'obj = global.instance_create<Event_boss_image>' in l and '+ 5,' in l)
assert i >= 0
indent = L[i][:len(L[i]) - len(L[i].lstrip())]
L[i] = (indent + 'obj = global.instance_create<Event_boss_image>(boss_prefab.obj_boss_image, new Vector2(global.main_camera_pos.x + 5, global.main_camera_pos.y), Quaternion.identity,' + nl +
        indent + '    item => { item.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num]; },' + nl +
        indent + '    o => { global.sorting_set(o, "layer_boss", 0); }).return_obj;')
del L[i + 1:i + 2]

# no_bool 左分支
i = find_line(lambda l: 'obj = global.instance_create<Event_boss_image>' in l and '- 5,' in l)
assert i >= 0
indent = L[i][:len(L[i]) - len(L[i].lstrip())]
L[i] = (indent + 'obj = global.instance_create<Event_boss_image>(boss_prefab.obj_boss_image, new Vector2(global.main_camera_pos.x - 5, global.main_camera_pos.y), Quaternion.identity,' + nl +
        indent + '    item => { item.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num]; item.is_right = false; },' + nl +
        indent + '    o => { global.sorting_set(o, "layer_boss", 0); }).return_obj;')
del L[i + 1:i + 5]

out = nl.join(L)
assert out.count('{') == out.count('}'), (out.count('{'), out.count('}'))
write(p, out, enc, bom)
print('bossparent patched')
for k in range(i - 3, min(len(L), i + 12)):
    print('%4d %s' % (k + 1, L[k][:190]))

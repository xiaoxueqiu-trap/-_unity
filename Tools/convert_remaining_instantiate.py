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

def find(n):
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if n in fs:
            return os.path.join(dp, n)
    return None

PAIRS = {
    'Event_boss10.cs': [
        ('var a = Instantiate(obj_boss10guang, global.main_camera_pos + new Vector3(5.5f, 0, 10), Quaternion.identity);',
         'var a = global.instance_create<UnitScript>(obj_boss10guang, global.main_camera_pos + new Vector3(5.5f, 0, 10), Quaternion.identity).return_obj;'),
    ],
    'Event_wuwang.cs': [
        ('_light = Instantiate(obj_wuwanglight, transform.position, Quaternion.identity);\n                                _light.transform.SetParent(transform);',
         '_light = global.instance_create<UnitScript>(obj_wuwanglight, transform.position, Quaternion.identity, null, o => o.transform.SetParent(transform)).return_obj;'),
    ],
    'Event_plantwillset.cs': [
        ('a = Instantiate(card_data.对应实例, real_pos, Quaternion.identity).GetComponent<plantparent>();',
         'a = global.instance_create<plantparent>(card_data.对应实例, real_pos, Quaternion.identity, null).return_t;'),
    ],
    'p_and_z_script.cs': [
        ('var a = Instantiate(hete_data.异变实例, new Vector3(posx, num), Quaternion.identity);\n                a.transform.SetParent(zombie1.transform);\n                var h = a.GetComponent<heterotacticparent>();',
         'var h = global.instance_create<heterotacticparent>(hete_data.异变实例, new Vector3(posx, num), Quaternion.identity, null, o => o.transform.SetParent(zombie1.transform)).return_t;'),
        ('a = Instantiate(card_data.对应实例, pos, Quaternion.identity).GetComponent<plantparent>();',
         'a = global.instance_create<plantparent>(card_data.对应实例, pos, Quaternion.identity, null).return_t;'),
    ],
    'Event_setcar.cs': [
        ('var obj = Instantiate(obj_lawncarcreate, new Vector3(2f, grassy), Quaternion.identity);',
         'var obj = global.instance_create<UnitScript>(obj_lawncarcreate, new Vector3(2f, grassy), Quaternion.identity).return_obj;'),
    ],
    'Event_portal_create.cs': [
        ('var a = Instantiate(obj, post - new Vector3(global.grass_dx / 2,0), Quaternion.identity);',
         'var a = global.instance_create<Event_portal>(obj, post - new Vector3(global.grass_dx / 2,0), Quaternion.identity, null).return_t;'),
        ('var b = Instantiate(obj, post2 - new Vector3(global.grass_dx / 2, 0), Quaternion.identity);',
         'var b = global.instance_create<Event_portal>(obj, post2 - new Vector3(global.grass_dx / 2, 0), Quaternion.identity, null).return_t;'),
    ],
    'daoying.cs': [
        ('var a = Instantiate(skeletonRenderTexture.quad, transform.position, Quaternion.identity);',
         'var a = global.instance_create<UnitScript>(skeletonRenderTexture.quad, transform.position, Quaternion.identity).return_obj;'),
    ],
    'manager.cs': [
        ('var a = Instantiate(New_Prefab, new Vector3(4.11f, -3.28f), Quaternion.identity);',
         'var a = global.instance_create<UnitScript>(New_Prefab, new Vector3(4.11f, -3.28f), Quaternion.identity).return_obj;'),
    ],
}

for fname, pairs in PAIRS.items():
    p = find(fname)
    s, enc, bom = read(p)
    normalized = s.replace('\r\n', '\n')
    cr_only = '\r\n' not in s and '\n' not in s and '\r' in s
    if cr_only:
        normalized = s.replace('\r', '\n')
    for old, new in pairs:
        if normalized.count(old) != 1:
            print('MISS', fname, old[:50])
            continue
        normalized = normalized.replace(old, new, 1)
        print('ok', fname, old[:40])
    out = normalized
    if cr_only:
        out = normalized.replace('\n', '\r')
    elif '\r\n' in s:
        out = normalized.replace('\n', '\r\n')
    if out.count('{') != out.count('}'):
        print('!! brace', fname, out.count('{'), out.count('}'))
        continue
    write(p, out, enc, bom)

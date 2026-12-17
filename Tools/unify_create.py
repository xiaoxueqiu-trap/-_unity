import os, re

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

# 1) global.cs：删掉 public instance_create，加 parent 在前的重载
p = find('global.cs')
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'

old_create = (
    '    public static GameObject instance_create(GameObject _object, Vector3 position, Quaternion rotation, string layer, int depth,' + nl +
    '        Transform parent = null, System.Action<GameObject> init = null)' + nl +
    '    {' + nl +
    '        GameObject obj = instance_create_raw(_object, position, rotation, layer, depth, parent);' + nl +
    '' + nl +
    '        if (init != null)' + nl +
    '            init(obj);' + nl +
    '' + nl +
    '        //物体是 UnitScript 就自动初始化（幂等，创建者不必再手动调）' + nl +
    '        var unit = obj.GetComponent<UnitScript>();' + nl +
    '        if (unit != null)' + nl +
    '            unit.Start_Init();' + nl +
    '' + nl +
    '        return obj;' + nl +
    '    }' + nl + nl)
assert s.count(old_create) == 1, 'instance_create block'
s = s.replace(old_create, '', 1)

# 新重载：parent 在前、init 在后（兼容旧的调用顺序）
anchor = '    public static T instance_create_t<T>(GameObject _object, Vector3 position, Quaternion rotation, string layer, int depth,' + nl
assert s.count(anchor) == 1
overload = (
    '    //兼容旧写法：parent 在 init 之前' + nl +
    '    public static T instance_create_t<T>(GameObject _object, Vector3 position, Quaternion rotation, string layer, int depth,' + nl +
    '        Transform parent, System.Action<T> init) where T : Component' + nl +
    '    {' + nl +
    '        var obj = instance_create_raw(_object, position, rotation, layer, depth, parent);' + nl +
    '        var unit = obj.GetComponent<T>();' + nl +
    '        if (unit == null)' + nl +
    '            return null;' + nl +
    '        if (init != null)' + nl +
    '            init(unit);' + nl +
    '        var start_unit = unit as UnitScript;' + nl +
    '        if (start_unit != null)' + nl +
    '            start_unit.Start_Init();' + nl +
    '        return unit;' + nl +
    '    }' + nl + nl)
s = s.replace(anchor, overload + anchor, 1)
assert s.count('{') == s.count('}')
write(p, s, enc, bom)
print('global.cs: overload added, instance_create removed')

# 2) 全工程 instance_create( -> instance_create_t<UnitScript>(
total = 0
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        q = os.path.join(dp, f)
        t, e2, b2 = read(q)
        if t is None or 'global.instance_create(' not in t:
            continue
        n2 = t.count('global.instance_create(')
        t2 = t.replace('global.instance_create(', 'global.instance_create_t<UnitScript>(')
        if t2.count('{') != t2.count('}'):
            print('!! brace', f)
            continue
        write(q, t2, e2, b2)
        total += n2
print('renamed calls:', total)

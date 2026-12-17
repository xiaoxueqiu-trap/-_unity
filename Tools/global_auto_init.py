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

p = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'global.cs' in fs:
        p = os.path.join(dp, 'global.cs')
        break

s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'

old_create = (
    '    public static GameObject instance_create(GameObject _object, Vector3 position, Quaternion rotation, string layer, int depth,' + nl +
    '        Transform parent = null, System.Action<GameObject> init = null)' + nl +
    '    {' + nl +
    '        GameObject obj = Instantiate(_object, position, rotation);' + nl +
    '' + nl +
    '        obj.transform.SetParent(parent);' + nl +
    '        if (obj.GetComponent<SortingGroup>() != null)' + nl +
    '        {' + nl +
    '            obj.GetComponent<SortingGroup>().sortingLayerName = layer;' + nl +
    '            obj.GetComponent<SortingGroup>().sortingOrder += depth;' + nl +
    '        }' + nl +
    '        else' + nl +
    '            SetChildrenSortingLayer(obj, layer, depth);' + nl +
    '' + nl +
    '        if (init != null)' + nl +
    '        {' + nl +
    '            init(obj);' + nl +
    '            var unit = obj.GetComponent<UnitScript>();' + nl +
    '            if (unit != null)' + nl +
    '                unit.Start_Init();' + nl +
    '        }' + nl +
    '' + nl +
    '        return obj;' + nl +
    '    }' + nl)

new_create = (
    '    private static GameObject instance_create_raw(GameObject _object, Vector3 position, Quaternion rotation, string layer, int depth, Transform parent)' + nl +
    '    {' + nl +
    '        GameObject obj = Instantiate(_object, position, rotation);' + nl +
    '' + nl +
    '        obj.transform.SetParent(parent);' + nl +
    '        if (obj.GetComponent<SortingGroup>() != null)' + nl +
    '        {' + nl +
    '            obj.GetComponent<SortingGroup>().sortingLayerName = layer;' + nl +
    '            obj.GetComponent<SortingGroup>().sortingOrder += depth;' + nl +
    '        }' + nl +
    '        else' + nl +
    '            SetChildrenSortingLayer(obj, layer, depth);' + nl +
    '' + nl +
    '        return obj;' + nl +
    '    }' + nl +
    '' + nl +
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
    '    }' + nl)

assert s.count(old_create) == 1, 'instance_create block'
s = s.replace(old_create, new_create, 1)

old_t = '        var obj = instance_create(_object, position, rotation, layer, depth, parent);'
new_t = '        var obj = instance_create_raw(_object, position, rotation, layer, depth, parent);'
assert s.count(old_t) == 1, 'instance_create_t'
s = s.replace(old_t, new_t, 1)

assert s.count('{') == s.count('}')
write(p, s, enc, bom)
print('global.cs updated; braces', s.count('{'), s.count('}'))
L = s.split(nl)
for i in range(140, 200):
    if i < len(L):
        print('%4d %s' % (i + 1, L[i][:130]))

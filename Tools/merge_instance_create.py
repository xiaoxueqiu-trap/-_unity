p = r'Assets\Resources\物体\world\global.cs'
b = open(p, 'rb').read()
s = b.decode('utf-8-sig') if b[:3] == b'\xef\xbb\xbf' else b.decode('gb18030')
nl = '\r\n' if '\r\n' in s else '\n'

old_plain = (
    '    public static GameObject instance_create(GameObject _object, Vector3 position, Quaternion rotation, string layer, int depth, Transform parent = null)' + nl +
    '    {' + nl +
    '        GameObject obj = Instantiate(_object, position, rotation);' + nl +
    nl +
    '        obj.transform.SetParent(parent);' + nl +
    '        if (obj.GetComponent<SortingGroup>() != null)' + nl +
    '        {' + nl +
    '            obj.GetComponent<SortingGroup>().sortingLayerName = layer;' + nl +
    '            obj.GetComponent<SortingGroup>().sortingOrder += depth;' + nl +
    '        }' + nl +
    '        else' + nl +
    '            SetChildrenSortingLayer(obj, layer, depth);' + nl +
    nl +
    '        return obj;' + nl +
    '    }' + nl)

old_generic = (
    nl +
    '    //带初始化回调的创建：在回调里给字段赋值，赋值完自动调用 Start_Init()' + nl +
    '    public static T instance_create<T>(GameObject _object, Vector3 position, Quaternion rotation, string layer, int depth, System.Action<T> init) where T : UnitScript' + nl +
    '    {' + nl +
    '        var obj = instance_create(_object, position, rotation, layer, depth);' + nl +
    '        var unit = obj.GetComponent<T>();' + nl +
    '        if (unit == null)' + nl +
    '            return null;' + nl +
    '        if (init != null)' + nl +
    '            init(unit);' + nl +
    '        unit.Start_Init();' + nl +
    '        return unit;' + nl +
    '    }' + nl)

new_method = (
    '    //统一的创建入口：' + nl +
    '    //init 不为空时，先在回调里给字段赋值，赋值完自动调用物体上 UnitScript 的 Start_Init()；' + nl +
    '    //init 为空时保持原来的纯创建行为（字段由调用方自己赋）。' + nl +
    '    public static GameObject instance_create(GameObject _object, Vector3 position, Quaternion rotation, string layer, int depth,' + nl +
    '        Transform parent = null, System.Action<GameObject> init = null)' + nl +
    '    {' + nl +
    '        GameObject obj = Instantiate(_object, position, rotation);' + nl +
    nl +
    '        obj.transform.SetParent(parent);' + nl +
    '        if (obj.GetComponent<SortingGroup>() != null)' + nl +
    '        {' + nl +
    '            obj.GetComponent<SortingGroup>().sortingLayerName = layer;' + nl +
    '            obj.GetComponent<SortingGroup>().sortingOrder += depth;' + nl +
    '        }' + nl +
    '        else' + nl +
    '            SetChildrenSortingLayer(obj, layer, depth);' + nl +
    nl +
    '        if (init != null)' + nl +
    '        {' + nl +
    '            init(obj);' + nl +
    '            var unit = obj.GetComponent<UnitScript>();' + nl +
    '            if (unit != null)' + nl +
    '                unit.Start_Init();' + nl +
    '        }' + nl +
    nl +
    '        return obj;' + nl +
    '    }' + nl)

assert s.count(old_plain) == 1, 'plain'
assert s.count(old_generic) == 1, 'generic'
s = s.replace(old_plain, new_method, 1)
s = s.replace(old_generic, '', 1)
assert s.count('{') == s.count('}'), (s.count('{'), s.count('}'))
d = s.encode('utf-8' if b[:3] == b'\xef\xbb\xbf' else 'gb18030')
if b[:3] == b'\xef\xbb\xbf':
    d = b'\xef\xbb\xbf' + d
open(p, 'wb').write(d)
print('merged; braces', s.count('{'), s.count('}'))
L = s.replace('\r', '').split('\n')
for i in range(136, 172):
    print('%4d %s' % (i + 1, L[i][:140]))

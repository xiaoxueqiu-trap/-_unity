import os, re

p = r'Assets\Resources\物体\world\global.cs'
b = open(p, 'rb').read()
s = b.decode('utf-8-sig') if b[:3] == b'\xef\xbb\xbf' else b.decode('gb18030')
nl = '\r\n' if '\r\n' in s else '\n'

anchor = '    public static void SetChildrenSortingLayer(GameObject obj, string layerName, int depth)' + nl
assert s.count(anchor) == 1

block = (
    '    //带回调的创建（返回组件）：回调里给字段赋值，赋值完自动调用 Start_Init()' + nl +
    '    public static T instance_create<T>(GameObject _object, Vector3 position, Quaternion rotation, string layer, int depth,' + nl +
    '        System.Action<T> init, Transform parent = null) where T : UnitScript' + nl +
    '    {' + nl +
    '        var obj = instance_create(_object, position, rotation, layer, depth, parent);' + nl +
    '        var unit = obj.GetComponent<T>();' + nl +
    '        if (unit == null)' + nl +
    '            return null;' + nl +
    '        if (init != null)' + nl +
    '            init(unit);' + nl +
    '        unit.Start_Init();' + nl +
    '        return unit;' + nl +
    '    }' + nl +
    nl)

s = s.replace(anchor, block + anchor, 1)
assert s.count('{') == s.count('}')
d = s.encode('utf-8' if b[:3] == b'\xef\xbb\xbf' else 'gb18030')
if b[:3] == b'\xef\xbb\xbf':
    d = b'\xef\xbb\xbf' + d
open(p, 'wb').write(d)
print('generic overload added; braces', s.count('{'), s.count('}'))
L = s.replace('\r', '').split('\n')
for i in range(166, 190):
    print('%4d %s' % (i + 1, L[i][:140]))

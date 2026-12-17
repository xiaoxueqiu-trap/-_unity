import re

p = r'Assets\Resources\物体\world\global.cs'
b = open(p, 'rb').read()
s = None
for e in ('utf-8-sig', 'gb18030'):
    try:
        s = b.decode(e); enc = e; break
    except Exception:
        pass
bom = b[:3] == b'\xef\xbb\xbf'
nl = '\r\n' if '\r\n' in s else '\n'

anchor = ('        return obj;' + nl +
          '    }' + nl +
          '    public static void SetChildrenSortingLayer(GameObject obj, string layerName, int depth)' + nl)
assert s.count(anchor) == 1, s.count(anchor)

block = (
    '        return obj;' + nl +
    '    }' + nl +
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
    '    }' + nl +
    nl +
    '    public static void SetChildrenSortingLayer(GameObject obj, string layerName, int depth)' + nl)

s = s.replace(anchor, block, 1)
d = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
if bom and enc == 'utf-8-sig':
    d = b'\xef\xbb\xbf' + d
open(p, 'wb').write(d)
print('global.cs patched | braces', s.count('{'), s.count('}'))
L = s.replace('\r', '').split('\n')
for i, l in enumerate(L):
    if 'instance_create<T>' in l:
        for k in range(i, min(len(L), i + 14)):
            print('%4d %s' % (k + 1, L[k][:140]))

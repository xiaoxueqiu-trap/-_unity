import os, shutil

p = r'Assets\Resources\物体\植物\plantparent.cs'
b = open(p, 'rb').read()
s = b.decode('utf-8')
old = '        base.Awake();\r\n        plant_all.Add(this);'
new = (
    '        base.Awake();\r\n'
    '\r\n'
    '        // SkeletonRenderTexture 默认关闭，只有需要调透明度时才由代码启用\r\n'
    '        var _skeletonRenderTexture = GetComponentInChildren<Spine.Unity.Examples.SkeletonRenderTexture>(true);\r\n'
    '        if (_skeletonRenderTexture != null)\r\n'
    '            _skeletonRenderTexture.enabled = false;\r\n'
    '\r\n'
    '        plant_all.Add(this);'
)
assert s.count(old) == 1, s.count(old)
s2 = s.replace(old, new)
open(p, 'wb').write(s2.encode('utf-8'))
print('patched', p, 'lines', len(s.split('\n')), '->', len(s2.split('\n')))

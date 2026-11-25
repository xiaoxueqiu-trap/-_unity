import os

p = r'Assets\Spine Examples\Scripts\Sample Components\SkeletonRenderTexture\SkeletonRenderTexture.cs'
b = open(p, 'rb').read()
s = b.decode('utf-8')

old1 = "\t\t\tpropertyBlock = new MaterialPropertyBlock();\r\n\t\t\tCreateQuadChild();\r\n\t\t}\r\n"
new1 = "\t\t\tpropertyBlock = new MaterialPropertyBlock();\r\n\t\t}\r\n"
assert s.count(old1) == 1, ('old1', s.count(old1))

old2 = "\t\tvoid OnEnable () {\r\n\t\t\tskeletonRenderer.OnMeshAndMaterialsUpdated += RenderOntoQuad;"
new2 = (
    "\t\tvoid OnEnable () {\r\n"
    "\t\t\t// \u5ef6\u8fdf\u5230\u542f\u7528\u65f6\u624d\u521b\u5efa RenderTexture quad\uff0c\u7ec4\u4ef6\u9ed8\u8ba4\u5173\u95ed\u65f6\u4e0d\u4f1a\u4ea7\u751f\u989d\u5916\u7269\u4f53/\u6750\u8d28\u5f00\u9500\r\n"
    "\t\t\tif (quad == null)\r\n"
    "\t\t\t\tCreateQuadChild();\r\n"
    "\t\t\tskeletonRenderer.OnMeshAndMaterialsUpdated += RenderOntoQuad;"
)
assert s.count(old2) == 1, ('old2', s.count(old2))

s = s.replace(old1, new1).replace(old2, new2)
open(p, 'wb').write(s.encode('utf-8'))
print('patched', p)

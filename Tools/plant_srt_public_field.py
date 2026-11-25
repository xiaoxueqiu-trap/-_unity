import os

p = r'Assets\Resources\物体\植物\plantparent.cs'
b = open(p, 'rb').read()
s = b.decode('utf-8')
orig = s

# 1) using
old_u = 'using Spine;\r\nusing Spine.Unity;\r\n'
new_u = 'using Spine;\r\nusing Spine.Unity;\r\nusing Spine.Unity.Examples;\r\n'
assert s.count(old_u) == 1
s = s.replace(old_u, new_u)

# 2) public field
old_f = '    [HideInInspector] public Sprite plant_self_card;\r\n    [HideInInspector] public GameObject plant_self_obj;\r\n'
new_f = ('    [HideInInspector] public Sprite plant_self_card;\r\n'
         '    [HideInInspector] public GameObject plant_self_obj;\r\n'
         '\r\n'
         '    // \u53d1\u5149/\u900f\u660e\u7528\u7684 SkeletonRenderTexture\uff08Spine \u7269\u4f53\u4e0a\uff09\uff0cAwake \u91cc\u81ea\u52a8\u67e5\u627e\u5e76\u9ed8\u8ba4\u5173\u95ed\r\n'
         '    public SkeletonRenderTexture skeletonRenderTexture;\r\n')
assert s.count(old_f) == 1
s = s.replace(old_f, new_f)

# 3) Awake
old_a = ('        // SkeletonRenderTexture \u9ed8\u8ba4\u5173\u95ed\uff0c\u53ea\u6709\u9700\u8981\u8c03\u900f\u660e\u5ea6\u65f6\u624d\u7531\u4ee3\u7801\u542f\u7528\r\n'
         '        var _skeletonRenderTexture = GetComponentInChildren<Spine.Unity.Examples.SkeletonRenderTexture>(true);\r\n'
         '        if (_skeletonRenderTexture != null)\r\n'
         '            _skeletonRenderTexture.enabled = false;\r\n')
new_a = ('        // SkeletonRenderTexture \u9ed8\u8ba4\u5173\u95ed\uff0c\u9700\u8981\u53d1\u5149/\u8c03\u900f\u660e\u5ea6\u65f6\u7531\u4ee3\u7801\u542f\u7528\r\n'
         '        if (skeletonRenderTexture == null)\r\n'
         '            skeletonRenderTexture = GetComponentInChildren<SkeletonRenderTexture>(true);\r\n'
         '        if (skeletonRenderTexture != null)\r\n'
         '            skeletonRenderTexture.enabled = false;\r\n')
assert s.count(old_a) == 1
s = s.replace(old_a, new_a)

assert s != orig
open(p, 'wb').write(s.encode('utf-8'))
print('patched', p)

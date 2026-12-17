import os, shutil

def read(p):
    b = open(p, 'rb').read()
    bom = b[:3] == b'\xef\xbb\xbf'
    try:
        s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
    except Exception:
        s = b.decode('gb18030'); enc = 'gb18030'
    sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
    return s.replace('\r\n', '\n').replace('\r', '\n'), enc, bom, sep

def write(p, t, enc, bom, sep):
    out = t.replace('\n', sep)
    data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
    if bom and enc == 'utf-8-sig':
        data = b'\xef\xbb\xbf' + data
    open(p, 'wb').write(data)

bak = r'Tools\BeforeScenePlantPumpkin'
os.makedirs(bak, exist_ok=True)

p = r'Assets\Resources\物体\场景物体\obj_scene_plant_create.cs'
shutil.copy2(p, os.path.join(bak, 'obj_scene_plant_create.cs'))
t, enc, bom, sep = read(p)

old = '''using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
'''
new = '''using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Spine.Unity;
using UnityEngine;
using UnityEngine.Rendering;
'''
assert t.count(old) == 1, t.count(old)
t = t.replace(old, new, 1)

old = '''    public Transform shadow_child;
    public SpriteRenderer shadow_spr;
'''
new = '''    public Transform shadow_child;
    public SpriteRenderer shadow_spr;
    [Header("南瓜头预览")]
    [SerializeField] private GameObject languatou_obj;
    [SerializeField] private SortingGroup languatou_group0;
    [SerializeField] private SortingGroup languatou_group1;
    [SerializeField] private SkeletonAnimation languatou_animation;
'''
assert t.count(old) == 1, t.count(old)
t = t.replace(old, new, 1)

old = '''        shadow_spr.sortingLayerName = layer_id;
        shadow_spr.sortingOrder = 0;
'''
new = '''        shadow_spr.sortingLayerName = layer_id;
        shadow_spr.sortingOrder = 0;

        //南瓜头：预览不显示 spr 精灵，改显示南瓜头 spine（0/1 两部分各自设 SortingGroup，动画不动）
        if (card_data.植物名字 == "南瓜头")
        {
            spr.gameObject.SetActive(false);
            if (languatou_obj != null)
                languatou_obj.SetActive(true);
            if (languatou_group1 != null)
            {
                languatou_group1.sortingLayerName = layer_id;
                languatou_group1.sortingOrder = depth;
            }
            if (languatou_group0 != null)
            {
                languatou_group0.sortingLayerName = layer_id;
                languatou_group0.sortingOrder = -depth;
            }
            if (languatou_animation != null)
                languatou_animation.timeScale = 0f;
        }
        else if (languatou_obj != null)
        {
            languatou_obj.SetActive(false);
        }
'''
assert t.count(old) == 1, t.count(old)
t = t.replace(old, new, 1)
assert t.count('{') == t.count('}'), (t.count('{'), t.count('}'))
write(p, t, enc, bom, sep)
print('obj_scene_plant_create.cs patched (enc %s)' % enc)

# ---- prefab：挂 4 个字段 ----
p = r'Assets\Resources\物体\场景物体\obj_scene_plant_create.prefab'
shutil.copy2(p, os.path.join(bak, 'obj_scene_plant_create.prefab'))
t, enc, bom, sep = read(p)
old = '''  is_huapen: 0
  is_imitate: 0
'''
new = '''  is_huapen: 0
  is_imitate: 0
  languatou_obj: {fileID: 6201296115122288413}
  languatou_group0: {fileID: 1261170909351417788}
  languatou_group1: {fileID: 6992153936343676349}
  languatou_animation: {fileID: 3599854721014338372}
'''
assert t.count(old) == 1, t.count(old)
t = t.replace(old, new, 1)
write(p, t, enc, bom, sep)
print('obj_scene_plant_create.prefab patched')

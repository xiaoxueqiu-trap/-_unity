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

bak = r'Tools\BeforeScenePlantExtraPumpkin'
os.makedirs(bak, exist_ok=True)

p = r'Assets\Resources\物体\场景物体\obj_scene_plant_create.cs'
shutil.copy2(p, os.path.join(bak, 'obj_scene_plant_create.cs'))
t, enc, bom, sep = read(p)

# 1) 字段
old = '''    [Header("南瓜头预览")]
    [SerializeField] private GameObject languatou_obj;
    [SerializeField] private SortingGroup languatou_group0;
    [SerializeField] private SortingGroup languatou_group1;
    [SerializeField] private SkeletonAnimation languatou_animation;
'''
new = '''    [Header("南瓜头预览")]
    [SerializeField] private GameObject languatou_obj;
    [SerializeField] private SortingGroup languatou_group0;
    [SerializeField] private SortingGroup languatou_group1;
    [SerializeField] private SkeletonAnimation languatou_animation;
    [Header("该格是否额外创建南瓜头（原本植物照常显示，南瓜头盖在上面）")]
    public bool extra_languatou = false;
    [SerializeField] private Card_data languatou_card;
'''
assert t.count(old) == 1, ('fields', t.count(old))
t = t.replace(old, new, 1)

# 2) On_Start_Init 里南瓜头段
old = '''        //南瓜头：预览不显示 spr 精灵，改显示南瓜头 spine（0/1 两部分各自设 SortingGroup，动画不动）
        if (card_data.植物名字 == "\\u5357\\u74DC\\u5934")   //南瓜头
        {
            //只关掉 spr 的图片显示（保留它的子物体 shadow）
            spr.enabled = false;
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
        else
        {
            spr.enabled = true;
            if (languatou_obj != null)
                languatou_obj.SetActive(false);
        }
'''
new = '''        //南瓜头：预览不显示 spr 精灵，改显示南瓜头 spine（0/1 两部分各自设 SortingGroup，动画不动）
        //extra_languatou 为真时：原本植物 spr 照常显示，额外再显示南瓜头，南瓜头 1 部分压到原本植物上方（depth+1）
        bool is_languatou = card_data.植物名字 == "\\u5357\\u74DC\\u5934";   //南瓜头
        bool show_languatou = is_languatou || extra_languatou;
        //只关掉 spr 的图片显示（保留它的子物体 shadow）；额外南瓜头时 spr 不关
        spr.enabled = !is_languatou;
        if (show_languatou)
        {
            if (languatou_obj != null)
                languatou_obj.SetActive(true);
            if (languatou_group1 != null)
            {
                languatou_group1.sortingLayerName = layer_id;
                //额外南瓜头盖在原本植物上方；原本就是南瓜头时与 spr 同层
                languatou_group1.sortingOrder = extra_languatou ? depth + 1 : depth;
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
assert t.count(old) == 1, ('startinit', t.count(old))
t = t.replace(old, new, 1)

# 3) Update 里同时创建
old = '''        p_and_z_script.scr_plant_create(card_data, transform.position, is_imitate);
        
        Destroy(gameObject);
'''
new = '''        p_and_z_script.scr_plant_create(card_data, transform.position, is_imitate);
        //额外南瓜头：战斗开始后同时创建原本植物和南瓜头
        if (extra_languatou && languatou_card != null && card_data.植物名字 != "\\u5357\\u74DC\\u5934")
            p_and_z_script.scr_plant_create(languatou_card, transform.position, false);
        
        Destroy(gameObject);
'''
assert t.count(old) == 1, ('update', t.count(old))
t = t.replace(old, new, 1)
assert t.count('{') == t.count('}'), (t.count('{'), t.count('}'))
write(p, t, enc, bom, sep)
print('cs patched (enc %s)' % enc)

# 4) prefab 字段
p = r'Assets\Resources\物体\场景物体\obj_scene_plant_create.prefab'
shutil.copy2(p, os.path.join(bak, 'obj_scene_plant_create.prefab'))
t, enc, bom, sep = read(p)
old = '''  languatou_obj: {fileID: 6201296115122288413}
  languatou_group0: {fileID: 1261170909351417788}
  languatou_group1: {fileID: 6992153936343676349}
  languatou_animation: {fileID: 3599854721014338372}
'''
new = '''  languatou_obj: {fileID: 6201296115122288413}
  languatou_group0: {fileID: 1261170909351417788}
  languatou_group1: {fileID: 6992153936343676349}
  languatou_animation: {fileID: 3599854721014338372}
  extra_languatou: 0
  languatou_card: {fileID: 11400000, guid: ffc5a0232cc4be649bc92218bea6fca4, type: 2}
'''
assert t.count(old) == 1, ('prefab', t.count(old))
t = t.replace(old, new, 1)
write(p, t, enc, bom, sep)
print('prefab patched')

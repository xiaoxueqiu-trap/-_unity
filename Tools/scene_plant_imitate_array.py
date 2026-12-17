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

bak = r'Tools\BeforeScenePlantImitateArray'
os.makedirs(bak, exist_ok=True)

p = r'Assets\Resources\物体\场景物体\obj_scene_plant_create.cs'
shutil.copy2(p, os.path.join(bak, 'obj_scene_plant_create.cs'))
t, enc, bom, sep = read(p)

# 1) is_imitate -> bool[4]
old = '''    [Header("是否为模仿植物")]
    public bool is_imitate = false;
'''
new = '''    [Header("是否为模仿植物：0原本植物 1南瓜头 2荷叶 3花盆")]
    public bool[] is_imitate = new bool[4];
'''
assert t.count(old) == 1, ('field', t.count(old))
t = t.replace(old, new, 1)

# 2) 南瓜头根 MeshRenderer 引用字段
old = '''    [SerializeField] private SkeletonAnimation languatou_animation;
    [SerializeField] private Card_data languatou_card;
'''
new = '''    [SerializeField] private SkeletonAnimation languatou_animation;
    [SerializeField] private Renderer languatou_renderer;
    [SerializeField] private Card_data languatou_card;
'''
assert t.count(old) == 1, ('renderer field', t.count(old))
t = t.replace(old, new, 1)

# 3) 灰色绘制段 -> 4 个植物分别处理
old = '''        _propBlock = new MaterialPropertyBlock();
        
        // 获取当前属性块
        spr.GetPropertyBlock(_propBlock);
        if (is_imitate)
        {
            _propBlock.SetFloat("_isGray", 1);
            _propBlock.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));
            _propBlock.SetFloat("_Grayscale", card_data.模仿灰色倍率.x);
            _propBlock.SetFloat("GrayIntensity", card_data.模仿灰色倍率.y);
            _propBlock.SetFloat("_RValue", 0.7f);
            _propBlock.SetFloat("_GValue", 0.7f);
            _propBlock.SetFloat("_BValue", 0.2f);
        }
        else
            _propBlock.SetFloat("_isGray", 0);
        // 应用修改
        spr.SetPropertyBlock(_propBlock);
    }
'''
new = '''        _propBlock = new MaterialPropertyBlock();

        //模仿灰色：0原本植物 1南瓜头 2荷叶 3花盆，各自独立控制
        set_imitate_gray(spr, card_data, get_imitate(0));
        if (is_huapen == 1)
            set_imitate_gray(heye_spr, heye, get_imitate(2));
        if (is_huapen == 2)
            set_imitate_gray(huapen_spr, huapen, get_imitate(3));
        if (show_languatou)
            set_languatou_imitate_gray(is_languatou ? card_data : languatou_card, get_imitate(1));
    }

    //读取模仿开关（0原本植物 1南瓜头 2荷叶 3花盆）
    private bool get_imitate(int index)
    {
        return is_imitate != null && index < is_imitate.Length && is_imitate[index];
    }

    //SpriteRenderer 模仿灰色绘制（和原本植物 spr 的绘制一致）
    private void set_imitate_gray(SpriteRenderer sr, Card_data data, bool gray)
    {
        if (sr == null)
            return;
        sr.GetPropertyBlock(_propBlock);
        if (gray && data != null)
        {
            _propBlock.SetFloat("_isGray", 1);
            _propBlock.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));
            _propBlock.SetFloat("_Grayscale", data.模仿灰色倍率.x);
            _propBlock.SetFloat("GrayIntensity", data.模仿灰色倍率.y);
            _propBlock.SetFloat("_RValue", 0.7f);
            _propBlock.SetFloat("_GValue", 0.7f);
            _propBlock.SetFloat("_BValue", 0.2f);
        }
        else
            _propBlock.SetFloat("_isGray", 0);
        sr.SetPropertyBlock(_propBlock);
    }

    //南瓜头 spine 的模仿灰色绘制：参考 Event_languatou(plantparent.draw_event) 的做法，
    //灰色参数设在主 MeshRenderer 上，SkeletonRenderSeparator.copyPropertyBlock 会复制到 0/1 两个 part
    private void set_languatou_imitate_gray(Card_data data, bool gray)
    {
        if (languatou_renderer == null)
            return;
        languatou_renderer.GetPropertyBlock(_propBlock);
        if (gray && data != null)
        {
            _propBlock.SetFloat("_isGray", 1);
            _propBlock.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));
            _propBlock.SetFloat("_Grayscale", data.模仿灰色倍率.x);
            _propBlock.SetFloat("GrayIntensity", data.模仿灰色倍率.y);
            _propBlock.SetFloat("_RValue", 0.7f);
            _propBlock.SetFloat("_GValue", 0.7f);
            _propBlock.SetFloat("_BValue", 0.2f);
        }
        else
            _propBlock.SetFloat("_isGray", 0);
        languatou_renderer.SetPropertyBlock(_propBlock);
    }
'''
assert t.count(old) == 1, ('gray block', t.count(old))
t = t.replace(old, new, 1)

# 4) Update：创建时传递对应 is_imitate
old = '''        switch (is_huapen)
        {
            case 1:
                p_and_z_script.scr_plant_create(heye, transform.position, false);
                break;
            case 2:
                p_and_z_script.scr_plant_create(huapen, transform.position, false);
                break;
        }
        p_and_z_script.scr_plant_create(card_data, transform.position, is_imitate);
        //额外南瓜头：战斗开始后同时创建原本植物和南瓜头
        if (extra_languatou && languatou_card != null && card_data.植物名字 != "南瓜头")
            p_and_z_script.scr_plant_create(languatou_card, transform.position, false);
'''
new = '''        switch (is_huapen)
        {
            case 1:
                p_and_z_script.scr_plant_create(heye, transform.position, get_imitate(2));
                break;
            case 2:
                p_and_z_script.scr_plant_create(huapen, transform.position, get_imitate(3));
                break;
        }
        p_and_z_script.scr_plant_create(card_data, transform.position, get_imitate(0));
        //额外南瓜头：战斗开始后同时创建原本植物和南瓜头
        if (extra_languatou && languatou_card != null && card_data.植物名字 != "南瓜头")
            p_and_z_script.scr_plant_create(languatou_card, transform.position, get_imitate(1));
'''
assert t.count(old) == 1, ('update', t.count(old))
t = t.replace(old, new, 1)
assert t.count('{') == t.count('}'), (t.count('{'), t.count('}'))
write(p, t, enc, bom, sep)
print('cs patched (enc %s)' % enc)

# 5) prefab：is_imitate 变数组 + 挂 languatou_renderer
p = r'Assets\Resources\物体\场景物体\obj_scene_plant_create.prefab'
shutil.copy2(p, os.path.join(bak, 'obj_scene_plant_create.prefab'))
t, enc, bom, sep = read(p)
old = '  is_imitate: 0\n'
assert t.count(old) == 1, ('prefab is_imitate', t.count(old))
t = t.replace(old, '  is_imitate: 0000\n', 1)
if 'languatou_renderer' not in t:
    old = '  languatou_animation: {fileID: 3599854721014338372}\n'
    assert t.count(old) == 1
    t = t.replace(old, old + '  languatou_renderer: {fileID: 8154639037361122032}\n', 1)
write(p, t, enc, bom, sep)
print('prefab patched')

# 6) 场景里旧的 is_imitate(bool) 覆盖 -> 数组覆盖
scenes = [r'Assets\Resources\房间\r_roof.unity', r'Assets\Resources\房间\第一期.unity', r'Assets\Resources\房间\第二期.unity']
for sp in scenes:
    if not os.path.exists(sp):
        print('missing scene', sp); continue
    shutil.copy2(sp, os.path.join(bak, os.path.basename(sp)))
    t, enc, bom, sep = read(sp)
    lines = t.split('\n')
    out = []
    i = 0
    n1 = n0 = 0
    while i < len(lines):
        l = lines[i]
        if l.strip() == 'propertyPath: is_imitate' and i >= 1 and 'guid: 468a435d1054fad42bdbb791f7302dff' in lines[i - 1]:
            # 上两行是 target，后一行是 value，再后一行 objectReference
            val = lines[i + 1].strip()
            assert val.startswith('value: '), (sp, i, val)
            v = val.split(':', 1)[1].strip()
            assert lines[i + 2].strip() == 'objectReference: {fileID: 0}', (sp, i, lines[i + 2])
            if v == '0':
                # 删掉这三行（propertyPath / value / objectReference）
                n0 += 1
                i += 3
                continue
            elif v == '1':
                indent = l[:len(l) - len(l.lstrip())]
                out.append(indent + 'propertyPath: is_imitate.Array.data[0]')
                out.append(lines[i + 1])
                out.append(lines[i + 2])
                n1 += 1
                i += 3
                continue
            else:
                raise Exception(('unexpected value', sp, i, v))
        out.append(l)
        i += 1
    t = '\n'.join(out)
    write(sp, t, enc, bom, sep)
    print('scene', os.path.basename(sp), 'is_imitate true->data[0]:', n1, 'false removed:', n0)

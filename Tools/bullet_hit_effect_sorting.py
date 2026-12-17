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
    d = t.replace('\n', sep).encode('gb18030' if enc == 'gb18030' else 'utf-8')
    if bom and enc == 'utf-8-sig':
        d = b'\xef\xbb\xbf' + d
    open(p, 'wb').write(d)

bak = r'Tools\BeforeBulletHitEffectSorting'
os.makedirs(bak, exist_ok=True)
base = r'Assets\Resources\物体\子弹'

# ---------- A：shootbulletparent 系（death_partical(obj) 里已经有目标） ----------
for f in ['Event_baozi.cs', 'Event_bean.cs', 'Event_boss_bean.cs', 'Event_jianci_bullet.cs', 'Event_star.cs']:
    p = os.path.join(base, f)
    shutil.copy2(p, os.path.join(bak, f))
    t, enc, bom, sep = read(p)
    old = '''        if (obj)
        {
            pos = obj.bullet_get_pos_offset + obj.view_pos;
        }
'''
    new = '''        if (obj)
        {
            pos = obj.bullet_get_pos_offset + obj.view_pos;
            //打中目标：特效用目标的图层/排序，显示在目标前面
            _layer_id = obj.layer_id;
            _layer_num = obj.zhanwei_nowid + 1;
        }
'''
    assert t.count(old) == 1, (f, t.count(old))
    t = t.replace(old, new, 1)
    assert t.count('{') == t.count('}')
    write(p, t, enc, bom, sep)
    print('A patched', f)

# ---------- B：throwbulletparent 系（命中信息在 Update，特效在 On_Despawn） ----------
hit_anchors = {
    'Event_butter.cs': '''                p_and_z_script.scr_hurt_calculate(atk, obj, obj_self, 0, 0, 1);
                obj.butter = 3;
                Despawn();
''',
    'Event_juanxincai.cs': '''                (is_def, is_no_sound) = p_and_z_script.scr_hurt_calculate(atk, obj, obj_self, 2, 0, 1);
                Despawn();
''',
    'Event_melom.cs': '''                p_and_z_script.scr_hurt_calculate(atk, obj, obj_self, 2, 0, 1);
                Despawn();
''',
    'Event_wintermelom.cs': '''                p_and_z_script.scr_hurt_calculate(atk, obj, obj_self, 2, 0, 1);
                Despawn();
''',
}
for f, anchor in hit_anchors.items():
    p = os.path.join(base, f)
    shutil.copy2(p, os.path.join(bak, f))
    t, enc, bom, sep = read(p)
    # 1) 字段（类声明后）
    cls_line = [l for l in t.split('\n') if l.startswith('public class ')][0]
    old_cls = cls_line + '\n{\n'
    new_cls = cls_line + '\n{\n    //打中的目标：命中特效按目标的图层/排序显示在目标前面\n    private gongyuan_parent hit_obj;\n'
    assert t.count(old_cls) == 1, (f, 'class')
    t = t.replace(old_cls, new_cls, 1)
    # 2) On_Start_Init 重置
    old = '        base.On_Start_Init();\n'
    new = '        base.On_Start_Init();\n        hit_obj = null;\n'
    assert t.count(old) == 1, (f, 'startinit', t.count(old))
    t = t.replace(old, new, 1)
    # 3) 命中时记录目标
    assert t.count(anchor) == 1, (f, 'hit anchor', t.count(anchor))
    new_anchor = anchor.replace('                Despawn();', '                hit_obj = obj;\n                Despawn();')
    t = t.replace(anchor, new_anchor, 1)
    # 4) On_Despawn 用目标的图层/排序
    old = '        global.instance_create<UnitScript>'
    line = [l for l in t.split('\n') if l.strip().startswith(old.strip()) and 'sorting_set(o, layer_id, 0)' in l][0]
    pre = '''        var _layer_id = layer_id;
        var _layer_num = 0;
        if (hit_obj != null)
        {
            _layer_id = hit_obj.layer_id;
            _layer_num = hit_obj.zhanwei_nowid + 1;
        }
'''
    new_line = line.replace('global.sorting_set(o, layer_id, 0)', 'global.sorting_set(o, _layer_id, _layer_num)')
    assert t.count(line + '\n') == 1, (f, 'sortline')
    t = t.replace(line + '\n', pre + new_line + '\n', 1)
    assert t.count('{') == t.count('}')
    write(p, t, enc, bom, sep)
    print('B patched', f)

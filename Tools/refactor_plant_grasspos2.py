import re

P = r'Assets\Resources\物体\植物\plantparent.cs'
raw = open(P, 'rb').read()
bom = raw[:3] == b'\xef\xbb\xbf'
s = raw.decode('utf-8-sig')
nl = '\r\n' if '\r\n' in s else '\n'
L = s.split(nl)


def find(pred, start=0, end=None):
    end = len(L) if end is None else end
    for i in range(start, end):
        if pred(L[i]):
            return i
    return -1


def block_end(i):
    depth = 0
    started = False
    for j in range(i, len(L)):
        depth += L[j].count('{') - L[j].count('}')
        if '{' in L[j]:
            started = True
        if started and depth == 0:
            return j
    raise RuntimeError('unclosed from %d' % (i + 1))


def func_line(sig):
    i = find(lambda l: l.strip().startswith(sig))
    assert i >= 0, sig
    # 找到 { 那一行
    j = i
    while '{' not in L[j]:
        j += 1
    return j


awake = func_line('protected override void Awake()')
start = func_line('protected override void Start()')
update = func_line('protected virtual void Update()')
place = func_line('public virtual plantparent place_set(')
delete = func_line('public virtual void delete_this()')
undelete = func_line('protected virtual void undelete_this()')
squash_f = func_line('public void scr_squash(')

edits = []

# 1) 字段
i = find(lambda l: l.strip() == '[HideInInspector] public Vector3Int temp_grasspos;')
assert i >= 0
edits.append((i, i, [
    L[i],
    '    //本植物占的所有格子，[0] 固定是主格（temp_grasspos）',
    '    [HideInInspector] public List<Vector3Int> grasspos_list = new List<Vector3Int>();',
    '    //额外占格（相对主格的偏移），如加农炮占两格就填 (1,0)',
    '    [Header("额外占格（相对主格偏移）")]',
    '    public Vector2Int[] occupy_offset = new Vector2Int[0];',
]))

# 2) 辅助方法
i = find(lambda l: l.strip() == 'public void layer_set()')
assert i >= 0
end = block_end(i)
helpers = [
    '',
    '    //========== 多格植物：占格列表 ==========',
    '    //子类可以重写（比如朝左时额外占格要镜像）',
    '    protected virtual Vector2Int[] OccupiedOffsets()',
    '    {',
    '        return occupy_offset;',
    '    }',
    '',
    '    public static bool grasspos_valid(Vector3Int p)',
    '    {',
    '        return p.x >= 1 && p.x <= 9 && p.y >= 1 && p.y <= global.本关行数;',
    '    }',
    '',
    '    //按主格刷新占格列表（[0] = 主格，其余 = 主格 + 偏移）',
    '    public void grasspos_list_set(Vector3Int main_pos)',
    '    {',
    '        temp_grasspos = main_pos;',
    '        grasspos_list.Clear();',
    '        grasspos_list.Add(main_pos);',
    '        var offs = OccupiedOffsets();',
    '        if (offs != null)',
    '        {',
    '            for (int i = 0; i < offs.Length; i++)',
    '                grasspos_list.Add(new Vector3Int(main_pos.x + offs[i].x, main_pos.y + offs[i].y, 0));',
    '        }',
    '    }',
    '',
    '    //遍历所有有效占格（自动过滤越界）',
    '    public IEnumerable<Vector3Int> grasspos_all()',
    '    {',
    '        for (int i = 0; i < grasspos_list.Count; i++)',
    '        {',
    '            if (grasspos_valid(grasspos_list[i]))',
    '                yield return grasspos_list[i];',
    '        }',
    '    }',
    '',
    '    //把 this 加进 / 移出它占的每个格子的 terrain 列表',
    '    protected void terrain_register(bool add)',
    '    {',
    '        foreach (var p in grasspos_all())',
    '        {',
    '            var info = global.terrain.terrain_infos[p.y - 1];',
    '            switch (carddata.植物名字)',
    '            {',
    '                case "睡莲":',
    '                    if (this is Event_heye h)',
    '                        terrain_list_set(info.heye[p.x - 1], h, add);',
    '                    break;',
    '                case "花盆":',
    '                    if (this is Event_huapen h2)',
    '                        terrain_list_set(info.huapen[p.x - 1], h2, add);',
    '                    break;',
    '                default:',
    '                    if (carddata.水上植物 || carddata.瓦片上植物)',
    '                        terrain_list_set(info.teshu_plant[p.x - 1], this, add);',
    '                    else',
    '                        terrain_list_set(info.plants[p.x - 1], this, add);',
    '                    break;',
    '            }',
    '        }',
    '    }',
    '',
    '    static void terrain_list_set(List<plantparent> list, plantparent plant, bool add)',
    '    {',
    '        if (add)',
    '        {',
    '            if (!list.Contains(plant))',
    '                list.Add(plant);',
    '        }',
    '        else',
    '            list.Remove(plant);',
    '    }',
]
edits.append((end + 1, end, helpers))

# 3) Awake
i = find(lambda l: l == '            temp_grasspos = grass_script.scr_grass_reversal(end_pos.x, end_pos.y, false);', awake)
assert i > awake, ('awake reg', i)
j = find(lambda l: l.strip().startswith('if (temp_grasspos.x >= 1'), i)
end = block_end(j)
edits.append((i, end, [
    '            grasspos_list_set(grass_script.scr_grass_reversal(end_pos.x, end_pos.y, false));',
    '            terrain_register(true);',
]))

# 4) Start
i = find(lambda l: l == '        temp_grasspos = grass_script.scr_grass_reversal(end_pos.x, end_pos.y, false);', start)
assert i > start, ('start reg', i)
j = find(lambda l: l.strip().startswith('if (temp_grasspos.x >= 1'), i)
end = block_end(j)
edits.append((i, end, [
    '        grasspos_list_set(grass_script.scr_grass_reversal(end_pos.x, end_pos.y, false));',
    '        terrain_register(true);',
]))

# 5) Update 冰冻/封印
i = find(lambda l: l.strip().startswith('if (temp_grasspos.x >= 1 && temp_grasspos.x <= 9'), update)
assert i > update, ('update check', i)
assert L[i + 1].strip().startswith('if (ice > 0'), L[i + 1]
j = i + 1
while 'ice_speed = 1;' not in L[j]:
    j += 1
edits.append((i, j, [
    '        //多格植物：占的任意一格被封就算减速（boss7_fenyin 逐格检查）',
    '        bool _fenyin = false;',
    '        for (int i = 0; i < grasspos_list.Count; i++)',
    '        {',
    '            var _p = grasspos_list[i];',
    '            if (!grasspos_valid(_p))',
    '                continue;',
    '            if (global.terrain.terrain_infos[_p.y - 1].boss7_fenyin[_p.x - 1])',
    '            {',
    '                _fenyin = true;',
    '                break;',
    '            }',
    '        }',
    '        if (ice > 0 || butter > 0 || (sleep && !no_sleep && !is_sleep_animation) || dizzy > 0 || _fenyin || is_delete_nospeed || global.is_shiting > 0)',
    '            ice_speed = 0;',
    '        else',
    '            ice_speed = 1;',
]))

# 6) place_set 移动
i = find(lambda l: l == '        var grasspos = grass_script.scr_grass_reversal(end_pos.x, end_pos.y,false);', place)
assert i > place, ('place', i)
assert L[i + 1].strip() == 'if (grasspos != temp_grasspos)'
end = block_end(i + 1)
edits.append((i, end, [
    '        var grasspos = grass_script.scr_grass_reversal(end_pos.x, end_pos.y,false);',
    '        if (grasspos != temp_grasspos)',
    '        {',
    '            //多格植物：先清掉旧的所有占格，再按新主格刷新占格表并重新注册',
    '            terrain_register(false);',
    '            grasspos_list_set(grasspos);',
    '            terrain_register(true);',
    '        }',
]))

# 7) delete_this
i = find(lambda l: l == '            var grasspos = grass_script.scr_grass_reversal(end_pos.x, end_pos.y, false);', delete)
assert i > delete, ('delete', i)
j = find(lambda l: l.strip().startswith('if (grasspos.x >= 1'), i)
end = block_end(j)
edits.append((i, end, [
    '            //多格植物：把 this 从所有占格里注销',
    '            terrain_register(false);',
]))

# 8) undelete_this
i = find(lambda l: l == '            temp_grasspos = grass_script.scr_grass_reversal(end_pos.x, end_pos.y, false);', undelete)
assert i > undelete, ('undelete', i)
j = find(lambda l: l.strip().startswith('if (temp_grasspos.x >= 1'), i)
end = block_end(j)
edits.append((i, end, [
    '            grasspos_list_set(grass_script.scr_grass_reversal(end_pos.x, end_pos.y, false));',
    '            terrain_register(true);',
]))

# 9) scr_squash
i = find(lambda l: l.strip().startswith('if (temp_grasspos.x >= 1 && temp_grasspos.x <= 9'), squash_f)
assert i > squash_f, ('squash', i)
end = block_end(i)
squash = [
    '        //多格植物：本植物占的每一格里的植物都要被压扁（同一棵只处理一次）',
    '        var squashed = new HashSet<plantparent>();',
    '        foreach (var p in grasspos_all())',
    '        {',
    '            var te = global.terrain.terrain_infos[p.y - 1];',
    '',
    '            foreach (var obj in te.huapen[p.x - 1].ToArray())',
    '            {',
    '                if (obj == null || !squashed.Add(obj))',
    '                    continue;',
    '                if (obj.gameObject == gameObject && not_me)',
    '                    continue;',
    '',
    '                var a = global.instance_create(plant_prefab.obj_plant_squash, view_pos - new Vector3(0, global.zombie_first_dy), Quaternion.identity, layer_id, 0).GetComponent<Event_plant_squash>();',
    '                a.sprite = obj.plant_self_card;',
    '                obj.scr_die(obj.is_fuhuo, obj.is_toumin);',
    '                sound = true;',
    '            }',
    '            foreach (var obj in te.heye[p.x - 1].ToArray())',
    '            {',
    '                if (obj == null || !squashed.Add(obj))',
    '                    continue;',
    '                if (obj.gameObject == gameObject && not_me)',
    '                    continue;',
    '',
    '                var a = global.instance_create(plant_prefab.obj_plant_squash, view_pos - new Vector3(0, global.zombie_first_dy), Quaternion.identity, layer_id, 0).GetComponent<Event_plant_squash>();',
    '                a.sprite = obj.plant_self_card;',
    '                obj.scr_die(obj.is_fuhuo, obj.is_toumin);',
    '                sound = true;',
    '            }',
    '            foreach (var obj in te.plants[p.x - 1].ToArray())',
    '            {',
    '                if (obj == null || !squashed.Add(obj))',
    '                    continue;',
    '                if (obj.gameObject == gameObject && not_me)',
    '                    continue;',
    '',
    '                if (!obj.is_no_squash)',
    '                {',
    '                    var a = global.instance_create(plant_prefab.obj_plant_squash, view_pos - new Vector3(0, global.zombie_first_dy), Quaternion.identity, layer_id, 0).GetComponent<Event_plant_squash>();',
    '                    a.sprite = obj.plant_self_card;',
    '                    obj.scr_die(obj.is_fuhuo, obj.is_toumin);',
    '                    sound = true;',
    '                }',
    '                else',
    '                {',
    '                    p_and_z_script.scr_hurt_calculate(500, obj, this, 0);',
    '                }',
    '            }',
    '        }',
]
edits.append((i, end, squash))

edits.sort(key=lambda e: e[0], reverse=True)
for a, b, new_lines in edits:
    L = L[:a] + new_lines + L[b + 1:]

out = nl.join(L)
d = out.encode('utf-8')
if bom:
    d = b'\xef\xbb\xbf' + d
open(P, 'wb').write(d)
print('plantparent patched; braces', out.count('{'), out.count('}'), 'lines', len(L))

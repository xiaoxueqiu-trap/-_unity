import os

def read(p):
    b = open(p, 'rb').read()
    bom = b[:3] == b'\xef\xbb\xbf'
    try:
        s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
    except Exception:
        s = b.decode('gb18030'); enc = 'gb18030'
    sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
    return s.replace(sep, '\n'), enc, bom, sep

def write(p, t, enc, bom, sep):
    out = t.replace('\n', sep)
    data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
    if bom and enc == 'utf-8-sig':
        data = b'\xef\xbb\xbf' + data
    open(p, 'wb').write(data)

def find_func(t, sig):
    i = t.find(sig)
    assert i >= 0, ('sig not found: ' + sig[:50])
    ob = t.index('{', i)
    depth = 0
    for k in range(ob, len(t)):
        if t[k] == '{':
            depth += 1
        elif t[k] == '}':
            depth -= 1
            if depth == 0:
                return i, k + 1
    raise Exception('brace mismatch')

# ================= Event_terrain.cs =================
p = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'Event_terrain.cs' in fs:
        p = os.path.join(dp, 'Event_terrain.cs')
        break
t, enc, bom, sep = read(p)
b0 = (t.count('{'), t.count('}'))

# 1) fuhuo_obj 字段改成固定 5 层
old = '''        public List<plantparent>[] fuhuo_obj = new List<plantparent>[9]
            .Select(_ => new List<plantparent>())
            .ToArray();'''
new = '''        //梦魂：每格固定 5 层 —— 0 特殊地形植物 / 1 零类(底座) / 2 二类(外壳) / 3 一类(本体) / 4 三类
        public plantparent[][] fuhuo_obj = Enumerable.Range(0, 9)
            .Select(_ => new plantparent[5])
            .ToArray();'''
assert t.count(old) == 1, ('fuhuo_obj field', t.count(old))
t = t.replace(old, new, 1)

# 2) 层级常量 + 映射
anchor = '    public void scr_toumin(Vector3Int pos,Sprite spr,GameObject obj)'
assert t.count(anchor) == 1, ('anchor toumin', t.count(anchor))
consts = '''    //梦魂层级（固定 5 层）
    public const int FUHUO_特殊地形 = 0;
    public const int FUHUO_零类 = 1;
    public const int FUHUO_二类 = 2;
    public const int FUHUO_一类 = 3;
    public const int FUHUO_三类 = 4;
    public const int FUHUO_LAYER_NUM = 5;

    //植物对应的梦魂层级
    public static int fuhuo_layer(plantparent p)
    {
        if (p == null || p.carddata == null)
            return FUHUO_一类;

        var c = p.carddata;
        //能种在特殊地形上的植物（水上）单独一层
        if (c.水上植物 && c.植物类型 != Card_data.plant_zhonglei.零类)
            return FUHUO_特殊地形;

        switch (c.植物类型)
        {
            case Card_data.plant_zhonglei.零类: return FUHUO_零类;
            case Card_data.plant_zhonglei.二类: return FUHUO_二类;
            case Card_data.plant_zhonglei.三类: return FUHUO_三类;
            default: return FUHUO_一类;
        }
    }

''' + anchor
t = t.replace(anchor, consts, 1)

# 3) scr_fuhuo 替换（直到 dis_toumin 之前）
i, e = find_func(t, '    public void scr_fuhuo(Vector3Int pos, plantparent obj)')
dismark = t.find('    public void dis_toumin(Vector3Int pos)', e)
new_scr = '''    //把一个梦魂记进它占据的每一格的对应层级（主格 + 副格）
    private void set_fuhuo_slot(Vector3Int cell, int layer, plantparent obj)
    {
        if (cell.x < 1 || cell.x > 9 || cell.y < 1 || cell.y > global.本关行数)
            return;
        if (cell.y - 1 >= terrain_infos.Length)
            return;

        var slot = terrain_infos[cell.y - 1].fuhuo_obj[cell.x - 1];
        var old = slot[layer];
        if (old != null && old != obj)
        {
            //同层替换：旧梦魂主副格的记录一起清掉
            dis_fuhuo(old);
            old.is_fuhuo = true;    // 让它的 OnDestroy 不再走 dis_fuhuo
            if (old.gameObject != null)
                Destroy(old.gameObject);
        }
        slot[layer] = obj;
    }

    public void scr_fuhuo(Vector3Int pos, plantparent obj)
    {
        if (obj == null || obj.carddata == null)
            return;

        var layer = fuhuo_layer(obj);
        obj.fuhuo_cells.Clear();

        //主格 + 其它占格都写同一层（多格植物占多格梦魂）
        foreach (var cell in obj.grasspos_all())
        {
            set_fuhuo_slot(cell, layer, obj);
            obj.fuhuo_cells.Add(cell);
        }

        obj.fuhuo_pos = pos;
    }

'''
t = t[:i] + new_scr + t[dismark:]

# 4) dis_fuhuo 替换
i, e = find_func(t, '    public void dis_fuhuo(plantparent obj)')
new_dis = '''    public void dis_fuhuo(plantparent obj)
    {
        if (obj == null)
            return;

        var cleared = false;

        if (obj.fuhuo_cells != null)
        {
            for (int i = 0; i < obj.fuhuo_cells.Count; i++)
            {
                var cell = obj.fuhuo_cells[i];
                if (cell.x < 1 || cell.x > 9 || cell.y < 1 || cell.y > global.本关行数)
                    continue;
                if (cell.y - 1 >= terrain_infos.Length)
                    continue;

                var slot = terrain_infos[cell.y - 1].fuhuo_obj[cell.x - 1];
                for (int l = 0; l < FUHUO_LAYER_NUM; l++)
                {
                    if (slot[l] == obj)
                    {
                        slot[l] = null;
                        cleared = true;
                    }
                }
            }
            obj.fuhuo_cells.Clear();
        }

        //兼容：没有记录占格时按主格清
        if (!cleared && obj.fuhuo_pos.x >= 1 && obj.fuhuo_pos.x <= 9 &&
            obj.fuhuo_pos.y >= 1 && obj.fuhuo_pos.y <= global.本关行数)
        {
            var slot = terrain_infos[obj.fuhuo_pos.y - 1].fuhuo_obj[obj.fuhuo_pos.x - 1];
            for (int l = 0; l < FUHUO_LAYER_NUM; l++)
            {
                if (slot[l] == obj)
                    slot[l] = null;
            }
        }
    }

'''
t = t[:i] + new_dis + t[e:]

# 5) make_fuhuo 替换（到 fuhuo_plant 之前）
i, e = find_func(t, '    public void make_fuhuo(Vector3Int pos)')
fpm = t.find('    private void fuhuo_plant(plantparent plant)', e)
new_make = '''    public void make_fuhuo(Vector3Int pos)
    {
        if (pos.x < 1 || pos.x > 9 || pos.y < 1 || pos.y > global.本关行数)
            return;

        var info = terrain_infos[pos.y - 1];
        var slot = info.fuhuo_obj[pos.x - 1];

        bool any = false;
        for (int i = 0; i < FUHUO_LAYER_NUM; i++)
            if (slot[i] != null) { any = true; break; }
        if (!any)
            return;

        var obs = info.terrain[pos.x - 1];

        if (obs != mood.无)
        {
            if (obs == mood.不可部署)
                return;

            if (info.heye[pos.x - 1].Count <= 0 && info.huapen[pos.x - 1].Count <= 0)
            {
                //特殊地形植物层
                if (obs == mood.水 && slot[FUHUO_特殊地形] != null)
                {
                    try_fuhuo(slot[FUHUO_特殊地形]);
                    if (slot[FUHUO_二类] != null && slot[FUHUO_特殊地形].carddata.植物名字 == "猫尾草")
                        try_fuhuo(slot[FUHUO_二类]);
                    return;
                }

                //底座层
                if (slot[FUHUO_零类] == null)
                    return;
                try_fuhuo(slot[FUHUO_零类]);
            }
        }

        //本体 / 外壳层：二类、一类、三类
        for (int layer = FUHUO_二类; layer <= FUHUO_三类; layer++)
        {
            var plant = slot[layer];
            if (plant == null)
                continue;

            try_fuhuo(plant);
        }
    }

    //尝试复活一株梦魂：多格梦魂要求它占的每一格都能复活
    private bool try_fuhuo(plantparent ghost)
    {
        if (ghost == null)
            return false;

        //同帧防重：一次爆炸 3×3 会对同一株多格梦魂多次触发
        if (ghost.fuhuo_check_frame == Time.frameCount)
            return false;
        ghost.fuhuo_check_frame = Time.frameCount;

        if (ghost.gameObject != null && ghost.gameObject.activeSelf)
            return false;

        var cells = ghost.fuhuo_cells;
        if (cells != null && cells.Count > 0)
        {
            for (int i = 0; i < cells.Count; i++)
                if (!cell_can_fuhuo(ghost, cells[i]))
                    return false;
        }
        else
        {
            if (!cell_can_fuhuo(ghost, ghost.fuhuo_pos))
                return false;
        }

        fuhuo_plant(ghost);
        return true;
    }

    //这一格能不能让这株梦魂复活（条件与原 make_fuhuo 一致）
    private bool cell_can_fuhuo(plantparent ghost, Vector3Int cell)
    {
        if (ghost == null || ghost.carddata == null)
            return false;
        if (cell.x < 1 || cell.x > 9 || cell.y < 1 || cell.y > global.本关行数)
            return false;
        if (cell.y - 1 >= terrain_infos.Length)
            return false;

        var info = terrain_infos[cell.y - 1];
        int layer = fuhuo_layer(ghost);

        //该格这一层里必须真的登记着这个梦魂
        if (info.fuhuo_obj[cell.x - 1][layer] != ghost)
            return false;

        var obs = info.terrain[cell.x - 1];
        if (obs == mood.不可部署)
            return false;

        bool has_base = info.heye[cell.x - 1].Count > 0 || info.huapen[cell.x - 1].Count > 0;

        if (obs != mood.无)
        {
            if (layer == FUHUO_特殊地形)
            {
                if (has_base)
                    return false;
            }
            else if (layer == FUHUO_零类)
            {
                if (has_base)
                    return false;
                //水上若有特殊地形植物梦魂，先复活它而不是底座
                if (obs == mood.水 && info.fuhuo_obj[cell.x - 1][FUHUO_特殊地形] != null)
                    return false;
            }
            else
            {
                //本体/外壳：特殊地形上要有底座
                if (!has_base)
                    return false;
            }
        }
        else
        {
            //普通地面：特殊地形植物层 / 底座层不参与复活
            if (layer == FUHUO_特殊地形 || layer == FUHUO_零类)
                return false;
        }

        var real_pos = grass_script.scr_grass(cell.x, cell.y);

        //障碍物
        var count = Physics.OverlapSphereNonAlloc(real_pos, 0.1f, _buffer, LayerMask.GetMask("obstancle", "zombie_obstancle", "bindao"));
        for (var i = 0; i < count; i++)
        {
            if (collision_script.obstancle_all.TryGetValue(_buffer[i], out var component))
            {
                if (!(ghost.carddata.前提更换的类型 == Card_data.plant_zhonglei.障碍物 && ghost.carddata.前提更换的植物 == component.名称))
                    return false;
                return true;
            }
            else if (collision_script.collision_all.TryGetValue(_buffer[i], out var component2))
            {
                if (component2 is zombie_obstancle obs2)
                {
                    if (!(ghost.carddata.前提更换的类型 == Card_data.plant_zhonglei.障碍物 && ghost.carddata.前提更换的植物 == obs2.名称))
                        return false;
                    return true;
                }
            }
        }

        //透明体
        var toumin_obj = info.toumin_obj[cell.x - 1];
        if (toumin_obj != null)
        {
            if (toumin_obj != ghost.plant_self_obj)
                return false;
            info.toumin_obj[cell.x - 1] = null;
            return true;
        }

        //已有植物
        var plants = info.plants[cell.x - 1];
        if (plants.Count > 0)
        {
            foreach (var plant in plants)
            {
                if (plant == null)
                    continue;
                if (ghost.carddata.不能种在某种植物上 == plant.carddata.植物名字)
                    return false;
                if (ghost.carddata.不能种在某种类型上 == plant.carddata.植物类型)
                    return false;
            }
        }

        return true;
    }

    //正常死亡时：清掉同层里残留的梦魂（多格梦魂主副格一起清）
    public void clear_fuhuo_same_layer(plantparent obj)
    {
        if (obj == null || obj.carddata == null)
            return;

        var layer = fuhuo_layer(obj);
        foreach (var cell in obj.grasspos_all())
        {
            if (cell.x < 1 || cell.x > 9 || cell.y < 1 || cell.y > global.本关行数)
                continue;
            if (cell.y - 1 >= terrain_infos.Length)
                continue;

            var slot = terrain_infos[cell.y - 1].fuhuo_obj[cell.x - 1];
            var ghost = slot[layer];
            if (ghost != null && ghost != obj)
            {
                dis_fuhuo(ghost);
                ghost.is_fuhuo = true;
                if (ghost.gameObject != null)
                    Destroy(ghost.gameObject);
            }
        }
    }

'''
t = t[:i] + new_make + t[fpm:]

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
write(p, t, enc, bom, sep)
print('Event_terrain patched', b0, '->', b1)

# ================= plantparent.cs =================
p2 = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'plantparent.cs' in fs:
        p2 = os.path.join(dp, 'plantparent.cs')
        break
t2, enc2, bom2, sep2 = read(p2)
b2 = (t2.count('{'), t2.count('}'))

old_f = '    [HideInInspector] public Vector3Int fuhuo_pos;'
assert t2.count(old_f) == 1
new_f = old_f + '''
    //梦魂占用的所有格子（主格 + 副格，多格植物用）
    [HideInInspector] public List<Vector3Int> fuhuo_cells = new List<Vector3Int>();
    //同帧梦魂去重（3×3 爆炸会对同一株多格梦魂多次触发）
    [HideInInspector] public int fuhuo_check_frame = -1;'''
t2 = t2.replace(old_f, new_f, 1)

old_d = '''    protected override void OnDestroy()
    {
        if(!is_fuhuo)
            global.terrain.dis_fuhuo(this);
    }'''
assert t2.count(old_d) == 1
new_d = '''    protected override void OnDestroy()
    {
        if(!is_fuhuo)
        {
            global.terrain.dis_fuhuo(this);
            //正常死亡：清掉同层里残留的梦魂
            global.terrain.clear_fuhuo_same_layer(this);
        }
    }'''
t2 = t2.replace(old_d, new_d, 1)

b3 = (t2.count('{'), t2.count('}'))
assert b3[0] - b2[0] == b3[1] - b2[1], (b2, b3)
write(p2, t2, enc2, bom2, sep2)
print('plantparent patched', b2, '->', b3)

# ================= Event_plantwillset.cs =================
p3 = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'Event_plantwillset.cs' in fs:
        p3 = os.path.join(dp, 'Event_plantwillset.cs')
        break
t3, enc3, bom3, sep3 = read(p3)
old_w = '                        var fuhuoplant = info.fuhuo_obj[temp_grasspos.x - 1];\n                        for (var i = 0; i < fuhuoplant.Count; i++)'
assert t3.count(old_w) == 1, ('willset loop', t3.count(old_w))
new_w = '                        var fuhuoplant = info.fuhuo_obj[temp_grasspos.x - 1];\n                        for (var i = 0; i < fuhuoplant.Length; i++)'
t3 = t3.replace(old_w, new_w, 1)
b4 = (t3.count('{'), t3.count('}'))
assert b4 == (t3.count('{'), t3.count('}'))
write(p3, t3, enc3, bom3, sep3)
print('Event_plantwillset patched')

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

# ============ Event_terrain.cs ============
p = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'Event_terrain.cs' in fs:
        p = os.path.join(dp, 'Event_terrain.cs')
        break
t, enc, bom, sep = read(p)
b0 = (t.count('{'), t.count('}'))

# 1) caster 字段
old = '    public List<plantparent> fuhuo_plants_now = new List<plantparent>();'
new = old + '''
    //当前正在发动复活的植物（龙球菌）：判定它自己所在格时忽略它自身
    [System.NonSerialized] public plantparent fuhuo_caster;'''
assert t.count(old) == 1
t = t.replace(old, new, 1)

# 2) scr_fuhuo 前置检查：通用层已有复活着占位 -> 新梦魂让位（旧逻辑）
old = '''        var layer = fuhuo_layer(obj);
        obj.fuhuo_cells.Clear();

        //主格 + 其它占格都写同一层（多格植物占多格梦魂）'''
new = '''        var layer = fuhuo_layer(obj);

        //一类/三类（通用层）：同一格里已有“复活着”的植物占着时，新梦魂让位（和旧逻辑一致）
        if (layer >= FUHUO_一类)
        {
            foreach (var cell in obj.grasspos_all())
            {
                if (cell.x < 1 || cell.x > 9 || cell.y < 1 || cell.y > global.本关行数)
                    continue;
                if (cell.y - 1 >= terrain_infos.Length)
                    continue;
                var s = terrain_infos[cell.y - 1].fuhuo_obj[cell.x - 1][layer];
                if (s != null && s != obj && s.longqiujun_skill)
                {
                    obj.is_fuhuo = true;
                    if (obj.gameObject != null)
                        Destroy(obj.gameObject);
                    return;
                }
            }
        }

        obj.fuhuo_cells.Clear();

        //主格 + 其它占格都写同一层（多格植物占多格梦魂）'''
assert t.count(old) == 1
t = t.replace(old, new, 1)

# 3) 植物冲突检查里跳过正在发动复活的龙球菌
old = '''            foreach (var plant in plants)
            {
                if (plant == null)
                    continue;
                if (ghost.carddata.不能种在某种植物上 == plant.carddata.植物名字)
                    return false;'''
new = '''            foreach (var plant in plants)
            {
                if (plant == null)
                    continue;
                //正在发动复活的龙球菌自身不算占位
                if (plant == fuhuo_caster)
                    continue;
                if (ghost.carddata.不能种在某种植物上 == plant.carddata.植物名字)
                    return false;'''
assert t.count(old) == 1, ('plants loop', t.count(old))
t = t.replace(old, new, 1)

# 4) clear_fuhuo_same_layer 不清复活着（还活着）的植物
old = '''            var ghost = slot[layer];
            if (ghost != null && ghost != obj)
            {
                dis_fuhuo(ghost);'''
new = '''            var ghost = slot[layer];
            if (ghost != null && ghost != obj)
            {
                //复活后还活着的植物不是梦魂，不能清
                if (ghost.gameObject != null && ghost.gameObject.activeSelf)
                    continue;
                dis_fuhuo(ghost);'''
assert t.count(old) == 1
t = t.replace(old, new, 1)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
write(p, t, enc, bom, sep)
print('Event_terrain patched', b0, '->', b1)

# ============ Event_longqiujun.cs ============
p2 = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'Event_longqiujun.cs' in fs:
        p2 = os.path.join(dp, 'Event_longqiujun.cs')
        break
t2, enc2, bom2, sep2 = read(p2)
b2 = (t2.count('{'), t2.count('}'))

old = '''                case 1:
                    for(int i = -1; i <= 1; i++)
                    for(int j = -1; j <= 1; j++)
                    {
                        var pos = new Vector3Int(i,j);
                        global.terrain.make_fuhuo(grass_script.scr_grass_reversal(self_transform.position.x, self_transform.position.y) + pos);
                    }

                    rank++;'''
new = '''                case 1:
                    //自己正在发动复活：判定时忽略自己（龙球菌自身也是植物，会挡住自己所在格）
                    global.terrain.fuhuo_caster = this;
                    for(int i = -1; i <= 1; i++)
                    for(int j = -1; j <= 1; j++)
                    {
                        var pos = new Vector3Int(i,j);
                        global.terrain.make_fuhuo(grass_script.scr_grass_reversal(self_transform.position.x, self_transform.position.y) + pos);
                    }
                    global.terrain.fuhuo_caster = null;

                    rank++;'''
assert t2.count(old) == 1, ('longqiujun case1', t2.count(old))
t2 = t2.replace(old, new, 1)

b3 = (t2.count('{'), t2.count('}'))
assert b3[0] - b2[0] == b3[1] - b2[1], (b2, b3)
write(p2, t2, enc2, bom2, sep2)
print('Event_longqiujun patched', b2, '->', b3)

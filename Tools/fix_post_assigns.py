import os

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e, b[:3] == b'\xef\xbb\xbf'
        except Exception:
            pass
    return None, None, False

def write(p, s, enc, bom):
    d = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
    if bom and enc == 'utf-8-sig':
        d = b'\xef\xbb\xbf' + d
    open(p, 'wb').write(d)

def find(n):
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if n in fs:
            return os.path.join(dp, n)
    return None

def patch(fname, pairs):
    p = find(fname)
    s, enc, bom = read(p)
    crlf = '\r\n' in s
    cr = ('\r' in s and '\n' not in s)
    t = s.replace('\r\n', '\n').replace('\r', '\n')
    for old, new in pairs:
        assert t.count(old) == 1, (fname, old[:60], t.count(old))
        t = t.replace(old, new, 1)
    assert t.count('{') == t.count('}'), (fname, t.count('{'), t.count('}'))
    out = t.replace('\n', '\r\n') if crlf else (t.replace('\n', '\r') if cr else t)
    write(p, out, enc, bom)
    print('patched', fname)

I = ' ' * 16
I2 = ' ' * 20

patch('bossparent.cs', [
    ("                        item => { item.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num]; },\n"
     "                        o => { global.sorting_set(o, \"layer_boss\", 0); o.transform.localScale = new Vector3(scale, scale, scale); }).return_obj;",
     "                        o => { global.sorting_set(o, \"layer_boss\", 0); o.transform.localScale = new Vector3(scale, scale, scale); o.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num]; }).return_obj;"),
    ("                        item => { item.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num]; item.is_right = false; },\n"
     "                        o => { global.sorting_set(o, \"layer_boss\", 0); o.transform.localScale = new Vector3(scale, scale, scale); }).return_obj;",
     "                        item => { item.is_right = false; },\n"
     "                        o => { global.sorting_set(o, \"layer_boss\", 0); o.transform.localScale = new Vector3(scale, scale, scale); o.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num]; }).return_obj;"),
    ("                item => { item.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num]; },\n"
     "                o => { global.sorting_set(o, \"layer_boss\", 0); });",
     "                o => { global.sorting_set(o, \"layer_boss\", 0); o.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num]; });"),
    ("                item => { item.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num]; item.is_right = false; },\n"
     "                o => { global.sorting_set(o, \"layer_boss\", 0); });",
     "                item => { item.is_right = false; },\n"
     "                o => { global.sorting_set(o, \"layer_boss\", 0); o.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num]; });"),
])

patch('Event_boss4qufang.cs', [
    ("                boss_picture_obj = global.instance_create<Event_boss_image>(obj_boss_image, new Vector2(global.main_camera_pos.x - 5, transform.position.y), Quaternion.identity, null).return_obj;\n"
     "                boss_picture_obj.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num];\n"
     "                boss_picture_obj.GetComponent<Event_boss_image>().is_right = false;\n"
     "boss_picture_obj.GetComponent<Event_boss_image>().Start_Init();",
     "                boss_picture_obj = global.instance_create<Event_boss_image>(obj_boss_image, new Vector2(global.main_camera_pos.x - 5, transform.position.y), Quaternion.identity,\n"
     "                    item => { item.is_right = false; },\n"
     "                    o => { o.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num]; }).return_obj;"),
])

patch('Event_boss9feidao.cs', [
    ("        part = global.instance_create<Event_partical>(global.obj_partical, goal_pos, Quaternion.identity, null, o => { global.sorting_set(o, \"layer_boss\", 0); }).return_obj;\n"
     "        part.GetComponent<Event_partical>().Play(null);\n"
     "        part.GetComponent<SpriteRenderer>().sprite = mubiao;",
     "        part = global.instance_create<Event_partical>(global.obj_partical, goal_pos, Quaternion.identity,\n"
     "            item => { item.Play(null); },\n"
     "            o => { global.sorting_set(o, \"layer_boss\", 0); o.GetComponent<SpriteRenderer>().sprite = mubiao; }).return_obj;"),
])

patch('Event_terrain.cs', [
    ("                                            var part = global.instance_create<Event_partical>(global.obj_partical, a.view_pos, Quaternion.identity, null, o => { global.sorting_set(o, str, 0); });\n"
     "                                            part.Play(\"水花\");\n"
     "                                            part.transform.localScale = Vector3.one * 0.6f;",
     "                                            global.instance_create<Event_partical>(global.obj_partical, a.view_pos, Quaternion.identity,\n"
     "                                                item => { item.Play(\"水花\"); },\n"
     "                                                o => { global.sorting_set(o, str, 0); o.transform.localScale = Vector3.one * 0.6f; });"),
])

patch('Event_wuwang.cs', [
    ("                                    var a = global.instance_create<Event_dirt_zombiemake>(obj_dirt_zombiemake, transform.position + Vector3.Scale(pos[i],new Vector3(1.5f * global.grass_dx,-global.grass_dy)), Quaternion.identity).return_obj;\n"
     "                                    a.dirt_time = dirt_time;\n"
     "                                    a.zombie_data = zombie_data;\n"
     "                                    a.number = i;\n"
     "                                    a.wuwang = this;\n"
     "                                    a.is_plant = is_plant;\n"
     "                                    a.is_imitate = imitate;\n"
     "                                    a.Start_Init();",
     "                                    global.instance_create<Event_dirt_zombiemake>(obj_dirt_zombiemake, transform.position + Vector3.Scale(pos[i],new Vector3(1.5f * global.grass_dx,-global.grass_dy)), Quaternion.identity, item =>\n"
     "                                    {\n"
     "                                        item.dirt_time = dirt_time;\n"
     "                                        item.zombie_data = zombie_data;\n"
     "                                        item.number = i;\n"
     "                                        item.wuwang = this;\n"
     "                                        item.is_plant = is_plant;\n"
     "                                        item.is_imitate = imitate;\n"
     "                                    });"),
])

patch('Event_controller.cs', [
    ("                            var tombstone = global.instance_create<Event_tombstone>(obj_tombstone, pos[i], Quaternion.identity, null).return_t;\n"
     "                            tombstone.pos = new Vector2Int(pos2.x, pos2.y);\n"
     "                            tombstone.Start_Init();",
     "                            var tombstone = global.instance_create<Event_tombstone>(obj_tombstone, pos[i], Quaternion.identity,\n"
     "                                item => { item.pos = new Vector2Int(pos2.x, pos2.y); }).return_t;"),
])

patch('Event_plantwillset.cs', [
    ("            var b = global.instance_create<Event_mofangzhe>(global.imitate_plant, real_pos, Quaternion.identity, null).return_t;\n"
     "            b.carddata = card_data;\n"
     "            b.use_sleep = use_sleep;\n"
     "            b.is_sleep = is_sleep;\n"
     "            b.Start_Init();",
     "            var b = global.instance_create<Event_mofangzhe>(global.imitate_plant, real_pos, Quaternion.identity, item =>\n"
     "            {\n"
     "                item.carddata = card_data;\n"
     "                item.use_sleep = use_sleep;\n"
     "                item.is_sleep = is_sleep;\n"
     "            }).return_t;"),
])

patch('Event_conveyorbelt.cs', [
    ("        var a = global.instance_create<Event_cardfight_conveyor_belt>(obj_cardfight_conveyor_belt, transform.position + new Vector3(0.075f + 0.5f * 10f, -0.09f), Quaternion.identity, null).return_t;\n"
     "        SetupChildrenRenderers(a.transform);\n"
     "        Cardfight_Conveyor_Belts.Add(a);\n"
     "        a.main = this;\n"
     "        a.serial_choose_num = global.choose_nownum;\n"
     "        global.choose_nownum += 1;\n"
     "        a.card_data = data;\n"
     "        a.Start_Init();",
     "        var a = global.instance_create<Event_cardfight_conveyor_belt>(obj_cardfight_conveyor_belt, transform.position + new Vector3(0.075f + 0.5f * 10f, -0.09f), Quaternion.identity,\n"
     "            item =>\n"
     "            {\n"
     "                Cardfight_Conveyor_Belts.Add(item);\n"
     "                item.main = this;\n"
     "                item.serial_choose_num = global.choose_nownum;\n"
     "                item.card_data = data;\n"
     "            },\n"
     "            o => SetupChildrenRenderers(o.transform)).return_t;\n"
     "        global.choose_nownum += 1;"),
])

patch('Event_mofangzhe.cs', [
    ("                    var a = global.instance_create<plantparent>(plant_self_obj, transform.position, Quaternion.identity, null).return_t;\n"
     "                    a.plant_self_card = carddata.图案;\n"
     "                    a.plant_self_obj = carddata.对应实例;\n"
     "                    a.carddata = carddata;\n"
     "                    a.imitate = true;\n"
     "                    if (use_sleep)\n"
     "                        a.set_sleep(is_sleep);\n"
     "                    a.Start_Init();",
     "                    var a = global.instance_create<plantparent>(plant_self_obj, transform.position, Quaternion.identity, item =>\n"
     "                    {\n"
     "                        item.plant_self_card = carddata.图案;\n"
     "                        item.plant_self_obj = carddata.对应实例;\n"
     "                        item.carddata = carddata;\n"
     "                        item.imitate = true;\n"
     "                        if (use_sleep)\n"
     "                            item.set_sleep(is_sleep);\n"
     "                    }).return_t;"),
])

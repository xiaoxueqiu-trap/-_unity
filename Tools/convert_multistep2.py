import os, re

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

def find(name):
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if name in fs:
            return os.path.join(dp, name)
    return None

def patch(name, pairs):
    p = find(name)
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    for old, new in pairs:
        old = old.replace('NL', nl)
        new = new.replace('NL', nl)
        assert s.count(old) == 1, (name, old[:60].replace(nl, '|'), s.count(old))
        s = s.replace(old, new, 1)
    assert s.count('{') == s.count('}'), name
    write(p, s, enc, bom)
    print('patched', name)

# 1) Event_boss1：丢弃结果的 5 处
patch('Event_boss1.cs', [
    ('global.instance_create(obj_boss1zhenxie, pos10, Quaternion.identity, _layer_id, -zhanwei_nowid).GetComponent<Event_boss1_zhenxie>();',
     'global.instance_create(obj_boss1zhenxie, pos10, Quaternion.identity, _layer_id, -zhanwei_nowid);'),
    ('global.instance_create(obj_boss1fenshouji, pos2, Quaternion.identity, "layer_boss", 0).GetComponent<Event_boss1_fenshouji>();',
     'global.instance_create(obj_boss1fenshouji, pos2, Quaternion.identity, "layer_boss", 0);'),
    ('global.instance_create(obj_boss1bayunlan, pos3, Quaternion.identity, "layer_boss", 0).transform.Find("main").GetComponent<Event_boss1_bayunlan>();',
     'global.instance_create(obj_boss1bayunlan, pos3, Quaternion.identity, "layer_boss", 0);'),
    ('global.instance_create(obj_youyouzi, pos4, Quaternion.identity, "layer_boss", 0).transform.Find("main").GetComponent<Event_boss1_youyouzi>();',
     'global.instance_create(obj_youyouzi, pos4, Quaternion.identity, "layer_boss", 0);'),
    ('global.instance_create(obj_yaomen, pos, Quaternion.identity, "layer_boss", -1).transform.GetChild(0).Find("main").GetComponent<Event_boss1_yaomen>();',
     'global.instance_create(obj_yaomen, pos, Quaternion.identity, "layer_boss", -1);'),
])

# 2) Event_seedbank
patch('Event_seedbank.cs', [
    ('global.instance_create(obj_cardshadow, pos, Quaternion.identity, "layer_card", 0,transform).GetComponent<Event_cardchoose>();',
     'global.instance_create(obj_cardshadow, pos, Quaternion.identity, "layer_card", 0, transform);'),
])

# 3) Event_boss4 派生的月亮
patch('Event_boss4.cs', [
    ('                    pressmoons[i] = global.instance_create(obj_boss4pressmoon, camera_pos, Quaternion.identity, global.scr_layer_change_update(transform.position, "boss"), 0).GetComponent<Event_boss4pressmoon>();' + 'NL' +
     '                    pressmoons[i].goal_pos = pos2[i];' + 'NL' +
     '                    pressmoons[i].change_pos_time_ = 1.5f;' + 'NL' +
     '                    pressmoons[i].style = 0;' + 'NL' +
     '                    pressmoons[i].moon_alltimes = moon_pressure_alltimes;' + 'NL' +
     '                    pressmoons[i].Start_Init();' + 'NL' +
     '                    if (i == 0)' + 'NL' +
     '                        pressmoons[i].is_shenying = true;' + 'NL',
     '                    pressmoons[i] = global.instance_create_t<Event_boss4pressmoon>(obj_boss4pressmoon, camera_pos, Quaternion.identity, global.scr_layer_change_update(transform.position, "boss"), 0, item =>' + 'NL' +
     '                    {' + 'NL' +
     '                        item.goal_pos = pos2[i];' + 'NL' +
     '                        item.change_pos_time_ = 1.5f;' + 'NL' +
     '                        item.style = 0;' + 'NL' +
     '                        item.moon_alltimes = moon_pressure_alltimes;' + 'NL' +
     '                        if (i == 0)' + 'NL' +
     '                            item.is_shenying = true;' + 'NL' +
     '                    });' + 'NL'),
])

# 4) Event_boss10 分身
patch('Event_boss10.cs', [
    ('            Event_boss10_fenshen _fenshen = global.instance_create(obj_boss10_fenshen, self_transform.position + global.terrian_set(self_transform.position), Quaternion.identity, "layer_boss", choose_row_now - not_row).GetComponent<Event_boss10_fenshen>();' + 'NL' +
     '            _fenshen.animator.Play("idle2", 0, animator.GetCurrentAnimatorStateInfo(0).normalizedTime);' + 'NL' +
     '            _fenshen.end_pos = new Vector3(transform.position.x, choose_row[ii]) + global.terrian_set(new Vector3(transform.position.x, 0));' + 'NL' +
     '            _fenshen.change_pos_speed = fenshen_speed;' + 'NL',
     '            Event_boss10_fenshen _fenshen = global.instance_create_t<Event_boss10_fenshen>(obj_boss10_fenshen, self_transform.position + global.terrian_set(self_transform.position), Quaternion.identity, "layer_boss", choose_row_now - not_row, item =>' + 'NL' +
     '            {' + 'NL' +
     '                item.animator.Play("idle2", 0, animator.GetCurrentAnimatorStateInfo(0).normalizedTime);' + 'NL' +
     '                item.end_pos = new Vector3(transform.position.x, choose_row[ii]) + global.terrian_set(new Vector3(transform.position.x, 0));' + 'NL' +
     '                item.change_pos_speed = fenshen_speed;' + 'NL' +
     '            });' + 'NL'),
])

# 5) Event_boss7_4 场地
patch('Event_boss7_4.cs', [
    ('changdi = global.instance_create(obj_boss7_changdi, Camera.main.transform.position + new Vector3(3.87f, 0f,10f), Quaternion.identity, "layer_boss", 0).GetComponent<Event_boss7_changdi>();',
     'changdi = global.instance_create_t<Event_boss7_changdi>(obj_boss7_changdi, Camera.main.transform.position + new Vector3(3.87f, 0f,10f), Quaternion.identity, "layer_boss", 0, null);'),
])

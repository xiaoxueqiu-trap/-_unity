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

p = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'bossparent.cs' in fs:
        p = os.path.join(dp, 'bossparent.cs')
        break

s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
t = s.replace('\r\n', '\n').replace('\r', '\n')

def span(sig):
    i = t.index(sig)
    j = t.index('{', i)
    depth = 0
    for k in range(j, len(t)):
        if t[k] == '{':
            depth += 1
        elif t[k] == '}':
            depth -= 1
            if depth == 0:
                return i, k + 1
    return -1, -1

new1 = '''    protected virtual bool scr_boss_picture_create(int pic_num, float scale = 1,bool is_right = true,bool is_sound = true)
    {
        if (!is_picture_create)
        {
            is_picture_create = true;
            if(is_sound)
                GameWorld.Instance.sound_play(boss_prefab.dazhao);
            if (boss_picture_obj == null)
            {
                if (is_right)
                {
                    boss_picture_obj = global.instance_create<Event_boss_image>(boss_prefab.obj_boss_image, new Vector2(global.main_camera_pos.x + 5, global.main_camera_pos.y), Quaternion.identity,
                        item => { item.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num]; },
                        o => { global.sorting_set(o, "layer_boss", 0); o.transform.localScale = new Vector3(scale, scale, scale); }).return_obj;
                }
                else
                {
                    boss_picture_obj = global.instance_create<Event_boss_image>(boss_prefab.obj_boss_image, new Vector2(global.main_camera_pos.x - 5, global.main_camera_pos.y), Quaternion.identity,
                        item => { item.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num]; item.is_right = false; },
                        o => { global.sorting_set(o, "layer_boss", 0); o.transform.localScale = new Vector3(scale, scale, scale); }).return_obj;
                }
            }
        }
        else if (boss_picture_obj == null)
        {
            is_picture_create = false;
            return true;
        }
        return false;
    }'''

new2 = '''    protected virtual void scr_boss_picture_create_no_bool(int pic_num, bool is_right = true,bool is_sound = true)
    {
        if(is_sound)
            GameWorld.Instance.sound_play(boss_prefab.dazhao);
        if (is_right)
        {
            global.instance_create<Event_boss_image>(boss_prefab.obj_boss_image, new Vector2(global.main_camera_pos.x + 5, global.main_camera_pos.y), Quaternion.identity,
                item => { item.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num]; },
                o => { global.sorting_set(o, "layer_boss", 0); });
        }
        else
        {
            global.instance_create<Event_boss_image>(boss_prefab.obj_boss_image, new Vector2(global.main_camera_pos.x - 5, global.main_camera_pos.y), Quaternion.identity,
                item => { item.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num]; item.is_right = false; },
                o => { global.sorting_set(o, "layer_boss", 0); });
        }
    }'''

a1, b1 = span('protected virtual bool scr_boss_picture_create(')
assert a1 > 0
t = t[:a1] + new1 + t[b1:]

a2, b2 = span('protected virtual void scr_boss_picture_create_no_bool(')
assert a2 > 0
t = t[:a2] + new2 + t[b2:]

assert t.count('{') == t.count('}'), (t.count('{'), t.count('}'))
out = t.replace('\n', nl)
write(p, out, enc, bom)
print('bossparent methods rewritten; braces', t.count('{'))
L = t.split('\n')
for i in range(a1 - 1, min(len(L), a1 + 30)):
    print('%4d %s' % (i + 1, L[i][:170]))

import re

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e, b[:3] == b'\xef\xbb\xbf'
        except Exception:
            pass
    raise RuntimeError('decode ' + p)

def write(p, s, enc, bom):
    d = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
    if bom and enc == 'utf-8-sig':
        d = b'\xef\xbb\xbf' + d
    open(p, 'wb').write(d)

# ================= 1) Event_boss10.cs =================
p = r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'

FIELDS = ('    [Header("流星")]' + nl +
          '    public float meteor_angle = 30f;          //流星下落方向与竖直方向的夹角（度）' + nl +
          '    public float meteor_spawn_height = 3.5f;  //发射点在相机上方多高（main_camera_pos.y + 该值）' + nl)
anchor = '    [Header("分身收回时间")]' + nl + '    public float fenshen_time = 0.5f;' + nl
assert anchor in s, 'field anchor'
s = s.replace(anchor, anchor + nl + FIELDS, 1)

OLD = ('                                    var a = global.instance_create(obj_boss3star, new Vector3(11f, 1.3f), Quaternion.identity, "layer_boss", 0).GetComponent<Event_boss3star>();' + nl +
       '                                    a.goal_pos = pos[i] + global.terrian_set(pos[i]);' + nl +
       '                                    a.real_pos = pos[i];' + nl +
       '                                    a.change_pos_speed = 10f;' + nl +
       '                                    a.style = 0;' + nl)
NEW = ('                                    //落点' + nl +
       '                                    var goal = pos[i] + global.terrian_set(pos[i]);' + nl +
       '                                    //发射点：y 在相机屏幕上方外面，x 由“与竖直方向的夹角”反推' + nl +
       '                                    float spawn_y = global.main_camera_pos.y + meteor_spawn_height;' + nl +
       '                                    float spawn_dx = Mathf.Tan(meteor_angle * Mathf.Deg2Rad) * Mathf.Abs(spawn_y - goal.y);' + nl +
       '                                    var spawn_pos = new Vector3(goal.x + spawn_dx, spawn_y, 0);' + nl +
       nl +
       '                                    var a = global.instance_create(obj_boss3star, spawn_pos, Quaternion.identity, "layer_boss", 0).GetComponent<boss_bullet_paret>();' + nl +
       '                                    if (a == null)' + nl +
       '                                        continue;' + nl +
       '                                    a.goal_pos = goal;' + nl +
       '                                    a.real_pos = pos[i];' + nl +
       '                                    a.change_pos_speed = 10f;' + nl +
       '                                    a.style = 0;' + nl)
assert s.count(OLD) == 1, ('spawn block', s.count(OLD))
s = s.replace(OLD, NEW, 1)
write(p, s, enc, bom)
print('Event_boss10 patched; braces', s.count('{'), s.count('}'))

# ================= 2) Event_boss10star.cs：拖尾朝向 =================
p2 = r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10star.cs'
s, enc, bom = read(p2)
nl = '\r\n' if '\r\n' in s else '\n'

old_field = '    private Transform main;' + nl
new_field = ('    private Transform main;' + nl +
             '    private Transform trail;   //拖尾（子物体1），朝向要跟移动方向相反' + nl)
assert old_field in s
s = s.replace(old_field, new_field, 1)

old_awake = ('    private void Awake()' + nl +
             '    {' + nl +
             '        main = transform.GetChild(0);' + nl +
             '    }' + nl)
new_awake = ('    private void Awake()' + nl +
             '    {' + nl +
             '        main = transform.GetChild(0);' + nl +
             '        if (transform.childCount > 1)' + nl +
             '            trail = transform.GetChild(1);' + nl +
             '    }' + nl)
assert old_awake in s, 'awake'
s = s.replace(old_awake, new_awake, 1)

old_upd = ('        new_angle -= image_angle_speed * Time.deltaTime;' + nl +
           '        main.rotation = Quaternion.Euler(new Vector3(0, 0, new_angle));' + nl)
new_upd = ('        new_angle -= image_angle_speed * Time.deltaTime;' + nl +
           '        main.rotation = Quaternion.Euler(new Vector3(0, 0, new_angle));' + nl +
           nl +
           '        //拖尾朝向 = 移动方向的反方向（拖尾精灵的尾巴朝 +X，所以用 -velocity 作为 +X 方向）' + nl +
           '        if (trail != null)' + nl +
           '        {' + nl +
           '            var _v = velocity;' + nl +
           '            if (_v.sqrMagnitude < 0.0001f)' + nl +
           '                _v = goal_pos - transform.position;' + nl +
           '            if (_v.sqrMagnitude > 0.0001f)' + nl +
           '                trail.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(-_v.y, -_v.x) * Mathf.Rad2Deg);' + nl +
           '        }' + nl)
assert s.count(old_upd) == 1, ('update', s.count(old_upd))
s = s.replace(old_upd, new_upd, 1)
write(p2, s, enc, bom)
print('Event_boss10star patched; braces', s.count('{'), s.count('}'))

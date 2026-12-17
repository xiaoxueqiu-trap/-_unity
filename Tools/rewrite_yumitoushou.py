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

p = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'Event_yumitoushou.cs' in fs:
        p = os.path.join(dp, 'Event_yumitoushou.cs')
        break

s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
L = s.split(nl)

# 定位 Play 方法体
start = None
for i, l in enumerate(L):
    if l.strip() == 'private void Play()':
        start = i
        break
assert start is not None
body_start = start + 2          # 跳过 "{"
end = None
for k in range(body_start, len(L)):
    if L[k].rstrip() == '    }':
        end = k
        break
assert end is not None

new_body = '''        GameWorld.Instance.sound_play(fight_sound[UnityEngine.Random.Range(0, fight_sound.Length)]);
        var bullet_prefab = is_butter_bullet ? obj_butter : obj_corn;
        var bullet_atk = is_butter_bullet ? butter_atk : corn_atk;

        global.instance_create_t<throwbulletparent>(bullet_prefab, transform.position + new Vector3(bullet_dx, 0), Quaternion.identity, "layer_shadow", 0, item =>
        {
            item.atk = bullet_atk;
            item.obj_self = this;

            var bulletchild = item.main;
            var real_phigh = main.localPosition.y + phigh;
            var g = item.gravity;

            bulletchild.transform.position = transform.position + new Vector3(bullet_dx, real_phigh);

            item.is_plant = is_plant;

            if (temp_object[0] != null)
            {
                var temp_zombie = temp_object[0];
                item.zombie_layer_num = temp_zombie.layer_num;
                var zsetting = temp_zombie.be_throw_setting;

                var real_zhigh = temp_zombie.real_throw_vec.y + zsetting.y;

                item.y_position_offset = -(Vector3)zsetting - temp_zombie.real_throw_vec;

                var maxhigh = Mathf.Max(real_phigh + 1.6f, real_zhigh + 1.6f);
                var vspeed = Mathf.Sqrt(Mathf.Abs(2 * g * (maxhigh - real_phigh)));

                float discriminant = Mathf.Pow(vspeed, 2) - 2 * g * (real_zhigh - real_phigh);
                var t_total = (vspeed + Mathf.Sqrt(Mathf.Abs(discriminant))) / g;

                var hsp = (temp_zombie.transform.position.x - bullet_dx - transform.position.x + zsetting.x) / t_total - temp_zombie.normal_hsp;
                item.vsp_shuiping = (temp_zombie.transform.position.y - transform.position.y) / t_total;
                item.hsp = hsp;
                item.vsp = vspeed;
            }
            else
            {
                var real_zhigh = 0;

                item.y_position_offset = Vector3.zero;

                var maxhigh = Mathf.Max(real_phigh + 1.6f, real_zhigh + 1.6f);
                var vspeed = Mathf.Sqrt(Mathf.Abs(2 * g * (maxhigh - real_phigh)));

                float discriminant = Mathf.Pow(vspeed, 2) - 2 * g * (real_zhigh - real_phigh);
                var t_total = (vspeed + Mathf.Sqrt(Mathf.Abs(discriminant))) / g;

                var hsp = (global.grass_startx + global.grass_dx * 9 + bullet_dx - transform.position.x) / t_total;

                item.hsp = hsp;
                item.vsp = vspeed;
            }
        });
'''.replace('\n', nl)

L[body_start:end] = new_body.split(nl)
out = nl.join(L)
assert out.count('{') == out.count('}'), (out.count('{'), out.count('}'))
write(p, out, enc, bom)
print('rewritten', p)
for i in range(start, min(len(L), start + 70)):
    print('%4d %s' % (i + 1, L[i][:140]))

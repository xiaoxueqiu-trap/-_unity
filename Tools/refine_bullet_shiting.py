import os, re

NL_CRLF = chr(13) + chr(10)
ROOT = r'Assets\Resources\物体\子弹'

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

TOP_GUARD = 'if (global.is_shiting) return;   //时停：子弹冻结，不移动/不旋转/不播动画'

# ---------------- 投掷类：只冻结旋转和弹开淡出，碰撞照常 ----------------
throw_files = ['Event_butter.cs', 'Event_juanxincai.cs', 'Event_wintermelom.cs',
               'Event_basketball.cs', 'Event_corn.cs', 'Event_melom.cs']
for f in throw_files:
    p = os.path.join(ROOT, f)
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    # 去掉顶部整段冻结
    s = s.replace('        ' + TOP_GUARD + nl, '')
    s = s.replace('        if (global.is_shiting > 0) return;   //时停：子弹冻结，不移动/不旋转/不播动画' + nl, '')
    # 旋转包进条件
    rot_old = ('        new_angle -= image_angle_real_speed * Time.deltaTime;' + nl +
               '        main.rotation = Quaternion.Euler(new Vector3(0, 0, new_angle));' + nl)
    rot_new = ('        //时停：只冻结旋转，碰撞/伤害照常' + nl +
               '        if (global.is_shiting == 0)' + nl +
               '        {' + nl +
               '            new_angle -= image_angle_real_speed * Time.deltaTime;' + nl +
               '            main.rotation = Quaternion.Euler(new Vector3(0, 0, new_angle));' + nl +
               '        }' + nl)
    if rot_old in s:
        s = s.replace(rot_old, rot_new, 1)
        rot_ok = True
    else:
        rot_ok = False
    # 弹开淡出动画包进条件
    fade_old = ('            if (tankai_time <= 0)' + nl +
                '            {' + nl +
                '                main_sprite.color -= new Color(0, 0, 0, 2f) * Time.deltaTime;' + nl +
                '                if (main_sprite.color.a < 0)' + nl +
                '                    Destroy(gameObject);' + nl +
                '            }' + nl +
                '            else' + nl +
                '                tankai_time -= Time.deltaTime;' + nl)
    fade_new = ('            if (tankai_time <= 0)' + nl +
                '            {' + nl +
                '                if (global.is_shiting == 0)   //时停：淡出动画暂停' + nl +
                '                    main_sprite.color -= new Color(0, 0, 0, 2f) * Time.deltaTime;' + nl +
                '                if (main_sprite.color.a < 0)' + nl +
                '                    Destroy(gameObject);' + nl +
                '            }' + nl +
                '            else if (global.is_shiting == 0)' + nl +
                '                tankai_time -= Time.deltaTime;' + nl)
    fade_ok = fade_old in s
    if fade_ok:
        s = s.replace(fade_old, fade_new, 1)
    write(p, s, enc, bom)
    print('%-24s rot=%s fade=%s' % (f, rot_ok, fade_ok))

# ---------------- 直射类：碰撞保留，只跳过末尾的旋转 ----------------
shoot_files = ['Event_bean.cs', 'Event_star.cs', 'Event_baozi.cs',
               'Event_boss_bean.cs', 'Event_jianci_bullet.cs']
for f in shoot_files:
    p = os.path.join(ROOT, f)
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    s = s.replace('        ' + TOP_GUARD + nl, '')
    s = s.replace('        if (global.is_shiting > 0) return;   //时停：子弹冻结，不移动/不旋转/不播动画' + nl, '')
    # 第二次出现的 bullet_rot_set(bullet_rank); 在 Update 末尾
    needle = '        bullet_rot_set(bullet_rank);' + nl
    idx = s.find(needle)
    idx2 = s.find(needle, idx + 1) if idx >= 0 else -1
    if idx2 >= 0:
        s = s[:idx2] + '        if (global.is_shiting > 0) return;   //时停：只跳过旋转，碰撞/伤害前面已经处理' + nl + s[idx2:]
        ok = True
    else:
        ok = False
    write(p, s, enc, bom)
    print('%-24s guard-before-rot=%s' % (f, ok))

# ---------------- 两个基类里的 int 布尔用法 ----------------
for f in ['shootbulletparent.cs', 'throwbulletparent.cs']:
    p = os.path.join(ROOT, f)
    s, enc, bom = read(p)
    n = s.count('global.is_shiting && is_plant')
    s = s.replace('global.is_shiting && is_plant', 'global.is_shiting > 0 && is_plant')
    write(p, s, enc, bom)
    print('%-24s gray cond fixed=%d' % (f, n))

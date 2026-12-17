import os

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

def find_file(name):
    for dp, dn, fs in os.walk('Assets'):
        if name in fs:
            return os.path.join(dp, name)
    raise RuntimeError('not found ' + name)

HELPER = ('\n' +
          '    //obj_firebean 每次重新激活时 Animator 会重置回控制器的默认状态，这里手动重播一次火弹\n' +
          '    private void play_fire_anim()\n' +
          '    {\n' +
          '        if (animator == null)\n' +
          '            return;\n' +
          '        animator.Play("火弹");\n' +
          '    }\n')

# ---------- 三个结构一致的文件：baozi / boss_bean / jianci ----------
for name in ['Event_baozi.cs', 'Event_boss_bean.cs', 'Event_jianci_bullet.cs']:
    p = find_file(name)
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'

    old = ('            case 1:' + nl +
           '                bullet_list[1].gameObject.SetActive(true);' + nl +
           '                break;' + nl +
           '            case 2:' + nl +
           '                bullet_list[1].gameObject.SetActive(true);' + nl +
           '                spriteRenderer.color = color;' + nl +
           '                break;' + nl +
           '        }' + nl +
           '    }' + nl)
    new = ('            case 1:' + nl +
           '                bullet_list[1].gameObject.SetActive(true);' + nl +
           '                play_fire_anim();' + nl +
           '                break;' + nl +
           '            case 2:' + nl +
           '                bullet_list[1].gameObject.SetActive(true);' + nl +
           '                play_fire_anim();' + nl +
           '                spriteRenderer.color = color;' + nl +
           '                break;' + nl +
           '        }' + nl +
           '    }' + nl)
    assert s.count(old) == 1, (name, 'bullet_set', s.count(old))
    s = s.replace(old, new, 1)

    if 'private void play_fire_anim()' not in s:
        s = s.replace('    private void bullet_rot_set(int rank)' + nl,
                      HELPER.replace('\n', nl) + nl + '    private void bullet_rot_set(int rank)' + nl, 1)
        print(name, ': helper added')
    else:
        print(name, ': helper already exists, calls added')
    write(p, s, enc, bom)
    print('   braces', s.count('{'), s.count('}'))

# ---------- bean：三个子弹视觉 ----------
p = find_file('Event_bean.cs')
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
old = ('            case 1:' + nl +
       '                bullet_list[2].gameObject.SetActive(true);' + nl +
       '                break;' + nl +
       '            case 2:' + nl +
       '                bullet_list[2].gameObject.SetActive(true);' + nl +
       '                spriteRenderer.color = color;' + nl +
       '                break;' + nl +
       '        }' + nl +
       '    }' + nl)
new = ('            case 1:' + nl +
       '                bullet_list[2].gameObject.SetActive(true);' + nl +
       '                play_fire_anim();' + nl +
       '                break;' + nl +
       '            case 2:' + nl +
       '                bullet_list[2].gameObject.SetActive(true);' + nl +
       '                play_fire_anim();' + nl +
       '                spriteRenderer.color = color;' + nl +
       '                break;' + nl +
       '        }' + nl +
       '    }' + nl)
assert s.count(old) == 1, ('bean', s.count(old))
s = s.replace(old, new, 1)
if 'private void play_fire_anim()' not in s:
    s = s.replace('    private void bullet_rot_set(int rank)' + nl,
                  HELPER.replace('\n', nl) + nl + '    private void bullet_rot_set(int rank)' + nl, 1)
    print('Event_bean.cs: helper added')
write(p, s, enc, bom)
print('Event_bean braces', s.count('{'), s.count('}'))

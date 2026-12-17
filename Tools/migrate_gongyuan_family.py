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

# ===== A. gongyuan_parent =====
p = r'Assets\Resources\物体\僵尸\gongyuan_parent.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
assert 'class gongyuan_parent : MonoBehaviour' in s
s = s.replace('class gongyuan_parent : MonoBehaviour', 'class gongyuan_parent : UnitScript', 1)
s = s.replace('public virtual void Event_Init_Set()', 'public override void On_Start_Init()', 1)
s = s.replace('        if (is_inited)' + nl + '            return;' + nl + '        is_inited = true;' + nl, '', 1)
s = re.sub(r'[ \t]*private bool is_inited;' + re.escape(nl) + r'(?:' + re.escape(nl) + r')?', '', s, count=1)
s = s.replace('    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）' + nl, '', 1)
m = re.search(r'[ \t]*protected virtual void Start\(\)[ \t]*\r?\n[ \t]*\{[ \t]*\r?\n[ \t]*Event_Init_Set\(\);[ \t]*\r?\n[ \t]*\}[ \t]*\r?\n', s)
assert m, 'gongyuan start block'
s = s[:m.start()] + s[m.end():]
write(p, s, enc, bom)
print('gongyuan_parent converted | braces', s.count('{'), s.count('}'))

# ===== B. 所有后代的 protected override void Start() =====
count = 0
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        q = os.path.join(dp, f)
        t, e2, b2 = read(q)
        if t is None:
            continue
        if 'protected override void Start()' not in t:
            continue
        t2 = t.replace('protected override void Start()', 'protected override void On_Start_Init()')
        t2 = t2.replace('base.Start();', 'base.On_Start_Init();')
        write(q, t2, e2, b2)
        count += 1
print('Start -> On_Start_Init 转换:', count)

# ===== C. 创建点 =====
def patch(p, old, new, cnt=1):
    s, enc, bom = read(p)
    assert s.count(old) == cnt, (p, old[:60], s.count(old))
    s = s.replace(old, new, cnt)
    write(p, s, enc, bom)
    print('patched', os.path.basename(p), '| braces', s.count('{'), s.count('}'))

# 1) 僵尸创建
patch(r'Assets\Resources\脚本\p_and_z_script.cs',
      '        return zombie1;' + '\r\n',
      '        zombie1.Start_Init();' + '\r\n' + '        return zombie1;' + '\r\n')

# 2) 植物创建（p_and_z_script）
patch(r'Assets\Resources\脚本\p_and_z_script.cs',
      '            a.carddata = card_data;' + '\r\n',
      '            a.carddata = card_data;' + '\r\n' + '            a.Start_Init();' + '\r\n')

# 3) 植物创建（Event_plantwillset）
patch(r'Assets\Resources\物体\控制\Event_plantwillset.cs',
      '                a.set_sleep(is_sleep);' + '\r\n' + '            }' + '\r\n',
      '                a.set_sleep(is_sleep);' + '\r\n' + '            }' + '\r\n' + '            a.Start_Init();' + '\r\n')

# 4) 植物创建（Event_mofangzhe）
patch(r'Assets\Resources\物体\植物\Event_mofangzhe.cs',
      '                        a.set_sleep(is_sleep);' + '\r\n' + '                    Destroy(gameObject);' + '\r\n',
      '                        a.set_sleep(is_sleep);' + '\r\n' + '                    a.Start_Init();' + '\r\n' + '                    Destroy(gameObject);' + '\r\n')

# 5) BOSS 创建（boss_blood_parent）
patch(r'Assets\Resources\物体\boss\boss_blood_parent.cs',
      '        return boss;' + '\r\n',
      '        boss.Start_Init();' + '\r\n' + '        return boss;' + '\r\n')

# 6) BOSS 创建（Event_scene_boss_create）
patch(r'Assets\Resources\物体\场景物体\Event_scene_boss_create.cs',
      '                    boss.is_two_line = is_two_lines;' + '\r\n',
      '                    boss.is_two_line = is_two_lines;' + '\r\n' + '                    boss.Start_Init();' + '\r\n')
print('done')

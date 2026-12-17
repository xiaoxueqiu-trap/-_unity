import os, re

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass
    return None

files = {}
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if f.endswith('.cs'):
            p = os.path.join(dp, f)
            s = read(p)
            if s is not None:
                files[f[:-3]] = s

# 类 -> (base, has On_Start_Init, is UnitScript)
info = {}
for cls, s in files.items():
    m = re.search(r'\bclass\s+(\w+)\s*:\s*([\w\.]+)', s)
    if not m:
        continue
    base = m.group(2)
    info[cls] = (base, 'On_Start_Init' in s, s)

def is_unit(cls, depth=0):
    if depth > 12 or cls not in info:
        return False
    base, own, s = info[cls]
    if base == 'UnitScript':
        return True
    if base == 'MonoBehaviour' or base == 'ScriptableObject':
        return False
    return is_unit(base, depth + 1)

print('=== Instantiate 取脚本组件、附近无 Start_Init 的类 ===')
targets = ['Event_boss_spark', 'Event_boss4shuizhu_line', 'Event_boss10guang', 'Event_gameover_screen',
           'Event_hulu', 'Event_lawncarcreate', 'Event_wuwang_light']
for t in targets:
    if t not in info:
        print('%-26s NOT FOUND' % t)
        continue
    base, own, s = info[t]
    print('%-26s base=%-20s UnitScript=%-5s 有On_Start_Init=%s' % (t, base, is_unit(t), own))

print()
print('=== 父类 virtual 方法被子类重名但未 override / new ===')
for cls, (base, own, s) in info.items():
    if base not in info:
        continue
    bs = info[base][2]
    # 父类 virtual/abstract 方法
    for vm in re.finditer(r'^[ \t]*(?:public |protected |internal )?(?:virtual |abstract )+[\w<>\[\],\s]+\s+(\w+)\s*\(', bs, re.M):
        name = vm.group(1)
        if name in ('Awake', 'Start', 'Update', 'OnEnable', 'OnDisable', 'OnDestroy', 'FixedUpdate', 'LateUpdate', 'OnStartClient'):
            pass
        # 子类同名方法
        for sm in re.finditer(r'^[ \t]*(?:public |protected |private |internal )?(?:static )?[\w<>\[\],\s]+\s+' + name + r'\s*\(', s, re.M):
            line = sm.group(0)
            if 'override' not in line and 'new ' not in line:
                print('%-26s 覆盖父类 %-18s 的 %s 未写 override' % (cls, base, name))
                break

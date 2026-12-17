import os, re

def read(p):
    b = open(p, 'rb').read()
    bom = b[:3] == b'\xef\xbb\xbf'
    try:
        s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
    except Exception:
        s = b.decode('gb18030'); enc = 'gb18030'
    sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
    return s.replace('\r\n', '\n').replace('\r', '\n'), enc, bom, sep

def write(p, t, enc, bom, sep):
    out = t.replace('\n', sep)
    data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
    if bom and enc == 'utf-8-sig':
        data = b'\xef\xbb\xbf' + data
    open(p, 'wb').write(data)

def method_end(t, sig_start, brace_anchor=None):
    # 找到方法体起始 '{' 与匹配 '}'，返回 (open_idx, close_idx)
    if brace_anchor is None:
        ob = t.index('{', sig_start)
    else:
        ob = t.index('{', brace_anchor)
    depth = 0
    for k in range(ob, len(t)):
        if t[k] == '{':
            depth += 1
        elif t[k] == '}':
            depth -= 1
            if depth == 0:
                return ob, k
    raise Exception('brace mismatch')

root = r'Assets\Resources\物体\子弹'

# ============ 3) 子弹脚本内 Destroy → Despawn ============
bullet_files = ['bulletparent.cs', 'shootbulletparent.cs', 'throwbulletparent.cs',
                'Event_baozi.cs', 'Event_basketball.cs', 'Event_bean.cs', 'Event_boss_bean.cs',
                'Event_butter.cs', 'Event_corn.cs', 'Event_jianci_bullet.cs', 'Event_juanxincai.cs',
                'Event_melom.cs', 'Event_star.cs', 'Event_wintermelom.cs']
for f in bullet_files:
    p = os.path.join(root, f)
    t, enc, bom, sep = read(p)
    n1 = t.count('Destroy(gameObject);')
    n2 = t.count('Destroy(transform.gameObject);')
    t = t.replace('Destroy(gameObject);', 'Despawn();')
    t = t.replace('Destroy(transform.gameObject);', 'Despawn();')
    if n1 or n2:
        write(p, t, enc, bom, sep)
    print('%-24s Destroy(gameObject)=%d Destroy(transform.gameObject)=%d' % (f, n1, n2))

# ============ 4) 抛掷类子弹 OnDestroy → On_Despawn ============
throw_files = ['Event_basketball.cs', 'Event_butter.cs', 'Event_corn.cs',
               'Event_juanxincai.cs', 'Event_melom.cs', 'Event_wintermelom.cs']
for f in throw_files:
    p = os.path.join(root, f)
    t, enc, bom, sep = read(p)
    m = re.search(r'private void OnDestroy\(\)', t)
    assert m, f
    ob, cb = method_end(t, m.start())
    method = t[m.start():cb + 1]
    new_method = method.replace('private void OnDestroy()', 'protected override void On_Despawn()', 1)
    wrapper = '''

    private void OnDestroy()
    {
        // 对象池：归还时已由 Despawn 触发过表现，这里只在被真正销毁（清场）时兜底
        if (in_pool)
            return;
        On_Despawn();
    }'''
    t = t[:m.start()] + new_method + wrapper + t[cb + 1:]
    write(p, t, enc, bom, sep)
    print('OnDestroy->On_Despawn:', f)

# ============ 5) image_angle_real_speed：Awake → On_Start_Init（每次复用都重新随机） ============
line_re = re.compile(r'^[ \t]*image_angle_real_speed = UnityEngine\.Random\.Range\(image_angle_speed\.x, image_angle_speed\.y\);[ \t]*\n', re.M)
for f in throw_files:
    p = os.path.join(root, f)
    t, enc, bom, sep = read(p)
    n = len(line_re.findall(t))
    assert n == 1, (f, n)
    t = line_re.sub('', t, 1)
    m = re.search(r'protected override void On_Start_Init\(\)\s*\{\s*\n(\s*)base\.On_Start_Init\(\);\s*\n', t)
    assert m, f
    insert = m.group(0) + m.group(1) + 'image_angle_real_speed = UnityEngine.Random.Range(image_angle_speed.x, image_angle_speed.y);\n'
    t = t[:m.start()] + insert + t[m.end():]
    write(p, t, enc, bom, sep)
    print('random move:', f)

# ============ 6) 创建子弹 → bullet_pool.create ============
types = ['Event_bean', 'Event_baozi', 'Event_boss_bean', 'Event_jianci_bullet', 'Event_star',
         'Event_basketball', 'Event_butter', 'Event_corn', 'Event_juanxincai', 'Event_melom',
         'Event_wintermelom', 'throwbulletparent', 'shootbulletparent']
rx = re.compile(r'global\.instance_create<(' + '|'.join(types) + r')>\(')
total = 0
for dp, dn, fs in os.walk(root):
    for f in sorted(fs):
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        t, enc, bom, sep = read(p)
        n = len(rx.findall(t))
        if not n:
            continue
        t = rx.sub(r'bullet_pool.create<\1>(', t)
        write(p, t, enc, bom, sep)
        total += n
        print('%-26s spawns -> bullet_pool: %d' % (f, n))
print('total bullet spawns replaced:', total)

# 子弹脚本目录外的创建处
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if os.path.abspath(dp).startswith(os.path.abspath(root)):
        continue
    for f in sorted(fs):
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        t, enc, bom, sep = read(p)
        n = len(rx.findall(t))
        if not n:
            continue
        t = rx.sub(r'bullet_pool.create<\1>(', t)
        write(p, t, enc, bom, sep)
        total += n
        print('%-26s spawns -> bullet_pool: %d' % (f, n))
print('total bullet spawns replaced (all):', total)

# ============ 7) global.FightDefault 清池 ============
gp = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'global.cs' in fs:
        gp = os.path.join(dp, 'global.cs')
        break
t, enc, bom, sep = read(gp)
old = '''    public static void FightDefault()
    {
        collision_script.collision_all.Clear();
'''
new = '''    public static void FightDefault()
    {
        bullet_pool.Clear();
        collision_script.collision_all.Clear();
'''
assert t.count(old) == 1
t = t.replace(old, new, 1)
write(gp, t, enc, bom, sep)
print('global.FightDefault: bullet_pool.Clear() added')

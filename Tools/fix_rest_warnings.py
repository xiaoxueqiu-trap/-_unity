import os, re, glob

TYPE_RE = r'(?:private|protected|public|internal|static|readonly|volatile|\s)*(?:float|int|bool|string|double|long|Vector2|Vector3|Vector4|Color|Transform|GameObject|SpriteRenderer|Material|AnimationClip|AudioClip|List<[^>]*>|Rigidbody2D|Collider|Animator|Sprite|Coroutine|WaitForSeconds|IEnumerator|System\.[A-Za-z\.]+)'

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

def plan(path, hint, member):
    s, enc, bom = read(path)
    nl = '\r\n' if '\r\n' in s else '\n'
    L = s.split(nl)

    def is_decl(i):
        t = L[i].strip()
        if t.startswith('//') or not re.search(r'\b' + re.escape(member) + r'\b', t):
            return False
        return bool(re.match(r'^(?:' + TYPE_RE + r')\s', t))

    idx = None
    for i in range(max(0, hint - 1), min(len(L), hint + 12)):
        if is_decl(i):
            idx = i
            break
    if idx is None:
        return None, 'decl-not-found', None
    rm = {idx}
    j = idx - 1
    while j >= 0 and L[j].strip().startswith('['):
        rm.add(j); j -= 1
    for i, l in enumerate(L):
        if i in rm:
            continue
        t = l.strip()
        if not re.search(r'\b' + re.escape(member) + r'\b', t) or t.startswith('//'):
            continue
        if re.match(r'^(?:' + TYPE_RE + r')\s+' + re.escape(member) + r'\s*(=|;)', t):
            continue  # 局部变量
        if re.fullmatch(re.escape(member) + r'\s*=\s*[^;()\+\-]+;', t):
            rm.add(i); continue
        if re.fullmatch(re.escape(member) + r'\s*(\+=|-=)\s*[^;()]+;', t):
            rm.add(i); continue
        return None, 'complex: ' + t[:60], None
    return dict(rm=sorted(rm), nl=nl, enc=enc, bom=bom), None, s

def apply_one(path, member, hint):
    pl, err, s = plan(path, hint, member)
    if not pl:
        return err
    L = s.split(pl['nl'])
    out = [l for i, l in enumerate(L) if i not in set(pl['rm'])]
    for i, l in enumerate(out):
        if re.search(r'\b' + re.escape(member) + r'\b', l) and not l.strip().startswith('//'):
            return 'left-ref: ' + l.strip()[:60]
    write(path, pl['nl'].join(out), pl['enc'], pl['bom'])
    return None

TODO = [
    (r'Assets\Resources\物体\僵尸\读报\Event_dubao.cs', 'ani_is_fight', 40),
    (r'Assets\Resources\物体\僵尸\海豚\Event_haitun.cs', 'ani_idle', 40),
    (r'Assets\Resources\测试\unit.cs', 'ani_la', 25),
    (r'Assets\Resources\物体\僵尸\撑杆\Event_chengan.cs', 'ani_is_fight', 40),
    (r'Assets\Resources\物体\控制\Event_fightcontrol.cs', 'is_endless_flag', 55),
    (r'Assets\Resources\物体\僵尸\扶梯\Event_futi.cs', 'ani_is_fight', 34),
    (r'Assets\Resources\物体\植物\Event_sanxiansheshou.cs', 'bullet_dx', 48),
]

for path, member, hint in TODO:
    if not os.path.exists(path):
        print('MISSING', path); continue
    err = apply_one(path, member, hint)
    print(('OK   ' if err is None else 'SKIP ') + os.path.basename(path) + ' ' + member + ('' if err is None else ' -> ' + err))

# ---- Event_sun.alpha：删字段声明 + Start 里的 alpha = 1; ----
p = r'Assets\Resources\物体\杂项\Event_sun.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
L = s.split(nl)
out = []
for i, l in enumerate(L):
    t = l.strip()
    if re.fullmatch(r'private\s+float\s+alpha\s*;', t):
        continue
    if t == 'alpha = 1;':
        continue
    out.append(l)
write(p, nl.join(out), enc, bom)
print('OK   Event_sun alpha')

# ---- Event_fightcontrol.timestep：只删声明（其它引用都在块注释里）----
p = r'Assets\Resources\物体\控制\Event_fightcontrol.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
L = s.split(nl)
out = [l for l in L if not re.fullmatch(r'private\s+float\s+timestep\s*=\s*0\s*;', l.strip())]
write(p, nl.join(out), enc, bom)
print('OK   Event_fightcontrol timestep')

# ---- CS0108：HitImpactEffectsPreview.light 前加 new ----
p = r'Assets\Travis Game Assets\Hit Impact Effects\Demo Scene\Scripts\HitImpactEffectsPreview.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
L = s.split(nl)
done = False
for i, l in enumerate(L):
    m = re.match(r'(\s*)((?:public|private|protected)\s+)(Light)(\s+light\b;)', l)
    if m:
        L[i] = m.group(1) + m.group(2) + 'new ' + l.strip()
        done = True
        break
if done:
    write(p, nl.join(L), enc, bom)
print('CS0108 new keyword:', done)

# ---- 删掉 csc.rsp（用户不要静音）----
if os.path.exists(r'Assets\csc.rsp'):
    os.remove(r'Assets\csc.rsp')
    print('removed Assets/csc.rsp')

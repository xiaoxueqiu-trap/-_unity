import os, re, glob

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass
    return None

def span(s, name):
    m = re.search(r'[ \t]*(?:public|private|protected)?[ \t]*(?:override[ \t]+|virtual[ \t]+)?[\w<>\[\]]+[ \t]+' + name + r'[ \t]*\([^)]*\)[ \t]*\r?\n?[ \t]*\{', s)
    if not m:
        return None
    j = m.end() - 1
    depth = 0
    for k in range(j, len(s)):
        if s[k] == '{':
            depth += 1
        elif s[k] == '}':
            depth -= 1
            if depth == 0:
                return (m.start(), j, k)
    return None

# ---------- 1) On_Start_Init 里是否用了 StartCoroutine ----------
print('=== On_Start_Init 里使用 StartCoroutine / Invoke 的类 ===')
found = False
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s = read(p)
        if s is None or 'On_Start_Init' not in s:
            continue
        sp = span(s, 'On_Start_Init')
        if not sp:
            continue
        body = s[sp[1]:sp[2]]
        for kw in ('StartCoroutine', 'Invoke('):
            if kw in body:
                print('   %-46s %s' % (os.path.basename(p), kw))
                found = True
if not found:
    print('   无')

# ---------- 2) 战场场景里是否有初始未激活、且挂了 UnitScript 的物体 ----------
print()
print('=== 战场场景中初始未激活的对象（带脚本） ===')
meta = {}
for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if f.endswith('.cs.meta'):
            q = os.path.join(dp, f)
            m = re.search(r'guid: (\w+)', read(q) or '')
            if m:
                meta[m.group(1)] = q[:-5]

unit_guids = set()
for g, p in meta.items():
    if not p.startswith('Assets\\Resources'):
        continue
    s = read(p) or ''
    if re.search(r'class\s+\w+\s*:\s*(UnitScript|\w*)\b', s) and ('On_Start_Init' in s or ': UnitScript' in s):
        unit_guids.add(g)
print('   已知 UnitScript 类脚本 guid 数:', len(unit_guids))

for sc in sorted(glob.glob(r'Assets\Resources\房间\*.unity')):
    t = read(sc) or ''
    if '653de9121fbe70d459c1aff85f152082' not in t:   # obj_terrain prefab
        continue
    # 收集未激活 GameObject 的 fileID
    inactive = set()
    for m in re.finditer(r'--- !u!1 &(-?\d+)\nGameObject:\n(.*?)(?=\n--- |\Z)', t, re.S):
        if re.search(r'm_IsActive: 0', m.group(2)):
            inactive.add(m.group(1))
    hits = []
    for m in re.finditer(r'--- !u!114 &(-?\d+)\nMonoBehaviour:\n(.*?)(?=\n--- |\Z)', t, re.S):
        body = m.group(2)
        go = re.search(r'm_GameObject: \{fileID: (-?\d+)\}', body)
        sg = re.search(r'm_Script: \{fileID: -?\d+, guid: (\w+)', body)
        if go and sg and go.group(1) in inactive and sg.group(1) in unit_guids:
            hits.append((go.group(1), sg.group(1)))
    print('   %-18s 未激活对象数=%-3d 其中带UnitScript=%d' % (os.path.basename(sc), len(inactive), len(hits)))

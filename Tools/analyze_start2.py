import os, re, json

files = {}
for dp, dn, fs in os.walk('Assets'):
    if not dp.startswith('Assets\\Resources') and dp != 'Assets\\Resources':
        # 只处理游戏脚本 Resources 目录
        pass
    for f in fs:
        if not f.endswith('.cs'):
            continue
        q = os.path.join(dp, f)
        if not q.startswith('Assets\\Resources'):
            continue
        try:
            b = open(q, 'rb').read()
        except Exception:
            continue
        s = None
        for e in ('utf-8-sig', 'gb18030'):
            try:
                s = b.decode(e); break
            except Exception:
                pass
        if s is None:
            continue
        files[q] = s

def method_span(s, name):
    m = re.search(r'[ \t]*(?:public|private|protected)?[ \t]*(?:override[ \t]+|virtual[ \t]+)?void[ \t]+' + name + r'[ \t]*\([ \t]*\)[ \t]*\r?\n?[ \t]*\{', s)
    if not m:
        return None
    j = m.end() - 1  # '{'
    depth = 0
    for k in range(j, len(s)):
        if s[k] == '{':
            depth += 1
        elif s[k] == '}':
            depth -= 1
            if depth == 0:
                return (m.start(), j, k)  # (decl_start, body_start, body_end)
    return None

EXTERNAL = ['global', 'GameWorld', 'boss_script', 'p_and_z_script', 'collision_script', 'grass_script',
            'FindObjectOfType', 'FindObjectsOfType', 'GameObject.Find', 'Camera.main', 'SceneManager',
            'SaveLoad', 'shoot_Bullet_Prefab_Use', 'plant_prefab', 'boss_prefab', 'plantwillset',
            'longcard', 'fight_data', 'Time.', 'Random.', 'Instantiate(', 'Destroy(']

report = []
for q, s in files.items():
    span = method_span(s, 'Start')
    if not span:
        continue
    decl, bs, be = span
    body = s[bs + 1:be]
    if not body.strip():
        continue

    cm = re.search(r'class\s+(\w+)\s*:\s*(\w+)', s)
    cls, base = (cm.group(1), cm.group(2)) if cm else ('?', '?')

    ext = sorted({e for e in EXTERNAL if e in body})
    # 本类自己定义的方法调用（1 层）
    local_calls = set(re.findall(r'\b(\w+)\s*\(', body))
    local_calls -= set(['if', 'for', 'while', 'switch', 'return', 'new', 'typeof', 'nameof', 'base', 'Vector3', 'Vector2', 'Mathf', 'Debug', 'Destroy', 'Instantiate', 'GetComponent', 'GetChild', 'Find', 'StartCoroutine', 'Invoke', 'SetActive'])
    for name in list(local_calls):
        sp = method_span(s, name)
        if sp:
            inner = s[sp[1] + 1:sp[2]]
            for e in EXTERNAL:
                if e in inner and e not in ext:
                    ext.append(e)
    ext = sorted(set(ext))

    pub = re.findall(r'\bpublic\s+(?:[\w<>\[\],\s\.]+?)\s+(\w+)\s*[;=]', s)
    pub_writes = sorted({p for p in pub if re.search(r'\b' + re.escape(p) + r'\s*=[^=]', body)})

    has_base_start = 'base.Start()' in body
    has_awake = method_span(s, 'Awake') is not None
    base_has_awake = False  # 无法可靠判断基类，先标记
    if base not in ('MonoBehaviour',):
        base_has_awake = True  # 保守：自定义基类视为可能带 Awake

    if ext or has_base_start:
        cat = 'X'
    elif base_has_awake:
        cat = 'X2'   # 基类可能带 Awake，移动会覆盖，需人工
    elif pub_writes:
        cat = 'P'
    else:
        cat = 'S'

    report.append(dict(file=q.replace('Assets\\', ''), cls=cls, base=base, cat=cat,
                       ext=ext, pub=pub_writes, has_awake=has_awake,
                       lines=len([l for l in body.replace('\r', '').split('\n') if l.strip()])))

from collections import Counter
print('Resources 下 Start 方法:', len(report))
print(Counter(r['cat'] for r in report))
print()
for cat in ('S', 'P', 'X2'):
    print('=' * 20, cat)
    for r in report:
        if r['cat'] == cat:
            print('  %-62s %-28s awake=%s ext=%s' % (r['file'], r['cls'], 'Y' if r['has_awake'] else '-', ','.join(r['ext'][:4])[:40]))
json.dump(report, open('Tools/start_report.json', 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
print()
print('full report -> Tools/start_report.json')

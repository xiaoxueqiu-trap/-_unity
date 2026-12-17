import os, re
from collections import Counter, defaultdict

files = {}
for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        q = os.path.join(dp, f)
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

def method_body(s, name, start_idx=0):
    """返回 (body_start, body_end) 行号，body 为花括号内文本"""
    m = re.search(r'\b(?:protected|public|private)?\s*(?:override\s+|virtual\s+)?void\s+' + name + r'\s*\(\s*\)', s[start_idx:])
    if not m:
        return None
    i = start_idx + m.end()
    j = s.find('{', i)
    if j < 0:
        return None
    depth = 0
    for k in range(j, len(s)):
        if s[k] == '{':
            depth += 1
        elif s[k] == '}':
            depth -= 1
            if depth == 0:
                return (j + 1, k)
    return None

EXTERNAL = ['global.', 'GameWorld', 'boss_script', 'p_and_z_script', 'collision_script', 'grass_script',
            'FindObjectOfType', 'FindObjectsOfType', 'GameObject.Find', 'Camera.main', 'SceneManager',
            'SaveLoad', 'shoot_Bullet_Prefab_Use', 'plant_prefab', 'boss_prefab', 'plantwillset',
            'longcard', 'fight_data', 'ui.', 'Event_']

rows = []
for q, s in files.items():
    body = method_body(s, 'Start')
    if body is None:
        continue
    a, b = body
    txt = s[a:b]
    lines = [l.strip() for l in txt.replace('\r', '').split('\n') if l.strip() and not l.strip().startswith('//')]
    if not lines:
        continue

    # 基类
    cm = re.search(r'class\s+(\w+)\s*:\s*(\w+)', s)
    cls, base = (cm.group(1), cm.group(2)) if cm else ('?', '?')

    # 是否 override
    is_override = re.search(r'void\s+Start\s*\(', s) is not None and 'override' in s[max(0, s.find('void Start') - 40):s.find('void Start')]

    ext = sorted({e for e in EXTERNAL if e in txt})
    # public 字段
    pub = re.findall(r'\bpublic\s+(?:[\w<>\[\],\s]+?)\s+(\w+)\s*[;=]', s)
    pub_writes = sorted({p for p in pub if re.search(r'\b' + re.escape(p) + r'\s*=[^=]', txt)})
    has_base_call = 'base.Start()' in txt
    has_coro = 'StartCoroutine' in txt or 'Invoke(' in txt
    has_instantiate = 'Instantiate(' in txt
    has_find = any(k in txt for k in ('GetChild(', 'Find(', 'GetComponent'))

    rows.append(dict(file=q, cls=cls, base=base, ext=ext, pub_writes=pub_writes,
                     base_call=has_base_call, coro=has_coro, inst=has_instantiate,
                     find=has_find, is_override=is_override, nlines=len(lines)))

print('Start 方法总数:', len(rows))
print()
cat = Counter()
for r in rows:
    if r['ext'] or r['base_call']:
        cat['X 外部调用/基类'] += 1
    elif r['pub_writes']:
        cat['P 依赖外部赋值'] += 1
    else:
        cat['S 自身初始化'] += 1
for k, v in cat.items():
    print('  %-16s %d' % (k, v))

print()
print('=== 前 40 个 S 类（可安全移到 Awake）===')
n = 0
for r in rows:
    if not r['ext'] and not r['base_call'] and not r['pub_writes']:
        n += 1
        if n <= 40:
            print('  %-70s %s' % (os.path.relpath(r['file'], 'Assets'), r['cls']))
print('  ... S 类共', n)

print()
print('=== P 类（要 Event_Init_Set）前 40 ===')
n = 0
for r in rows:
    if not r['ext'] and not r['base_call'] and r['pub_writes']:
        n += 1
        if n <= 40:
            print('  %-70s %s  writes=%s' % (os.path.relpath(r['file'], 'Assets'), r['cls'], ','.join(r['pub_writes'][:5])))
print('  ... P 类共', n, '(尚未过滤外部调用)')

print()
print('=== X 类（外部调用，需人工）前 30 ===')
n = 0
for r in rows:
    if r['ext'] or r['base_call']:
        n += 1
        if n <= 30:
            print('  %-60s %-26s ext=%s base=%s' % (os.path.relpath(r['file'], 'Assets'), r['cls'], ','.join(r['ext'][:4]), 'Y' if r['base_call'] else ''))
print('  ... X 类共', n)

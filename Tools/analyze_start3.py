import os, re, json
from collections import Counter

files = {}
for dp, dn, fs in os.walk(r'Assets\Resources'):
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
        if s is not None:
            files[q] = s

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

EXTERNAL = ['global', 'GameWorld', 'boss_script', 'p_and_z_script', 'collision_script', 'grass_script',
            'FindObjectOfType', 'FindObjectsOfType', 'GameObject.Find', 'Camera.main', 'SceneManager',
            'SaveLoad', 'shoot_Bullet_Prefab_Use', 'plant_prefab', 'boss_prefab', 'plantwillset',
            'longcard', 'fight_data']

WHITELIST = set('''Mathf Debug GetComponent GetComponents GetComponentInChildren GetComponentInParent
GetChild Find SetActive StartCoroutine StopCoroutine StopAllCoroutines Invoke InvokeRepeating CancelInvoke
Instantiate Destroy DestroyImmediate Vector2 Vector3 Vector4 Quaternion Color Random Time string
SetFloat SetInt SetColor SetVector GetPropertyBlock SetPropertyBlock LayerMask NameToLayer GetMask
Play ResetTrigger SetTrigger SetBool SetInteger SetLayerWeight CrossFade AnimationClip AnimationState
SetAnimation AddAnimation FindBone FindSlot FindSkin GetAttachment SetAttachment SetSkin
CreateInstance AddComponent TryGetComponent TryGetComponentInChildren DontDestroyOnLoad
AudioSource SpriteRenderer Animator ParticleSystem TMP_Text TextMeshPro Raycast Physics'''.split())

report = []
for q, s in files.items():
    sp = span(s, 'Start')
    if not sp:
        continue
    decl, bs, be = sp
    body = s[bs + 1:be]
    if not body.strip():
        continue

    cm = re.search(r'class\s+(\w+)\s*:\s*(\w+)', s)
    cls, base = (cm.group(1), cm.group(2)) if cm else ('?', '?')

    ext = sorted({e for e in EXTERNAL if e in body})
    base_start = 'base.Start()' in body
    base_awake_risk = base not in ('MonoBehaviour',)

    # 调用分析
    calls = set(re.findall(r'\b(\w+)\s*\(', body))
    calls -= {'if', 'for', 'while', 'switch', 'return', 'new', 'typeof', 'nameof', 'catch', 'using', 'base'}
    unresolved = []
    for name in sorted(calls):
        if name in WHITELIST:
            continue
        msp = span(s, name)
        if msp:
            inner = s[msp[1] + 1:msp[2]]
            for e in EXTERNAL:
                if e in inner and e not in ext:
                    ext.append(e)
        else:
            unresolved.append(name)

    pub = re.findall(r'\bpublic\s+(?:[\w<>\[\],\s\.]+?)\s+(\w+)\s*[;=]', s)
    pub_writes = sorted({p for p in pub if re.search(r'\b' + re.escape(p) + r'\s*=[^=]', body)})

    if ext or base_start:
        cat = 'X'
    elif base_awake_risk:
        cat = 'X2'
    elif unresolved:
        cat = 'U'
    elif pub_writes:
        cat = 'P'
    else:
        cat = 'S'

    report.append(dict(file=q, cls=cls, base=base, cat=cat, ext=sorted(set(ext)),
                       unresolved=unresolved, pub=pub_writes,
                       has_awake=span(s, 'Awake') is not None,
                       body_len=len(body)))

print('Resources Start:', len(report), Counter(r['cat'] for r in report))
print()
for cat, label in [('S', 'S 可直接移 Awake'), ('P', 'P 需 Event_Init_Set'), ('U', 'U 调用了找不到的方法(需人工)'), ('X2', 'X2 基类可能带 Awake(需人工)')]:
    print('=' * 18, label)
    for r in report:
        if r['cat'] == cat:
            print('  %-64s %-26s %s' % (r['file'].replace('Assets\\Resources\\', ''), r['cls'],
                                        ('unresolved=' + ','.join(r['unresolved'][:3])) if r['unresolved'] else ''))
print()
json.dump(report, open('Tools/start_report.json', 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
print('report -> Tools/start_report.json  (X 共 %d 个)' % sum(1 for r in report if r['cat'] == 'X'))

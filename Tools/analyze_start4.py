import os, re, json
from collections import Counter

mounted = set(l.strip() for l in open('Tools/scene_mounted_scripts.txt', encoding='utf-8') if l.strip())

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

rows = []
for q, s in files.items():
    sp = span(s, 'Start')
    if not sp:
        continue
    body = s[sp[1] + 1:sp[2]]
    if not body.strip():
        continue
    cm = re.search(r'class\s+(\w+)\s*:\s*(\w+)', s)
    cls, base = (cm.group(1), cm.group(2)) if cm else ('?', '?')
    base_start = 'base.Start()' in body
    custom_base = base not in ('MonoBehaviour',)
    pub = re.findall(r'\bpublic\s+(?:[\w<>\[\],\s\.]+?)\s+(\w+)\s*[;=]', s)
    pub_writes = sorted({p for p in pub if re.search(r'\b' + re.escape(p) + r'\s*=[^=]', body)})
    rows.append(dict(file=q, cls=cls, base=base, mounted=q in mounted,
                     base_start=base_start, custom_base=custom_base,
                     pub=pub_writes, lines=len([l for l in body.replace('\r', '').split('\n') if l.strip()])))

print('Resources Start 方法:', len(rows))
print('  其中挂在场景里的脚本的 Start:', sum(1 for r in rows if r['mounted']))
print('  运行时创建脚本的 Start:', sum(1 for r in rows if not r['mounted']))
print()

rt = [r for r in rows if not r['mounted']]
print('运行时创建脚本细分:')
cat = Counter()
for r in rt:
    if r['base_start']:
        cat['A 调用 base.Start()（需连同基类一起改，人工）'] += 1
    elif r['custom_base']:
        cat['B 自定义基类（基类可能带 Awake，人工）'] += 1
    elif r['pub']:
        cat['C 依赖创建者赋值（Event_Init_Set）'] += 1
    else:
        cat['D 可直接移到 Awake'] += 1
for k, v in cat.items():
    print('   %-46s %d' % (k, v))
print()

print('=== C（依赖赋值 → Event_Init_Set）===')
for r in rt:
    if not r['base_start'] and not r['custom_base'] and r['pub']:
        print('  %-62s %-28s writes=%s' % (r['file'].replace('Assets\\Resources\\', ''), r['cls'], ','.join(r['pub'][:4])))
print()
print('=== A/B（人工）===')
for r in rt:
    if r['base_start'] or r['custom_base']:
        print('  %-62s %-26s base=%-20s %s' % (r['file'].replace('Assets\\Resources\\', ''), r['cls'], r['base'],
                                                'base.Start' if r['base_start'] else ''))
print()
print('=== 场景挂载脚本里的 Start ===')
for r in rows:
    if r['mounted']:
        print('  %-62s %-28s base=%s' % (r['file'].replace('Assets\\Resources\\', ''), r['cls'], r['base']))
json.dump(rows, open('Tools/start_report2.json', 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
print()
print('report -> Tools/start_report2.json')

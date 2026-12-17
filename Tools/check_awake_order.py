import os, re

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

# Event_terrain.Awake 里定义的 global 成员
t = read(r'Assets\Resources\物体\world\Event_terrain.cs')
sp = span(t, 'Awake')
body = t[sp[1]:sp[2]]
defined = sorted(set(re.findall(r'\bglobal\.(\w+)\s*=', body)))
print('Event_terrain.Awake 定义的 global 成员:')
print('   ', ', '.join(defined))
print()

scene_scripts = [l.strip() for l in open('Tools/battle_scene_scripts.txt', encoding='utf-8') if l.strip()]
print('战场场景脚本:', len(scene_scripts))
print()
for p in scene_scripts:
    s = read(p)
    if s is None:
        continue
    cls = re.search(r'class\s+(\w+)', s)
    name = cls.group(1) if cls else p
    aw = span(s, 'Awake')
    if not aw:
        continue
    ab = s[aw[1]:aw[2]]
    hits = [g for g in defined if re.search(r'\bglobal\.' + re.escape(g) + r'\b', ab)]
    if hits:
        print('%-32s Awake 使用了: %s' % (name, ', '.join(hits)))

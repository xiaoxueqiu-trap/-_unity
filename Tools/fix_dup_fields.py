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

files = [r'物体\植物\其他\Event_plant_squash.cs',
         r'物体\杂项\Event_prompt.cs',
         r'物体\植物\爆炸\火爆辣椒爆炸\Event_jala_fire.cs',
         r'物体\植物\爆炸\火爆辣椒爆炸\Event_jala_fire_over.cs',
         r'物体\僵尸\其他\灰烬\Event_zombieboom.cs',
         r'物体\boss\第4期\幽幽子\Event_fuhuopartical.cs']

pat = re.compile(r'^\s*(?:private\s+|public\s+|protected\s+)?(Animator|SpriteRenderer|TMP_Text)\s+(\w+)\s*;\s*$')

for rel in files:
    p = os.path.join(r'Assets\Resources', rel)
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    L = s.split(nl)
    # 已有 SerializeField 字段名
    ser = set(re.findall(r'\[SerializeField\]\s+private\s+\w+\s+(\w+)\s*;', s))
    out = []
    removed = []
    for line in L:
        m = pat.match(line)
        if m and m.group(2) in ser:
            removed.append(line.strip())
            continue
        out.append(line)
    s2 = nl.join(out)

    # 合并重复的 [Header("预制体引用")]：只保留第一个
    first = s2.find('[Header("预制体引用")]')
    if first >= 0:
        head = s2[:first + len('[Header("预制体引用")]')]
        tail = s2[first + len('[Header("预制体引用")]'):]
        tail = tail.replace('[Header("预制体引用")]' + nl, '')
        s2 = head + tail

    write(p, s2, enc, bom)
    print(rel, '| removed old decls:', removed)
print('done')

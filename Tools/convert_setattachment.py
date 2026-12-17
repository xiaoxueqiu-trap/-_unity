import os, re, json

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

ZOMBIE_DIR = r'Assets\Resources\物体\僵尸'
SPINE_DIR = r'Assets\Resources\精灵\僵尸'

def find_jsons(folder):
    d = os.path.join(SPINE_DIR, folder)
    if not os.path.isdir(d):
        return []
    return [os.path.join(d, f) for f in os.listdir(d) if f.endswith('.json')]

def load_skin_slots(path):
    try:
        d = json.load(open(path, encoding='utf-8'))
    except Exception:
        return {}
    # slots 默认附件
    out = {}
    for s in d.get('slots', []):
        nm = s.get('name')
        att = s.get('attachment')
        out.setdefault(nm, [])
        if att:
            out[nm].append(att)
    # 各 skin 的附件（default 优先）
    skins = d.get('skins', [])
    skins_sorted = sorted(skins, key=lambda s: 0 if s.get('name') == 'default' else 1)
    for sk in skins_sorted:
        for slot, atts in sk.get('attachments', {}).items():
            out.setdefault(slot, [])
            for a in atts.keys():
                if a not in out[slot]:
                    out[slot].append(a)
    return out

# 收集每个僵尸脚本里的 SetAttachment 字面量
pat = re.compile(r'skeleton\.SetAttachment\(\s*"([^"]+)"\s*,\s*"([^"]+)"\s*\)')
report = {}
total = 0
for dp, dn, fs in os.walk(ZOMBIE_DIR):
    folder = os.path.basename(dp)
    jsons = find_jsons(folder)
    if not jsons:
        continue
    slot_map = {}
    for j in jsons:
        for k, v in load_skin_slots(j).items():
            slot_map.setdefault(k, v)
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s, enc, bom = read(p)
        if s is None or 'skeleton.SetAttachment' not in s:
            continue
        crlf = '\r\n' in s
        t = s.replace('\r\n', '\n').replace('\r', '\n')
        changed = 0
        per_slot = {}

        def repl(m):
            slot, att = m.group(1), m.group(2)
            lst = slot_map.get(slot) or [slot]
            if att not in lst:
                return m.group(0)
            idx = lst.index(att)
            per_slot[slot] = lst
            return 'skinSwapper.SetPartState("%s", %d)' % (slot, idx)

        t2 = pat.sub(repl, t)
        if t2 != t:
            if t2.count('{') != t.count('{') or True:
                pass
            write(p, t2.replace('\n', '\r\n') if crlf else t2, enc, bom)
            changed = t.count('skeleton.SetAttachment') - t2.count('skeleton.SetAttachment')
            total += changed
            print('converted', f, changed)
            report.setdefault(folder, {})
            for slot, lst in per_slot.items():
                report[folder][slot] = lst

print('total replaced', total)
out = r'Tools\swapper_parts.json'
json.dump(report, open(out, 'w', encoding='utf-8'), ensure_ascii=False, indent=2)
print('parts table ->', out)
print(json.dumps(report, ensure_ascii=False, indent=2)[:2000])

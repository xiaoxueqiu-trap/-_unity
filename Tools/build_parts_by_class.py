import os, re, json

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass
    return None

ZOMBIE_DIR = r'Assets\Resources\物体\僵尸'
SPINE_DIR = r'Assets\Resources\精灵\僵尸'

def load_skin_slots(path):
    try:
        d = json.load(open(path, encoding='utf-8'))
    except Exception:
        return {}
    out = {}
    for s in d.get('slots', []):
        nm = s.get('name')
        att = s.get('attachment')
        out.setdefault(nm, [])
        if att and att not in out[nm]:
            out[nm].append(att)
    skins = d.get('skins', [])
    skins_sorted = sorted(skins, key=lambda s: 0 if s.get('name') == 'default' else 1)
    for sk in skins_sorted:
        for slot, atts in sk.get('attachments', {}).items():
            out.setdefault(slot, [])
            for a in atts.keys():
                if a not in out[slot]:
                    out[slot].append(a)
    return out

pat = re.compile(r'skinSwapper\.SetPartState\(\s*"([^"]+)"\s*,\s*(-?\d+)\s*\)')
table = {}
for dp, dn, fs in os.walk(ZOMBIE_DIR):
    folder = os.path.basename(dp)
    jdir = os.path.join(SPINE_DIR, folder)
    slot_map = {}
    if os.path.isdir(jdir):
        for j in os.listdir(jdir):
            if j.endswith('.json'):
                for k, v in load_skin_slots(os.path.join(jdir, j)).items():
                    slot_map.setdefault(k, v)
    if not slot_map:
        continue
    for f in fs:
        if not f.endswith('.cs'):
            continue
        s = read(os.path.join(dp, f))
        if not s or 'skinSwapper.SetPartState' not in s:
            continue
        slots = []
        for m in pat.finditer(s):
            slot = m.group(1)
            if slot in slot_map and slot not in slots:
                slots.append(slot)
        if not slots:
            continue
        cls = f[:-3]
        table[cls] = {slot: slot_map[slot] for slot in slots}

json.dump(table, open(r'Tools\swapper_parts_by_class.json', 'w', encoding='utf-8'), ensure_ascii=False, indent=2)
print('classes:', len(table))
for k, v in table.items():
    print('%-24s %s' % (k, ', '.join(v.keys())))

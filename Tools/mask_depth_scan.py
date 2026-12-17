import os, re

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass
    return None

parent = {}
files = {}
for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s = read(p)
        if s is None:
            print('READ FAIL cs', p)
            continue
        for m in re.finditer(r'\bclass\s+(\w+)\s*(?::\s*([^\{\n]+))?', s):
            name = m.group(1); base = m.group(2)
            if not base:
                continue
            b0 = re.split(r',', base)[0].strip(); b0 = re.sub(r'<.*>', '', b0); b0 = b0.split('.')[-1]
            parent.setdefault(name, set()).add(b0); files.setdefault(name, []).append(p)

def descends(c):
    seen = set(); stack = [c]
    while stack:
        x = stack.pop()
        for b in parent.get(x, ()):
            if b == 'gongyuan_parent':
                return True
            if b not in seen:
                seen.add(b); stack.append(b)
    return False

subs = set(c for c in parent if c != 'gongyuan_parent' and descends(c))

# guid: 类名 -> 声明该类的 .cs 文件对应 meta 的 guid
guids = {}
for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s = read(p)
        if s is None:
            continue
        names = set(re.findall(r'\bclass\s+(\w+)', s))
        hit = names & subs
        if not hit:
            continue
        meta = p + '.meta'
        if not os.path.exists(meta):
            print('NO META', p)
            continue
        ms = read(meta)
        m = re.search(r'guid:\s*([0-9a-f]{32})', ms or '')
        if not m:
            continue
        for n in hit:
            guids.setdefault(n, m.group(1))
print('subclass guids:', len(guids), 'of', len(subs))
print('missing:', sorted(subs - set(guids)))

gset = set(guids.values())
vals = {}
hits = 0
fields = 0
bad = []
for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if not f.endswith('.prefab'):
            continue
        p = os.path.join(dp, f)
        s = read(p)
        if s is None:
            bad.append(p); continue
        blocks = re.split(r'(?=^--- !u!)', s, flags=re.M)
        for b in blocks:
            m = re.search(r'm_Script: \{fileID: 11500000, guid: ([0-9a-f]{32})', b)
            if m and m.group(1) in gset and 'mask_depth' in b:
                hits += 1
                for mm in re.finditer(r'^(\s*)mask_depth: (.*)$', b, re.M):
                    v = mm.group(2).strip()
                    vals[v] = vals.get(v, 0) + 1
                    fields += 1
# PrefabInstance 里的 mask_depth 覆盖
mods = 0
for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if not f.endswith('.prefab'):
            continue
        s = read(os.path.join(dp, f))
        if s is None:
            continue
        for mm in re.finditer(r'propertyPath: mask_depth\n\s*value: (.*)', s):
            mods += 1
            key = 'MOD:' + mm.group(1).strip()
            vals[key] = vals.get(key, 0) + 1
print('components(gongyuan sub) with mask_depth:', hits, 'fields:', fields, 'mods:', mods)
print('values:', vals)
print('read-fail prefabs:', bad[:10])

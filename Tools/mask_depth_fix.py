import os, re

def read(p):
    b = open(p, 'rb').read()
    bom = b[:3] == b'\xef\xbb\xbf'
    try:
        s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
    except Exception:
        s = b.decode('gb18030'); enc = 'gb18030'
    sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
    return s.replace('\r\n', '\n').replace('\r', '\n'), enc, bom, sep

def write(p, t, enc, bom, sep):
    out = t.replace('\n', sep)
    data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
    if bom and enc == 'utf-8-sig':
        data = b'\xef\xbb\xbf' + data
    open(p, 'wb').write(data)

parent = {}
for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        b = open(p, 'rb').read()
        s = None
        for e in ('utf-8-sig', 'gb18030'):
            try:
                s = b.decode(e); break
            except Exception:
                pass
        if s is None:
            continue
        for m in re.finditer(r'\bclass\s+(\w+)\s*(?::\s*([^\{\n]+))?', s):
            name = m.group(1); base = m.group(2)
            if not base:
                continue
            b0 = re.split(r',', base)[0].strip(); b0 = re.sub(r'<.*>', '', b0); b0 = b0.split('.')[-1]
            parent.setdefault(name, set()).add(b0)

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
guids = {}
for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        b = open(p, 'rb').read()
        s = None
        for e in ('utf-8-sig', 'gb18030'):
            try:
                s = b.decode(e); break
            except Exception:
                pass
        if s is None:
            continue
        names = set(re.findall(r'\bclass\s+(\w+)', s)) & subs
        if not names:
            continue
        meta = p + '.meta'
        if not os.path.exists(meta):
            continue
        ms = open(meta, 'r', encoding='utf-8', errors='replace').read()
        m = re.search(r'guid:\s*([0-9a-f]{32})', ms)
        if m:
            for n in names:
                guids.setdefault(n, m.group(1))
gset = set(guids.values())

changed_files = []
changed_fields = 0
examples = []
for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if not f.endswith('.prefab'):
            continue
        p = os.path.join(dp, f)
        b = open(p, 'rb').read()
        try:
            s = b.decode('utf-8-sig'); enc = 'utf-8-sig'; bom = b[:3] == b'\xef\xbb\xbf'
        except Exception:
            try:
                s = b.decode('gb18030'); enc = 'gb18030'; bom = False
            except Exception:
                continue
        sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
        t = s.replace('\r\n', '\n').replace('\r', '\n')

        blocks = re.split(r'(?=^--- !u!)', t, flags=re.M)
        new_blocks = []
        local = 0
        for blk in blocks:
            m = re.search(r'm_Script: \{fileID: 11500000, guid: ([0-9a-f]{32})', blk)
            if m and m.group(1) in gset and re.search(r'^\s*mask_depth:', blk, re.M):
                pat = re.compile(r'^(\s*)mask_depth: [^\n]*', re.M)
                local += len(pat.findall(blk))
                blk = pat.sub(lambda mm: mm.group(1) + 'mask_depth: 0.1', blk)
            new_blocks.append(blk)
        if local:
            t = ''.join(new_blocks)
            write(p, t, enc, bom, sep)
            changed_files.append((f, local))
            changed_fields += local
            if len(examples) < 5:
                examples.append((f, local))

print('prefabs changed:', len(changed_files), 'fields changed:', changed_fields)
for x in changed_files:
    print('  %-34s %d' % x)

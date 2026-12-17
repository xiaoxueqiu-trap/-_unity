import os, re, sys

DRY = os.environ.get('DRY', '1') == '1'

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

SUBS = ['Event_baozi', 'Event_basketball', 'Event_bean', 'Event_boss_bean', 'Event_butter', 'Event_corn',
        'Event_jianci_bullet', 'Event_juanxincai', 'Event_melom', 'Event_star', 'Event_wintermelom']
TYPES = ['bulletparent', 'shootbulletparent', 'throwbulletparent'] + SUBS

plans = []
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s, enc, bom = read(p)
        if s is None:
            continue
        nl = '\r\n' if '\r\n' in s else '\n'
        L = s.split(nl)
        for i, l in enumerate(L):
            if 'GetComponent<' not in l:
                continue
            if not any(('GetComponent<' + t + '>') in l for t in TYPES):
                continue
            if 'instance_create' in l or 'Instantiate(' in l:
                continue  # 已经处理过
            m = re.match(r'\s*(?:var\s+)?([\w\.]+)\s*=', l)
            if not m:
                print('  !! 非赋值:', f, i + 1, l.strip()[:80])
                continue
            var = m.group(1)
            cre = len(re.match(r'[ \t]*', l).group(0))
            last = i
            k = i + 1
            while k < len(L):
                line = L[k]
                st = line.strip()
                ind = len(re.match(r'[ \t]*', line).group(0))
                if st.startswith('}') and ind <= cre:
                    break
                if ind == cre and re.match(r'\s*' + re.escape(var) + r'\s*\.', line):
                    last = k
                k += 1
            plans.append((p, i, var, last, L))

print('bulletmask 类创建点:', len(plans))
for p, i, var, last, L in plans:
    print('  %-30s get@%-4d var=%-12s insert-after=%-4d %s' % (os.path.basename(p), i + 1, var, last + 1, L[last].strip()[:70]))

if DRY:
    sys.exit(0)

by = {}
for p, i, var, last, L in plans:
    by.setdefault(p, []).append((last, var))
for p, items in by.items():
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    L = s.split(nl)
    for last, var in sorted(items, reverse=True):
        indent = re.match(r'[ \t]*', L[last]).group(0)
        L.insert(last + 1, indent + var + '.Start_Init();')
    write(p, nl.join(L), enc, bom)
print('inserted:', sum(len(v) for v in by.values()))

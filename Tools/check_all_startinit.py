import os, re

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass
    return None

def method_range(L, idx):
    sig = None
    for k in range(idx, -1, -1):
        if re.search(r'^\s{0,8}(?:private |public |protected |internal )?(?:static )?(?:override )?(?:void|IEnumerator|bool|int|float|\w+)\s+\w+\s*\(', L[k]) and ('{' in L[k] or (k + 1 < len(L) and L[k + 1].strip().startswith('{'))):
            sig = k
            break
    if sig is None:
        return None
    depth = 0
    started = False
    for k in range(sig, len(L)):
        depth += L[k].count('{') - L[k].count('}')
        if '{' in L[k]:
            started = True
        if started and depth == 0:
            return sig, k
    return None

issues = []
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s = read(p)
        if s is None:
            continue
        L = s.replace('\r\n', '\n').split('\n')
        for i, l in enumerate(L):
            m = re.search(r'\b(\w+)\.Start_Init\(\);', l)
            if not m:
                continue
            var = m.group(1)
            rng = method_range(L, i)
            if not rng:
                continue
            sig, end = rng
            later = [(k + 1, L[k].strip()[:80]) for k in range(i + 1, end) if re.search(r'\b' + re.escape(var) + r'\s*\.\w+\s*=(?!=)', L[k])]
            if later:
                issues.append((f, i + 1, var, later, sig + 1, end + 1))

print('Start_Init 之后仍有赋值的点:', len(issues))
for f, ln, var, later, a, b in issues:
    print('=' * 10, f, 'call@', ln, 'var', var, 'method', a, '-', b)
    for k, t in later[:6]:
        print('     %4d %s' % (k, t))

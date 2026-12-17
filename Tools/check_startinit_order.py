import os, re

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass
    return None

def find_method_end(L, start_idx):
    """从 start_idx 行开始，按大括号深度找到所在方法体的结束行（相对方法内）"""
    depth = 0
    started = False
    for k in range(start_idx, len(L)):
        depth += L[k].count('{') - L[k].count('}')
        if not started and '{' in L[k]:
            started = True
        if started and depth <= 0:
            return k
    return len(L) - 1

bad = []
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
            if var not in ('bullet', 'bulletmask'):
                continue
            # 看后面同一方法内是否还有该变量的赋值
            end = find_method_end(L, i)
            later = []
            for k in range(i + 1, end + 1):
                if re.search(r'\b' + re.escape(var) + r'\s*\.\w+\s*=(?!=)', L[k]):
                    later.append((k + 1, L[k].strip()[:90]))
            if later:
                bad.append((f, i + 1, var, later, end + 1))

print('可能插早了的:', len(bad))
for f, ln, var, later, end in bad:
    print('=' * 10, f, 'line', ln, 'var', var, '| method ends', end)
    for k, t in later[:8]:
        print('     %4d %s' % (k, t))

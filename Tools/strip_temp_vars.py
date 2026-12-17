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

def method_bounds(L, idx):
    sig = None
    for k in range(idx, -1, -1):
        if re.search(r'^\s{4}(?:private |public |protected )?(?:static )?(?:override )?\S+\s+\w+\s*\(', L[k]):
            sig = k
            break
    if sig is None:
        return idx, idx
    depth = 0
    started = False
    for k in range(sig, len(L)):
        depth += L[k].count('{') - L[k].count('}')
        if '{' in L[k]:
            started = True
        if started and depth == 0:
            return sig, k
    return sig, len(L) - 1

dropped = 0
kept = []
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s, enc, bom = read(p)
        if s is None or 'instance_create_t' not in s:
            continue
        nl = '\r\n' if '\r\n' in s else '\n'
        L = s.split(nl)
        changed = False
        for i in range(len(L) - 1, -1, -1):
            m = re.match(r'^(\s*)var\s+(\w+)\s*=\s*(global\.instance_create_t<.*)$', L[i])
            if not m:
                continue
            indent, name, rest = m.group(1), m.group(2), m.group(3)
            sig, end = method_bounds(L, i)
            # 在方法剩余部分查找该变量使用
            used = False
            for k in range(i + 1, end + 1):
                if re.search(r'(?<![\w\.])' + re.escape(name) + r'(?![\w])', L[k]):
                    used = True
                    break
            if used:
                kept.append((f, i + 1, name))
                continue
            L[i] = indent + rest
            dropped += 1
            changed = True
        if changed:
            out = nl.join(L)
            if out.count('{') != out.count('}'):
                print('!! brace', f, out.count('{'), out.count('}'))
                continue
            write(p, out, enc, bom)

print('删除 var 前缀:', dropped)
print('保留（后面还在用）:', len(kept))
for k in kept[:20]:
    print('   ', k)

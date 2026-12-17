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

TARGETS = [
    (r'Event_toulan.cs', 'bullet'),
    (r'Event_bingua.cs', 'bullet'),
    (r'Event_juanxincaitoushou.cs', 'bullet'),
    (r'Event_xigua.cs', 'bullet'),
    (r'Event_yumitoushou.cs', 'bullet'),
    (r'Event_xianrenzhang.cs', 'bulletmask'),
]

def find_file(name):
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if name in fs:
            return os.path.join(dp, name)
    return None

for fname, var in TARGETS:
    p = find_file(fname)
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    L = s.split(nl)
    # 1) 找到所有该变量的 Start_Init 行
    idxs = [i for i, l in enumerate(L) if re.match(r'\s*' + re.escape(var) + r'\.Start_Init\(\);\s*$', l)]
    if not idxs:
        print(fname, 'no call found'); continue
    # 2) 找所在方法的范围（从第一个 idx 向上找 void xxx( 行）
    first = idxs[0]
    sig = None
    for k in range(first, -1, -1):
        if re.search(r'^\s{4}(?:private |public |protected )?(?:void|IEnumerator)\s+\w+\s*\(', L[k]):
            sig = k
            break
    assert sig is not None, fname
    depth = 0
    end = None
    for k in range(sig, len(L)):
        depth += L[k].count('{') - L[k].count('}')
        if k > sig and depth == 0:
            end = k
            break
    assert end is not None, fname
    if DRY:
        print('%-30s var=%-10s call@%s  method %d-%d  -> insert before line %d' % (fname, var, [i + 1 for i in idxs], sig + 1, end + 1, end + 1))
        continue
    # 3) 删除旧插入行（从后往前）
    for i in sorted(idxs, reverse=True):
        del L[i]
        if i <= end:
            end -= 1
    # 4) 在方法结束前插入
    indent = '        '
    L.insert(end, indent + var + '.Start_Init();')
    write(p, nl.join(L), enc, bom)
    print('%-30s moved to end of method (line %d)' % (fname, end + 1))

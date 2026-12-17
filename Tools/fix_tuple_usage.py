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

def call_end(text, start):
    j = text.index('(', start)
    depth = 0
    k = j
    instr = False
    while k < len(text):
        ch = text[k]
        if instr:
            if ch == '\\':
                k += 2
                continue
            if ch == '"':
                instr = False
        else:
            if ch == '"':
                instr = True
            elif ch == '(':
                depth += 1
            elif ch == ')':
                depth -= 1
                if depth == 0:
                    return k + 1
        k += 1
    return -1

files = {}
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if f.endswith('.cs'):
            p = os.path.join(dp, f)
            r = read(p)
            if r[0] is not None:
                files[p] = r

changed = 0
for p, (s, enc, bom) in files.items():
    if 'instance_create<' not in s:
        continue
    orig = s

    # D: 重复 return_t
    s = s.replace('.return_t.return_t', '.return_t')

    # A: var (X, _) = call(...) .GetComponent<Y>()  ->  var X = call(...).return_obj.GetComponent<Y>()
    while True:
        m = re.search(r'var\s*\(\s*(\w+)\s*,\s*_\s*\)\s*=\s*(global\.instance_create<[^;]*?\))', s)
        if not m:
            break
        end = call_end(s[m.start() + m.group(0).index('(') - len('global.instance_create<'), m.start())
        # 重新定位 call 起点
        cstart = s.index('global.instance_create<', m.start())
        cend = call_end(s, cstart)
        tail = s[cend:]
        mt = re.match(r'\.GetComponent<', tail)
        if not mt:
            break
        # 找到 GetComponent 完整调用结束
        gstart = cend
        gend = call_end(s, gstart)
        new = 'var ' + m.group(1) + ' = ' + s[cstart:gstart] + '.return_obj' + s[gstart:gend]
        s = s[:m.start()] + new + s[gend:]

    # C: 数组/下标赋值缺 return_t
    def fix_indexer(mm):
        cstart = mm.start() + mm.group(0).index('global.instance_create<')
        cend = call_end(s, cstart)
        seg = s[cstart:cend]
        after = s[cend:]
        if after.startswith('.return_'):
            return mm.group(0)
        return mm.group(0)[:mm.group(0).index('global.instance_create<')] + seg + '.return_t' + s[cend:cend]
    # 简单实现：找到 "xxx[...] = global.instance_create<...>(" 的行，在调用后补 .return_t
    def patch_indexer(text):
        out = []
        i = 0
        for m in re.finditer(r'(\w+\[[^\]]+\]\s*=\s*)(global\.instance_create<)', text):
            pass
        return text

    if s != orig:
        if s.count('{') != s.count('}'):
            print('!! brace', os.path.basename(p))
            continue
        write(p, s, enc, bom)
        changed += 1
print('files changed', changed)

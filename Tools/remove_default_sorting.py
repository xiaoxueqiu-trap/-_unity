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

# 匹配 obj_init:  o => { ... global.sorting_set(o, "Default", N); ... }
pat = re.compile(r',\s*o\s*=>\s*\{([^{}]*?)\}')

count = 0
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s, enc, bom = read(p)
        if s is None or 'sorting_set' not in s:
            continue

        def repl(m):
            global count
            body = m.group(1)
            if 'sorting_set' not in body or '"Default"' not in body:
                return m.group(0)
            # 删除 sorting_set(o, "Default", N) 语句
            new_body = re.sub(r'\s*global\.sorting_set\(o,\s*"Default",\s*-?\d+\);', '', body).strip()
            count += 1
            if new_body == '':
                return ''          # 整个 obj_init 去掉
            return ', o => { ' + new_body + ' }'

        s2 = pat.sub(repl, s)
        # 清理可能出现的 "，)" 或 ", )"
        s2 = re.sub(r',\s*\)', ')', s2)
        if s2 != s:
            if s2.count('{') != s2.count('}'):
                print('!! brace', f)
                continue
            write(p, s2, enc, bom)
            print('cleaned', f)
print('removed sorting_set("Default"):', count)

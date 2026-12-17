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

def method_end(L, i):
    for k in range(i, len(L)):
        if L[k].rstrip() == '    }':
            return k
    return len(L) - 1

count = 0
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s, enc, bom = read(p)
        if s is None or 'instance_create_t<' not in s:
            continue
        nl = '\r\n' if '\r\n' in s else '\n'
        L = s.split(nl)
        changed = False
        i = 0
        while i < len(L):
            if 'var bulletmask = global.instance_create_t<' not in L[i]:
                i += 1
                continue
            indent = re.match(r'[ \t]*', L[i]).group(0)
            # 找 }); 结束
            close = None
            for k in range(i, len(L)):
                if L[k].strip() == '});':
                    close = k
                    break
            if close is None:
                i += 1
                continue
            end = method_end(L, close)
            rest = L[close + 1:end]
            new_rest = []
            for l in rest:
                st = l.strip()
                if st == 'bulletmask.Start_Init();':
                    changed = True
                    continue
                if st == '':
                    new_rest.append('')
                    continue
                l2 = re.sub(r'\bbulletmask\.', 'item.', l)
                l2 = re.sub(r'(?<![\w\.])bullet\.', 'item.', l2)
                new_rest.append('    ' + l2)
            if new_rest:
                L[close:end] = new_rest
                changed = True
            i = close + 1
        if changed:
            out = nl.join(L)
            if out.count('{') != out.count('}'):
                print('!! brace', f, out.count('{'), out.count('}'))
                continue
            write(p, out, enc, bom)
            count += 1
            print('fixed', f)
print('files fixed:', count)

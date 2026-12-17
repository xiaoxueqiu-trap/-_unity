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

fixed = 0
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
            if 'global.instance_create_t<' not in L[i]:
                i += 1
                continue
            indent = re.match(r'[ \t]*', L[i]).group(0)
            close = None
            for k in range(i, len(L)):
                if L[k].strip() == '});':
                    close = k
                    break
            if close is None:
                i += 1
                continue
            # 方法结束
            end = None
            for k in range(close + 1, len(L)):
                if L[k].rstrip() == '    }':
                    end = k
                    break
            if end is None:
                i += 1
                continue
            tail = L[close + 1:end]
            if not tail or not any('item.' in x for x in tail):
                i += 1
                continue
            # 尾部移动到 }); 之前，整体 +4 缩进
            moved = []
            for l in tail:
                if l.strip() == '':
                    moved.append('')
                else:
                    moved.append('    ' + l)
            L[close + 1:end] = []
            L[close:close] = moved
            changed = True
            fixed += 1
            i = close + len(moved) + 1
        if changed:
            out = nl.join(L)
            if out.count('{') != out.count('}'):
                print('!! brace', f, out.count('{'), out.count('}'))
                continue
            write(p, out, enc, bom)
            print('fixed', f)
print('fixed count', fixed)

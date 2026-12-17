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

GO_ONLY = ('SetActive(', '.layer', '.name', 'AddComponent', 'SetParent(')

converted = 0
skipped = []
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s, enc, bom = read(p)
        if s is None or 'global.instance_create(' not in s:
            continue
        nl = '\r\n' if '\r\n' in s else '\n'
        L = s.split(nl)
        changed = False
        i = 0
        while i < len(L):
            m = re.match(r'^(\s*)(var\s+)?(\w+)\s*=\s*global\.instance_create\((.*)\);\s*$', L[i])
            if not m:
                i += 1
                continue
            indent, varkw, var, args = m.group(1), m.group(2) or '', m.group(3), m.group(4)
            if varkw == '':
                i += 1
                continue
            # 找 GetComponent 行
            gidx = None
            typ = None
            for k in range(i + 1, min(len(L), i + 20)):
                gm = re.search(r'^\s*' + re.escape(var) + r'\.(?:transform\.)?GetComponent<([\w\.]+)>\(\);\s*$', L[k])
                if gm:
                    gidx, typ = k, gm.group(1)
                    break
                # 出现其它使用先跳过
                if re.search(r'(?<![\w\.])' + re.escape(var) + r'(?![\w])', L[k]):
                    break
            if gidx is None:
                i += 1
                continue
            # 收集 GetComponent 之后同缩进的赋值
            assigns = []
            k = gidx + 1
            while k < len(L):
                ln = L[k]
                if re.match(r'^' + re.escape(indent) + re.escape(var) + r'\.\w+\s*=(?!=).*;\s*$', ln):
                    assigns.append(k); k += 1
                    continue
                if re.match(r'^' + re.escape(indent) + re.escape(var) + r'\.Start_Init\(\);\s*$', ln):
                    k += 1
                    continue
                if ln.strip() == '':
                    k += 1
                    continue
                break
            body = [indent + '    item' + L[x][len(indent) + len(var):] for x in assigns]
            new = [indent + 'var ' + var + ' = global.instance_create_t<' + typ + '>(' + args + ', item =>',
                   indent + '{'] + body + [indent + '});']
            for x in sorted(assigns, reverse=True):
                del L[x]
            L[i:gidx + 1] = new
            changed = True
            converted += 1
            i += len(new)
        if changed:
            out = nl.join(L)
            if out.count('{') != out.count('}'):
                print('!! brace', f)
                continue
            write(p, out, enc, bom)
            print('converted', f)

print('total converted files:', converted)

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

TYPES = ['throwbulletparent', 'shootbulletparent', 'bulletparent',
         'Event_bean', 'Event_star', 'Event_corn', 'Event_baozi', 'Event_basketball',
         'Event_boss_bean', 'Event_butter', 'Event_jianci_bullet', 'Event_juanxincai',
         'Event_melom', 'Event_wintermelom']

def method_end(L, i):
    # 向上找方法签名
    sig = None
    for k in range(i, -1, -1):
        if re.search(r'^\s{4}(?:private |public |protected )?(?:static )?(?:override )?(?:void|\w+)\s+\w+\s*\(', L[k]) and ('{' in L[k] or (k + 1 < len(L) and L[k + 1].strip() == '{')):
            sig = k
            break
    if sig is None:
        return len(L) - 1
    depth = 0
    started = False
    for k in range(sig, len(L)):
        depth += L[k].count('{') - L[k].count('}')
        if '{' in L[k]:
            started = True
        if started and depth == 0:
            return k
    return len(L) - 1

total = 0
report = []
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
        changed = False
        i = len(L) - 1
        while i >= 0:
            m = re.match(r'^(\s*)var\s+(\w+)\s*=\s*global\.instance_create\((.*)\)\.GetComponent<([\w\.]+)>\(\);\s*$', L[i])
            if not m:
                i -= 1
                continue
            indent, var, args, typ = m.group(1), m.group(2), m.group(3), m.group(4)
            if typ.split('.')[-1] not in TYPES:
                i -= 1
                continue
            end = method_end(L, i)
            assigns = [k for k in range(i + 1, end + 1)
                       if re.match(r'^' + re.escape(indent) + re.escape(var) + r'\.\w+\s*=(?!=).*;\s*$', L[k])]
            if not assigns:
                i -= 1
                continue
            body = [indent + '    item' + L[k][len(indent) + len(var):] for k in assigns]
            for k in sorted(assigns, reverse=True):
                del L[k]
            # 删除手动 Start_Init
            for k in range(i + 1, min(len(L), end + 1)):
                if re.match(r'^\s*' + re.escape(var) + r'\.Start_Init\(\);\s*$', L[k]):
                    del L[k]
                    end -= 1
                    break
            insert_at = i + 1
            L.insert(insert_at, indent + '});')
            for b in reversed(body):
                L.insert(insert_at, b)
            L[i] = (indent + 'var ' + var + ' = global.instance_create_t<' + typ + '>(' + args + ', item =>' + nl +
                    indent + '{')
            changed = True
            total += 1
            report.append((f, i + 1, len(assigns)))
            i -= 1
        if changed and not DRY:
            write(p, nl.join(L), enc, bom)

print('转换点:', total)
for r in report:
    print('   %-34s line %-4d assigns=%d' % r)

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

total = 0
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
        for i in range(len(L) - 1, -1, -1):
            line = L[i]
            m = re.match(r'^(\s*)var\s+(\w+)\s*=\s*global\.instance_create\((.*)\)\.GetComponent<([\w\.]+)>\(\);\s*$', line)
            if not m:
                continue
            indent, var, args, typ = m.group(1), m.group(2), m.group(3), m.group(4)
            if typ.split('.')[-1] not in TYPES:
                continue
            # 同缩进的赋值行
            assigns = []
            for k in range(i + 1, len(L)):
                ln = L[k]
                if re.match(r'^' + re.escape(indent) + r'\S', ln) is None and ln.strip() == '':
                    continue
                if re.match(r'^' + re.escape(indent) + re.escape(var) + r'\.\w+\s*=(?!=).*;\s*$', ln):
                    assigns.append(k)
                    continue
                # 遇到同缩进的其他语句就停止收集（只收连续的）
                if re.match(r'^' + re.escape(indent) + r'\S', ln):
                    break
            if not assigns:
                continue
            new_line = (indent + 'var ' + var + ' = global.instance_create_t<' + typ + '>(' + args + ', item =>' + nl +
                        indent + '{')
            body = [indent + '    item' + L[k][len(indent) + len(var):] for k in assigns]
            close = indent + '});'
            # 替换：删掉赋值行，插入 lambda
            for k in reversed(assigns):
                del L[k]
            L.insert(i + 1, close)
            for b in reversed(body):
                L.insert(i + 1, b)
            L[i] = new_line
            # 删除同方法内该变量的手动 Start_Init
            for k in range(i, min(len(L), i + 200)):
                if re.match(r'^\s*' + re.escape(var) + r'\.Start_Init\(\);\s*$', L[k]):
                    del L[k]
                    break
            changed = True
            total += 1
        if changed and not DRY:
            write(p, nl.join(L), enc, bom)

print('转换的子弹创建点:', total)

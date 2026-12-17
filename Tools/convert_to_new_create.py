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

# ---- 收集类 -> 是否自己设置 sorting ----
files = {}
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if f.endswith('.cs'):
            p = os.path.join(dp, f)
            s = read(p)[0]
            if s is not None:
                files[f[:-3]] = (p, s)

def class_sets_sorting(cls, depth=0):
    if depth > 8 or cls not in files:
        return False
    s = files[cls][1]
    if 'sortingLayerName' in s or 'sortingOrder' in s:
        return True
    m = re.search(r'\bclass\s+' + cls + r'\s*:\s*([\w\.]+)', s)
    if not m:
        return False
    return class_sets_sorting(m.group(1), depth + 1)

# ---- 解析调用 ----
def find_calls(text):
    res = []
    idx = 0
    key = 'global.instance_create_t<'
    while True:
        i = text.find(key, idx)
        if i < 0:
            break
        j = text.index('(', i)
        # 找匹配右括号
        depth = 0
        k = j
        while k < len(text):
            ch = text[k]
            if ch == '(':
                depth += 1
            elif ch == ')':
                depth -= 1
                if depth == 0:
                    break
            elif ch == '"':
                k += 1
                while k < len(text) and text[k] != '"':
                    if text[k] == '\\':
                        k += 1
                    k += 1
            k += 1
        res.append((i, k + 1, text[i + len(key):text.index('>', i)], text[j + 1:k]))
        idx = k + 1
    return res

def split_args(a):
    out = []
    depth = 0
    cur = ''
    instr = False
    i = 0
    while i < len(a):
        ch = a[i]
        if instr:
            cur += ch
            if ch == '\\':
                cur += a[i + 1]
                i += 2
                continue
            if ch == '"':
                instr = False
            i += 1
            continue
        if ch == '"':
            instr = True
            cur += ch
        elif ch in '([{':
            depth += 1
            cur += ch
        elif ch in ')]}':
            depth -= 1
            cur += ch
        elif ch == ',' and depth == 0:
            out.append(cur.strip())
            cur = ''
        else:
            cur += ch
        i += 1
    if cur.strip():
        out.append(cur.strip())
    return out

def is_lambda(x):
    return '=>' in x

def transform(text, stats):
    calls = find_calls(text)
    for (start, end, typ, argstr) in reversed(calls):
        args = split_args(argstr)
        if len(args) < 5:
            stats['skip_short'] += 1
            continue
        if typ == 'UnitScript':
            stats['skip_unitscript'] += 1
            continue
        prefab, pos, rot, layer, depth = args[0], args[1], args[2], args[3], args[4]
        rest = args[5:]

        t_init = None
        parent = None
        ok = True
        for r in rest:
            if is_lambda(r):
                if t_init is None:
                    t_init = r
                else:
                    ok = False
            elif r == 'null':
                if t_init is None:
                    t_init = 'null'
                else:
                    ok = False
            elif re.match(r'^[\w\.\[\]\(\)"\']+$', r) or r.endswith('transform') or r.endswith(')'):
                if parent is None:
                    parent = r
                else:
                    ok = False
            else:
                ok = False
        if not ok:
            stats['skip_complex'] += 1
            continue

        need_sort = not class_sets_sorting(typ)
        obj_parts = []
        if parent is not None:
            obj_parts.append('o.transform.SetParent(' + parent + ')')
        if need_sort:
            obj_parts.append('global.sorting_set(o, ' + layer + ', ' + depth + ')')

        new_args = [prefab, pos, rot]
        if t_init is not None:
            new_args.append(t_init)
        if obj_parts:
            new_args.append('o => { ' + '; '.join(obj_parts) + '; }')

        call = 'global.instance_create<' + typ + '>(' + ', '.join(new_args) + ')'

        # 返回值处理：前面的 "var x = " / "x = "
        pre = text[:start]
        m = re.search(r'var\s+(\w+)\s*=\s*$', pre)
        m2 = re.search(r'([A-Za-z_]\w*)\s*=\s*$', pre)
        if m:
            call = 'var (' + m.group(1) + ', _) = ' + call
            pre = pre[:m.start()]
        elif m2 and not pre.rstrip().endswith('=='):
            call = m2.group(1) + ' = ' + call + '.return_t'
            pre = pre[:m2.start()]
        # 直接链式 .GetComponent / .transform
        tail = text[end:]
        if re.match(r'\.(GetComponent|transform|gameObject)', tail):
            call = call + '.return_t'
        text = pre + call + tail
        stats['done'] += 1
    return text

stats = {'done': 0, 'skip_short': 0, 'skip_unitscript': 0, 'skip_complex': 0}
changed = 0
for cls, (p, s) in files.items():
    if 'global.instance_create_t<' not in s:
        continue
    t = transform(s, stats)
    if t != s:
        if t.count('{') != t.count('}'):
            print('!! brace', cls)
            continue
        write(p, t, *read(p)[1:])
        changed += 1
print('stats', stats)
print('files changed', changed)

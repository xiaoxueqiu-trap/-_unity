import os, re

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass
    return None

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
            if ch == '\\' and i + 1 < len(a):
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

def call_span(text, start):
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
                    return j, k + 1
        k += 1
    return -1, -1

def tail(x):
    return x.split('.')[-1].strip()

OLD = r'Tools\BeforeUnifyCreate'
old_map = {}
for f in os.listdir(OLD):
    if not f.endswith('.cs'):
        continue
    s = read(os.path.join(OLD, f))
    if s is None:
        continue
    t = s.replace('\r\n', '\n').replace('\r', '\n')
    lst = []
    pos_i = 0
    while True:
        i = t.find('global.instance_create(', pos_i)
        if i < 0:
            break
        a, b = call_span(t, i)
        args = split_args(t[a + 1:b - 1])
        pos_i = b
        if len(args) >= 5:
            lst.append((args[0], args[1], args[3], args[4]))
    old_map[f] = lst

rows = []
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        s = read(os.path.join(dp, f))
        if s is None or 'global.instance_create<' not in s:
            continue
        olds = old_map.get(f, [])
        t = s.replace('\r\n', '\n').replace('\r', '\n')
        pos_i = 0
        used = [False] * len(olds)
        while True:
            i = t.find('global.instance_create<', pos_i)
            if i < 0:
                break
            a, b = call_span(t, i)
            pos_i = b
            call = t[i:b]
            args = split_args(call[call.index('(') + 1:-1])
            if len(args) < 3:
                continue
            if 'sorting_set' in call:
                continue
            prefab, posx = args[0].strip(), args[1].strip()
            # 老调用匹配（尾名 + 位置）
            idx = -1
            for k, (op, opp, ol, od) in enumerate(olds):
                if used[k]:
                    continue
                if tail(op) == tail(prefab) and opp == posx:
                    idx = k
                    break
            if idx < 0:
                for k, (op, opp, ol, od) in enumerate(olds):
                    if used[k]:
                        continue
                    if tail(op) == tail(prefab):
                        idx = k
                        break
            if idx < 0:
                rows.append((f, prefab, 'no-old'))
                continue
            used[idx] = True
            rows.append((f, prefab, 'MATCH:' + olds[idx][2] + ',' + olds[idx][3]))

from collections import Counter
print(Counter(r[2].split(':')[0] for r in rows))
print()
for r in rows:
    if r[2].startswith('MATCH'):
        print('%-28s %-40s %s' % (r[0], r[1], r[2]))
print()
print('--- 没有老调用对照的 ---')
for r in rows:
    if r[2] == 'no-old':
        print('%-28s %s' % (r[0], r[1]))

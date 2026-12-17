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

SORT = 'global.sorting_set(o, "layer_fight_line_bullet_" + grass_script.scr_grass_reversal(0, o.transform.position.y).y, 0)'

# 特效类 prefab 关键词（只给这些加默认排序）
EFFECT_KEYS = ['obj_partical', 'obj_dirt', 'obj_water', 'obj_ice_break', 'obj_bullet_effect',
               'obj_ice_part', 'obj_meihuopart', 'obj_imitate_part', 'obj_melom_part', 'obj_texiao',
               'obj_bengji', 'obj_spark_obj', 'obj_danken', 'obj_shuizhu', 'obj_dirt_rise',
               'obj_boss10guang', 'obj_fire', 'obj_huomiao', 'obj_smoke', 'obj_ice_break']

def is_effect(prefab):
    return any(k in prefab for k in EFFECT_KEYS)

total = 0
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s, enc, bom = read(p)
        if s is None or 'instance_create<' not in s:
            continue
        crlf = '\r\n' in s
        t = s.replace('\r\n', '\n').replace('\r', '\n')
        new = t
        off = 0
        pos = 0
        changed = 0
        while True:
            i = t.find('global.instance_create<', pos)
            if i < 0:
                break
            end = call_end(t, i)
            call = t[i:end]
            pos = end
            inner = call[call.index('(') + 1:-1]
            m = re.match(r'\s*([^,]+),', inner)
            if not m:
                continue
            prefab = m.group(1).strip()
            if not is_effect(prefab):
                continue
            if 'sorting_set' in call:
                continue
            args = []
            depth = 0
            cur = ''
            instr = False
            for ch in inner:
                if instr:
                    cur += ch
                    if ch == '"':
                        instr = False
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
                    args.append(cur)
                    cur = ''
                else:
                    cur += ch
            if cur.strip():
                args.append(cur)
            args = [a.strip() for a in args]
            merged = False
            for idx in range(3, len(args)):
                if args[idx].startswith('o =>'):
                    body = args[idx][args[idx].index('=>') + 2:].strip()
                    if body.startswith('{'):
                        body = body[1:]
                        if body.rstrip().endswith('}'):
                            body = body.rstrip()[:-1]
                        body = body.strip()
                    args[idx] = 'o => { ' + (body + '; ' if body else '') + SORT + '; }'
                    merged = True
                    break
            if not merged:
                if len(args) >= 4:
                    args.append('o => { ' + SORT + '; }')
                else:
                    continue
            head = 'global.instance_create<' + call[call.index('<') + 1:call.index('>')] + '>'
            newcall = head + '(' + ', '.join(args) + ')'
            new = new[:i + off] + newcall + new[end + off:]
            off += len(newcall) - len(call)
            changed += 1
            total += 1
        if changed:
            if new.count('{') != new.count('}'):
                print('!! brace', f)
                continue
            write(p, new.replace('\n', '\r\n') if crlf else new, enc, bom)
            print('patched', f, changed)
print('total', total)

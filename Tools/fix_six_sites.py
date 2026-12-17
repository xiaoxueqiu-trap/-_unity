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

def find(n):
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if n in fs:
            return os.path.join(dp, n)
    return None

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

# 1) var (X, _) = ...instance_create<...>(...)  +  .GetComponent<Y>()  ->  var X = ....return_obj.GetComponent<Y>()
for fname in ['Event_boss5.cs', 'Event_terrain.cs', 'Event_boss8.cs', 'Event_conveyorbelt.cs']:
    p = find(fname)
    s, enc, bom = read(p)
    m = re.search(r'var\s*\(\s*(\w+)\s*,\s*_\s*\)\s*=\s*global\.instance_create<', s)
    if not m:
        print('no pattern', fname)
        continue
    cstart = s.index('global.instance_create<', m.start())
    cend = call_end(s, cstart)
    tail = s[cend:]
    mt = re.match(r'\s*\.GetComponent<', tail)
    if not mt:
        print('no getcomponent', fname)
        continue
    gstart = cend + mt.end() - len('.GetComponent<')
    gend = call_end(s, gstart)
    new = 'var ' + m.group(1) + ' = ' + s[cstart:gstart] + '.return_obj' + s[gstart:gend]
    s = s[:m.start()] + new + s[gend:]
    assert s.count('{') == s.count('}')
    write(p, s, enc, bom)
    print('fixed', fname)

# 2) Event_boss4: pressmoons[i] = instance_create<...>(...);  -> 加 .return_t
p = find('Event_boss4.cs')
s, enc, bom = read(p)
key = 'pressmoons[i] = global.instance_create<Event_boss4pressmoon>('
i = s.index(key)
cstart = s.index('global.instance_create<', i)
cend = call_end(s, cstart)
s = s[:cend] + '.return_t' + s[cend:]
assert s.count('{') == s.count('}')
write(p, s, enc, bom)
print('fixed Event_boss4')

# 3) Event_seedchooser_Background: 重复 return_t
p = find('Event_seedchooser_Background.cs')
s, enc, bom = read(p)
s2 = s.replace('.return_t.return_t', '.return_t')
if s2 != s:
    write(p, s2, enc, bom)
    print('fixed seedchooser')
else:
    print('seedchooser: no dup')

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

n = 0
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s, enc, bom = read(p)
        if s is None or 'instance_create<' not in s or 'item => { }' not in s:
            continue
        new = s
        off = 0
        pos = 0
        while True:
            i = s.find('global.instance_create<', pos)
            if i < 0:
                break
            end = call_end(s, i)
            call = s[i:end]
            pos = end
            if ', item => { }' not in call:
                continue
            newcall = call.replace(', item => { }', ', null')
            new = new[:i + off] + newcall + new[end + off:]
            off += len(newcall) - len(call)
            n += 1
        if new != s:
            if new.count('{') != new.count('}'):
                print('!! brace', f)
                continue
            write(p, new, enc, bom)
print('replaced item=>{} :', n)

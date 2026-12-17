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

ROOT = r'Assets\Resources'
files = {}
for dp, dn, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith('.cs'):
            p = os.path.join(dp, f)
            s = read(p)[0]
            if s is not None:
                files[f[:-3]] = (p, s)

bases = {}
for cls, (p, s) in files.items():
    for m in re.finditer(r'\bclass\s+(\w+)\s*:\s*([\w\.]+)', s):
        bases[m.group(1)] = m.group(2)

def is_unit_cls(cls, d=0):
    if d > 10 or cls not in bases:
        return False
    b = bases[cls]
    if b == 'UnitScript':
        return True
    if b in ('MonoBehaviour', 'ScriptableObject'):
        return False
    return is_unit_cls(b, d + 1)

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

changed = 0
unresolved = []
for cls, (p, s) in files.items():
    if 'instance_create<UnitScript>' not in s:
        continue
    new = s
    off = 0
    pos = 0
    while True:
        i = s.find('global.instance_create<UnitScript>(', pos)
        if i < 0:
            break
        end = call_end(s, i)
        call = s[i:end]
        pos = end
        # 变量名
        pre = s[:i]
        m = re.search(r'(?:var\s*\(\s*(\w+)|var\s+(\w+)|(\w+))\s*=\s*$', pre)
        var = None
        if m:
            var = m.group(1) or m.group(2) or m.group(3)
        target = None
        if var:
            win = s[end:end + 600]
            mm = re.search(r'\b' + re.escape(var) + r'\.GetComponent<(\w+)>\(\)', win)
            if mm and is_unit_cls(mm.group(1)):
                target = mm.group(1)
        if not target:
            unresolved.append((cls, i))
            continue
        newcall = call.replace('instance_create<UnitScript>', 'instance_create<' + target + '>', 1)
        new = new[:i + off] + newcall + new[end + off:]
        off += len(newcall) - len(call)
    if new != s:
        if new.count('{') != new.count('}'):
            print('!! brace', cls)
            continue
        write(p, new, *read(p)[1:])
        changed += 1

print('files changed', changed)
print('无法推断 T 的调用:', len(unresolved))
for cls, i in unresolved[:15]:
    print('   ', cls)

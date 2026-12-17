import os, re, sys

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

def find(name):
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if name in fs:
            return os.path.join(dp, name)
    return None

def fix(name, typ):
    p = find(name)
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    L = s.split(nl)
    start = None
    for i, l in enumerate(L):
        if 'global.instance_create_t<' + typ + '>' in l:
            start = i
            break
    if start is None:
        print(name, 'no creation_t line'); return
    assert L[start].rstrip().endswith('item =>'), L[start][:80]
    # 找 lambda 结束 "});"
    close = None
    for k in range(start, len(L)):
        if L[k].strip() == '});':
            close = k
            break
    # 找方法结束
    end = None
    for k in range(close, len(L)):
        if L[k].rstrip() == '    }':
            end = k
            break
    rest = L[close + 1:end]
    if not rest or all(x.strip() == '' for x in rest):
        print(name, 'nothing to move'); return
    var = re.search(r'var\s+(\w+)\s*=', L[start])
    var = var.group(1) if var else None
    new_rest = []
    for l in rest:
        if l.strip() == '':
            new_rest.append('')
            continue
        l2 = re.sub(r'\b' + re.escape(var) + r'\.', 'item.', l) if var else l
        new_rest.append('    ' + l2)
    # 删除外层 var 声明 -> 纯语句
    if var:
        L[start] = L[start].replace('var ' + var + ' = global.instance_create_t<', 'global.instance_create_t<', 1)
    L[start + 1:end] = [L[start + 1]] + L[start + 2:close + 1] + new_rest
    out = nl.join(L)
    assert out.count('{') == out.count('}'), (name, out.count('{'), out.count('}'))
    write(p, out, enc, bom)
    print(name, 'ok | moved', len(rest), 'lines into lambda')
    for i in range(start, min(len(L), start + 6)):
        print('   ', L[i][:120])

fix('Event_toulan.cs', 'Event_basketball')
fix('Event_xigua.cs', 'Event_melom')
fix('Event_juanxincaitoushou.cs', 'Event_juanxincai')

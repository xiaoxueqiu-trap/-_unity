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

def convert(name):
    p = None
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if name in fs:
            p = os.path.join(dp, name)
            break
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    L = s.split(nl)

    start = None
    for i, l in enumerate(L):
        if 'var c = global.instance_create(obj_cardchoose' in l:
            start = i
            break
    assert start is not None, name
    # 找到 c.Start_Init(); 行
    end = None
    for k in range(start, len(L)):
        if L[k].strip() == 'c.Start_Init();':
            end = k
            break
    assert end is not None, name

    indent = re.match(r'[ \t]*', L[start]).group(0)
    head_line = L[start]
    m = re.match(r'^(\s*)var\s+c\s*=\s*global\.instance_create\((.*)\)\.GetComponent<([\w\.]+)>\(\);\s*$', head_line)
    assert m, head_line[:80]
    args, typ = m.group(2), m.group(3)

    body = []
    for k in range(start + 1, end):
        l = L[k]
        if l.strip() == '':
            body.append('')
            continue
        # 行首 c. -> item.
        l2 = re.sub(r'^(\s*)c\.', r'\1item.', l)
        body.append('    ' + l2)

    new = [indent + 'global.instance_create_t<' + typ + '>(' + args + ', item =>',
           indent + '{']
    # 去掉 body 开头/结尾空行
    while body and body[0] == '':
        body.pop(0)
    while body and body[-1] == '':
        body.pop()
    new += body
    new.append(indent + '});')

    L[start:end + 1] = new
    out = nl.join(L)
    assert out.count('{') == out.count('}'), (name, out.count('{'), out.count('}'))
    write(p, out, enc, bom)
    print('converted', name)
    for i in range(start, min(len(L), start + 45)):
        print('%4d %s' % (i + 1, L[i][:140]))

convert('Event_card.cs')
convert('Event_zombie_card.cs')

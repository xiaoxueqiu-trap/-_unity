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

def process(name, play_text, scale_text=None):
    p = find(name)
    s, enc, bom = read(p)
    crlf = '\r\n' in s
    t = s.replace('\r\n', '\n').replace('\r', '\n')
    L = t.split('\n')
    changed = False
    i = 0
    while i < len(L):
        l = L[i]
        m = re.search(r'var\s*\(\s*part\s*,\s*_\s*\)\s*=\s*global\.instance_create<Event_partical>\((.*)\);\s*$', l)
        if not m:
            i += 1
            continue
        args = m.group(1)
        # 找到其中的 obj_init： ", null, o => {" ... "}" 或 ", o => {...}"
        mi = re.search(r',\s*(null)?\s*,?\s*o\s*=>\s*\{(.*)\}\s*$', args)
        if not mi:
            i += 1
            continue
        obj_body = mi.group(2).strip()
        head = args[:mi.start()]
        parts = [x.strip() for x in re.split(r',\s*(?![^()]*\))', obj_body)]
        # 去掉空的
        parts = [x for x in parts if x]
        if scale_text:
            parts.append('o.transform.localScale = ' + scale_text)
        indent = re.match(r'[ \t]*', l).group(0)
        new_call = (indent + 'global.instance_create<Event_partical>(' + head + ', item => { item.Play("' + play_text + '"); }, o => { ' + '; '.join(parts) + '; });')
        L[i] = new_call
        # 删除后续 part. 与 if(part != null)
        j = i + 1
        while j < len(L):
            st = L[j].strip()
            if st.startswith('part.') and 'Start_Init' not in st:
                del L[j]
                continue
            if st.startswith('if (part != null)'):
                del L[j]
                continue
            # if 的下一行是 part.Play
            if L[j].startswith('            part.Play(') or L[j].strip().startswith('part.Play('):
                del L[j]
                continue
            break
        changed = True
        i += 1
    if not changed:
        print('skip', name)
        return
    t = '\n'.join(L)
    assert t.count('{') == t.count('}'), (name, t.count('{'), t.count('}'))
    write(p, t.replace('\n', '\r\n') if crlf else t, enc, bom)
    print('patched', name)

process('Event_boss4qufang.cs', '水柱', 'Vector3.one * 1.5f')
process('Event_boss4qufangfire.cs', '水柱', 'Vector3.one * 1.5f')
process('Event_boss7_1zidan.cs', '击中')
process('Event_boss7_3bullet.cs', '击中扩散')
process('Event_terrain.cs', '水花', 'Vector3.one * 0.6f')

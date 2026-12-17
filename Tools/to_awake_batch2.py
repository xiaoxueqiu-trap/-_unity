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
        if n + '.cs' in fs:
            return os.path.join(dp, n + '.cs')
    return None

def method_span(s, sig_re):
    m = re.search(sig_re, s)
    if not m:
        return None
    j = s.index('{', m.start())
    depth = 0
    for k in range(j, len(s)):
        if s[k] == '{':
            depth += 1
        elif s[k] == '}':
            depth -= 1
            if depth == 0:
                return m.start(), k + 1, s[j + 1:k]
    return None

def convert(n):
    p = find(n)
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    st = method_span(s, r'[ \t]*void Start\(\)[ \t]*\r?\n[ \t]*\{')
    assert st, n + ' no start'
    a, b, body = st
    aw = method_span(s, r'[ \t]*(?:private |protected |public )?(?:override )?void Awake\(\)[ \t]*\r?\n[ \t]*\{')
    if aw:
        # 追加到 Awake 末尾
        aa, ab, abody = aw
        lines = [('        ' + l.strip()) for l in body.rstrip().split('\n') if l.strip()]
        new_body = abody.rstrip('\r\n') + nl + nl.join(lines) + nl + '    '
        s2 = s[:aa] + s[aa:ab].replace(abody, new_body, 1) + s[ab:]
        s2 = s2[:a] + s2[b:]
    else:
        s2 = s[:a] + '    private void Awake()' + s[b:]
    assert s2.count('{') == s2.count('}'), n
    write(p, s2, enc, bom)
    print(n, '-> Awake')

for n in ['Event_imitate_card', 'Event_imitate_zombie_card', 'Event_ladder', 'Event_wuwanglight']:
    convert(n)

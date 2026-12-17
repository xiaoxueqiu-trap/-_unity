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

def find(name):
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if name + '.cs' in fs:
            return os.path.join(dp, name + '.cs')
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

def merge(name):
    p = find(name)
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'

    span = method_span(s, r'[ \t]*public void Event_Init_Set\(\)[ \t]*\r?\n[ \t]*\{')
    if span:
        a, b, body = span
        body = re.sub(r'^\s*if \(is_inited\)\s*\r?\n\s*return;\s*\r?\n\s*is_inited = true;\s*\r?\n', '', body, count=1)
        s = s[:a] + s[b:]
        # 删除 Start 包装
        st = method_span(s, r'[ \t]*void Start\(\)[ \t]*\r?\n[ \t]*\{')
        assert st, name + ' start'
        s = s[:st[0]] + s[st[1]:]
        s = re.sub(r'[ \t]*private bool is_inited;\r?\n(\r?\n)?', '', s, count=1)
        s = re.sub(r'[ \t]*//创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）\r?\n', '', s)
    else:
        st = method_span(s, r'[ \t]*void Start\(\)[ \t]*\r?\n[ \t]*\{')
        assert st, name + ' no init/start'
        a, b, body = st
        s = s[:a] + s[b:]

    # 追加到 Awake 末尾
    aw = method_span(s, r'[ \t]*(?:private |protected |public )?(?:override )?void Awake\(\)[ \t]*\r?\n[ \t]*\{')
    assert aw, name + ' no awake'
    aa, ab, abody = aw
    lines = []
    for l in body.rstrip().split('\n'):
        if l.strip() == '':
            continue
        lines.append('        ' + l.strip())
    new_body = abody.rstrip('\r\n') + nl + nl.join(lines) + nl + '    '
    s = s[:aa] + s[aa:ab].replace(abody, new_body, 1) + s[ab:]
    assert s.count('{') == s.count('}'), name
    write(p, s, enc, bom)
    print(name, 'merged')

for n in ['Event_bullet_effect', 'Event_fight_start', 'Event_jala_fire', 'Event_jala_fire_over',
          'Event_prompt', 'Event_seedbank', 'Event_boss7_1fashe', 'Event_boss7_1wave', 'Event_shovel']:
    merge(n)

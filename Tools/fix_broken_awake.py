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

def fix(n):
    p = find(n)
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'

    # 1) Init 方法体
    m = re.search(r'[ \t]*public void Event_Init_Set\(\)[ \t]*\r?\n[ \t]*\{', s)
    assert m, n + ' init'
    j = s.index('{', m.start())
    depth = 0
    for k in range(j, len(s)):
        if s[k] == '{':
            depth += 1
        elif s[k] == '}':
            depth -= 1
            if depth == 0:
                end = k + 1
                break
    body = s[j + 1:end - 1]
    body = re.sub(r'^\s*if \(is_inited\)\s*\r?\n\s*return;\s*\r?\n\s*is_inited = true;\s*\r?\n', '', body, count=1)
    body = body.strip('\r\n')

    # 2) 从 Init 签名到孤立 Awake 行（含）整段替换
    orphan = re.search(r'[ \t]*private void Awake\(\)[ \t]*\r?\n(?![ \t]*\{)', s[m.start():])
    assert orphan, n + ' orphan'
    cut_end = m.start() + orphan.end()

    new = ('    private void Awake()' + nl + '    {' + nl + body + nl + '    }' + nl)
    s2 = s[:m.start()] + new + s[cut_end:]

    # 3) 清理残留
    s2 = re.sub(r'[ \t]*private bool is_inited;\r?\n(\r?\n)?', '', s2, count=1)
    s2 = re.sub(r'[ \t]*//创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）\r?\n', '', s2)

    assert s2.count('{') == s2.count('}'), (n, s2.count('{'), s2.count('}'))
    assert 'Event_Init_Set' not in s2, n + ' leftover init'
    write(p, s2, enc, bom)
    print(n, 'fixed')

for n in ['Event_imitate_card', 'Event_imitate_zombie_card', 'Event_wuwanglight']:
    fix(n)

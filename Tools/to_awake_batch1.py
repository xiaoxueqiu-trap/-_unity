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

def init_to_awake(name):
    p = find(name)
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    # 1) Init 方法体
    m = re.search(r'[ \t]*public void Event_Init_Set\(\)[ \t]*\r?\n[ \t]*\{', s)
    assert m, name + ' no init'
    # 找方法结束
    j = s.index('{', m.start())
    depth = 0
    for k in range(j, len(s)):
        if s[k] == '{':
            depth += 1
        elif s[k] == '}':
            depth -= 1
            if depth == 0:
                end = k
                break
    body = s[j + 1:end]
    # 去掉 guard
    body = re.sub(r'^\s*if \(is_inited\)\s*\r?\n\s*return;\s*\r?\n\s*is_inited = true;\s*\r?\n', '', body, count=1)
    # 2) 删除 Init 和 Start
    s2 = s[:m.start()] + s[end + 1:]
    s2 = re.sub(r'[ \t]*//创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）\r?\n', '', s2)
    s2 = re.sub(r'[ \t]*private bool is_inited;\r?\n(\r?\n)?', '', s2, count=1)
    s2 = re.sub(r'[ \t]*void Start\(\)[ \t]*\r?\n[ \t]*\{[ \t]*\r?\n[ \t]*Event_Init_Set\(\);[ \t]*\r?\n[ \t]*\}[ \t]*\r?\n', '', s2, count=1)
    # 3) 新的 Awake
    aw = '    private void Awake()' + nl + '    {' + nl + body.rstrip() + nl + '    }' + nl
    # 插到类开头
    cm = re.search(r'public class \w+ : [\w\.]+\r?\n\{', s2)
    assert cm, name + ' class head'
    pos = cm.end()
    s2 = s2[:pos] + nl + aw + s2[pos:]
    assert s2.count('{') == s2.count('}'), name
    write(p, s2, enc, bom)
    print(name, 'init -> Awake')

init_to_awake('Event_boss10huomiao')
init_to_awake('Event_boss8dangkacao')
init_to_awake('Event_lawncar')

# Event_danken: 直接 Start -> Awake（基类有 Awake，必须 base.Awake()）
p = find('Event_danken.cs')
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
m = re.search(r'[ \t]*void Start\(\)', s)
assert m
s = s[:m.start()] + '    protected override void Awake()' + s[m.end():]
# 在方法体开头插入 base.Awake()
j = s.index('{', m.start())
s = s[:j + 1] + nl + '        base.Awake();' + s[j + 1:]
assert s.count('{') == s.count('}')
write(p, s, enc, bom)
print('Event_danken start -> Awake')

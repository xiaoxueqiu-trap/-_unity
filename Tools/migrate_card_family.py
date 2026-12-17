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

# ===== 1) cardfightparent =====
p = r'Assets\Resources\物体\卡片\cardfightparent.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
assert 'class cardfightparent : MonoBehaviour' in s
s = s.replace('class cardfightparent : MonoBehaviour', 'class cardfightparent : UnitScript', 1)
s = s.replace('public virtual void Event_Init_Set()', 'public override void Start_Init()', 1)
# 去掉 guard
s = s.replace('        if (is_inited)' + nl + '            return;' + nl + '        is_inited = true;' + nl, '', 1)
# 去掉 is_inited 字段 + 注释
s = re.sub(r'[ \t]*private bool is_inited;' + re.escape(nl) + r'(?:' + re.escape(nl) + r')?', '', s, count=1)
s = s.replace('    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）' + nl, '', 1)
# 去掉 protected virtual void Start()
m = re.search(r'[ \t]*protected virtual void Start\(\)[ \t]*\r?\n[ \t]*\{[ \t]*\r?\n[ \t]*Event_Init_Set\(\);[ \t]*\r?\n[ \t]*\}[ \t]*\r?\n', s)
assert m, 'start block'
s = s[:m.start()] + s[m.end():]
write(p, s, enc, bom)
print('cardfightparent converted | braces', s.count('{'), s.count('}'), '| Start left:', bool(re.search(r'\bvoid Start\s*\(', s)))

# ===== 2) 创建点 =====
def patch(p, old, new):
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    assert s.count(old) == 1, (p, old[:50], s.count(old))
    s = s.replace(old, new, 1)
    write(p, s, enc, bom)
    print('patched', os.path.basename(p), '| braces', s.count('{'), s.count('}'))

# 2.1 Event_cardchoose: c.is_longcard_card = true; 之后
patch(r'Assets\Resources\物体\卡片\Event_cardchoose.cs',
      '            c.is_longcard_card = true;' + '\r\n',
      '            c.is_longcard_card = true;' + '\r\n' + '            c.Start_Init();' + '\r\n')

# 2.2 Event_conveyorbelt.create_card: a.card_data = data; 之后
patch(r'Assets\Resources\物体\杂项\Event_conveyorbelt.cs',
      '        a.card_data = data;' + '\r\n',
      '        a.card_data = data;' + '\r\n' + '        a.Start_Init();' + '\r\n')

# 2.3 Event_boss10buyechen: a.card_data = card_data; 之后
patch(r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10buyechen.cs',
      '                a.card_data = card_data;' + '\r\n',
      '                a.card_data = card_data;' + '\r\n' + '                a.Start_Init();' + '\r\n')
print('done')

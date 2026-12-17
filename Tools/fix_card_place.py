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

for rel in [r'Assets\Resources\物体\卡片\Event_card.cs', r'Assets\Resources\物体\卡片\Event_zombie_card.cs']:
    s, enc, bom = read(rel)
    nl = '\r\n' if '\r\n' in s else '\n'
    old = '            c.Start_Init();' + nl
    assert s.count(old) == 1, (rel, s.count(old))
    s = s.replace(old, '', 1)
    anchor = '            GameWorld.Instance.sound_play(snd_tap'
    assert s.count(anchor) == 1, (rel, 'anchor')
    s = s.replace(anchor, '            c.Start_Init();' + nl + anchor, 1)
    assert s.count('{') == s.count('}')
    write(rel, s, enc, bom)
    print(rel.split('\\')[-1], 'moved to end of method | braces', s.count('{'), s.count('}'))

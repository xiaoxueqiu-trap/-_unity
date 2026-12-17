import os, re

NL = chr(13) + chr(10)

TARGETS = [
    (r'Assets\Resources\物体\boss\bossparent.cs',
     '_propBlock.SetColor("_Color", spriteRenderer.color);'),
    (r'Assets\Resources\物体\boss\第2期\东风谷早苗\Event_boss2.cs',
     '_propBlock.SetColor("_Color", spriteRenderer.color);'),
    (r'Assets\Resources\物体\boss\第2期\克劳恩皮丝(和取访)\Event_boss4.cs',
     '_propBlock.SetColor("_Color", spriteRenderer.color);'),
    (r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10.cs',
     '_propBlock.SetColor("_Color", spriteRenderer.color);'),
    (r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10_leimi.cs',
     '_propBlock.SetColor("_Color", spriteRenderer.color);'),
    (r'Assets\Resources\物体\卡片\cardfightparent.cs',
     '_propBlock.SetColor("_Color", sprre.color);'),
]

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e, b[:3] == b'\xef\xbb\xbf'
        except Exception:
            pass
    raise RuntimeError('decode ' + p)

def write(p, s, enc, bom):
    d = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
    if bom and enc == 'utf-8-sig':
        d = b'\xef\xbb\xbf' + d
    open(p, 'wb').write(d)

for path, old_line in TARGETS:
    if not os.path.exists(path):
        print('MISSING', path); continue
    s, enc, bom = read(path)
    nl = '\r\n' if '\r\n' in s else '\n'
    indent = ''
    for l in s.split(nl):
        if l.strip() == old_line:
            indent = l[:len(l) - len(l.lstrip())]
            break
    if not indent and old_line not in s:
        print('NOT FOUND', os.path.basename(path)); continue
    new_line = (indent + '// 颜色（含 alpha）改由 shader 的顶点色负责，这里置白避免二次相乘' + nl +
                indent + '_propBlock.SetColor("_Color", Color.white);')
    s2 = s.replace(indent + old_line, new_line, 1)
    if s2 == s:
        print('REPLACE FAILED', os.path.basename(path)); continue
    write(path, s2, enc, bom)
    print('patched', os.path.basename(path))

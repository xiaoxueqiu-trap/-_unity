import os, re

# 1) 工程里的字体源文件
print('=== .ttf / .otf / .otc ===')
for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if f.lower().endswith(('.ttf', '.otf', '.otc', '.ttc')):
            print(' ', os.path.join(dp, f))

# 2) 找 FZXKFW 字体资源，列出它有的字
print()
print('=== FZXKFW 字体资源 ===')
target = None
for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if not f.endswith('.asset'):
            continue
        q = os.path.join(dp, f)
        try:
            s = open(q, encoding='utf-8', errors='ignore').read()
        except Exception:
            continue
        if 'm_CharacterTable' in s and 'FZXKFW' in s:
            m = re.search(r'm_Name: (.*)', s)
            nm = m.group(1).strip() if m else f
            if 'Atlas' in nm:
                continue
            target = (q, s, nm)
            break
    if target:
        break

if target:
    q, s, nm = target
    print('file:', q, '| name:', nm)
    codes = [int(x) for x in re.findall(r'm_Unicode: (\d+)', s)]
    chars = ''.join(chr(c) for c in codes if 0x20 <= c <= 0xFFFF)
    print('char count:', len(codes))
    print('chars:', chars)
    for c in '洩泄涙泪':
        print('  has U+%04X %s : %s' % (ord(c), c, 'YES' if ord(c) in codes else 'no'))
    fb = re.search(r'm_FallbackFontAssetTable:\n((?:  - .*\n)*)', s)
    print('fallback table entries:', len(re.findall(r'\{fileID: \d+, guid: \w+, type: \d\}', fb.group(1))) if fb else 0)
else:
    print('FZXKFW font asset not found')

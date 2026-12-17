import os, re

TARGET = 0x6D29  # 洩

fonts = []
for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if not f.endswith('.asset'):
            continue
        q = os.path.join(dp, f)
        try:
            s = open(q, encoding='utf-8', errors='ignore').read()
        except Exception:
            continue
        if 'm_CharacterTable' not in s:
            continue
        name = re.search(r'm_Name: (.*)', s)
        name = name.group(1).strip() if name else os.path.basename(q)
        unicodes = [int(x) for x in re.findall(r'm_Unicode: (\d+)', s)]
        has = TARGET in unicodes
        fonts.append((q, name, len(unicodes), has))

fonts.sort(key=lambda x: -x[2])
for q, name, n, has in fonts:
    print('%-58s chars=%-6d has_6D29=%s' % (name, n, 'YES' if has else '-'))
print()
print('fonts with the glyph:')
for q, name, n, has in fonts:
    if has:
        print(' ', q)

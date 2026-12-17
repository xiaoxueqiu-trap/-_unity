p = r'Assets\Resources\物体\boss\第2期\克劳恩皮丝(和取访)\Event_boss4qufang.cs'
b = open(p, 'rb').read()
s = None
for e in ('utf-8-sig', 'gb18030'):
    try:
        s = b.decode(e); break
    except Exception:
        pass
L = s.replace('\r', '').split('\n')
for i, l in enumerate(L):
    if '\u6d29' in l:
        print('line', i + 1)
        print('repr:', repr(l.strip()))
        print('codepoints:', ' '.join('U+%04X' % ord(c) for c in l.strip() if ord(c) > 127))
        break

# 顺便统计整个文件里所有非 ASCII 字符
chars = {}
for l in L:
    for c in l:
        if ord(c) > 127:
            chars[c] = chars.get(c, 0) + 1
print()
print('non-ascii chars in file:', ''.join(sorted(chars)))

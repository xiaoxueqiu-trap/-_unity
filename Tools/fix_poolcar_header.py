p = r'Assets\Resources\物体\杂项\Event_poolcar.cs'
s = open(p, encoding='utf-8').read()
bad = '    [Header(入水/出水音效（留空则用僵尸的入水音效）)]'
good = '    [Header("入水/出水音效（留空则用僵尸的入水音效）")]'
assert s.count(bad) == 1, s.count(bad)
s = s.replace(bad, good, 1)
open(p, 'w', encoding='utf-8', newline='\n').write(s)
print('quotes fixed; braces', s.count('{'), s.count('}'))
for i, l in enumerate(s.split('\n')[:24]):
    print(i + 1, l)

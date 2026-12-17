p = r'Assets\Resources\物体\卡片\cardfightparent.cs'
b = open(p, 'rb').read()
s = b.decode('utf-8-sig') if b[:3] == b'\xef\xbb\xbf' else b.decode('gb18030')
nl = '\r\n' if '\r\n' in s else '\n'
old = ('    public Transform card_image;' + nl + nl +
       '    [Header("预制体引用")]' + nl +
       '    [SerializeField] private AudioClip snd_seedlift;' + nl)
new = ('    public Transform card_image;' + nl +
       '    [SerializeField] private AudioClip snd_seedlift;' + nl)
assert s.count(old) == 1, s.count(old)
s = s.replace(old, new, 1)
d = s.encode('utf-8' if b[:3] == b'\xef\xbb\xbf' else 'gb18030')
if b[:3] == b'\xef\xbb\xbf':
    d = b'\xef\xbb\xbf' + d
open(p, 'wb').write(d)
print('merged headers | braces', s.count('{'), s.count('}'))
L = s.replace('\r', '').split('\n')
for i in range(6, 16):
    print('%4d %s' % (i + 1, L[i]))

SH = r'Assets\Resources\着色器\sha_edge_fade.shader'
b = open(SH, 'rb').read()
s = b.decode('utf-8-sig')
bom = b[:3] == b'\xef\xbb\xbf'
nl = '\r\n' if '\r\n' in s else '\n'

old = ('        [Header(Edge Hide / Fade UV)]' + nl)
assert s.count(old) == 1, s.count(old)
s = s.replace(old, '', 1)

# 保险起见：Properties 块里不允许残留任何以 [ 开头的属性行
i = s.find('Properties')
j = s.find('SubShader', i)
props = s[i:j]
assert '[' not in props.replace('_', ''), 'still has attributes:\n' + props

d = s.encode('utf-8')
if bom:
    d = b'\xef\xbb\xbf' + d
open(SH, 'wb').write(d)
print('patched; braces', s.count('{'), s.count('}'))
print()
print(s.replace('\r', '').split('SubShader')[0])

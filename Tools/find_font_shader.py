import glob, re, os

target = '68e6db2ebdc24f95958faec2be5558d6'
hit = None
for p in glob.glob('Assets/**/*.shader.meta', recursive=True):
    s = open(p, encoding='utf-8', errors='replace').read(300)
    if 'guid: ' + target in s:
        hit = p[:-5]
        break
print('shader for font material:', hit)

if hit:
    s = open(hit, encoding='utf-8', errors='ignore').read()
    print('lines', s.count('\n'))
    m = re.search(r'Shader\s+"([^"]+)"', s)
    print('shader name:', m.group(1) if m else '?')
    for kw in ['_Glow', 'GLOW_ON', '_OutlineWidth', 'OUTLINE_ON', '_Underlay']:
        print(' ', kw, s.count(kw))

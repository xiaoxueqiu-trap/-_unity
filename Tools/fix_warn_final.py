import os, re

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

def remove_lines(p, preds):
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    L = s.split(nl)
    out = [l for l in L if not any(pr(l.strip()) for pr in preds)]
    write(p, nl.join(out), enc, bom)
    print('cleaned', os.path.basename(p), 'removed lines:', len(L) - len(out))

# Event_haitun.ani_idle
remove_lines(r'Assets\Resources\物体\僵尸\海豚\Event_haitun.cs', [
    lambda t: re.fullmatch(r'private\s+string\s+ani_idle\s*;', t) is not None,
    lambda t: t == 'ani_idle = "anim_idle";',
])
# unit.ani_la
remove_lines(r'Assets\Resources\测试\unit.cs', [
    lambda t: re.fullmatch(r'private\s+string\s+ani_la\s*;', t) is not None,
    lambda t: t == 'ani_la = "anim_la";',
])
# CS0108：HitImpactEffectsPreview.light
p = r'Assets\Travis Game Assets\Hit Impact Effects\Demo Scene\Scripts\HitImpactEffectsPreview.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
L = s.split(nl)
for i, l in enumerate(L):
    if re.fullmatch(r'\s*public\s+GameObject\s+light\s*;', l):
        L[i] = l.replace('public GameObject light;', 'public new GameObject light;')
        print('CS0108 fixed at line', i + 1)
        break
write(p, nl.join(L), enc, bom)

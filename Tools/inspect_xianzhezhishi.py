import glob, os, re

base = r'Assets\Resources\精灵\boss\芙兰\贤者之石'
anims = sorted(glob.glob(os.path.join(base, '**', '*.anim'), recursive=True))
print('anim files:', len(anims))
for a in anims:
    s = open(a, encoding='utf-8', errors='ignore').read()
    g = re.search(r'guid:\s*(\w+)', open(a + '.meta', encoding='utf-8', errors='replace').read()).group(1)
    n = len(re.findall(r'- time:', s))
    loop = re.search(r'm_LoopTime: (\d+)', s)
    name = re.search(r'm_Name: (.*)', s)
    print('%-46s frames=%-3s loop=%s guid=%s' % (os.path.relpath(a, base), n, loop.group(1) if loop else '?', g))

print()
print('controller states:')
c = open(os.path.join(base, 'anim_xianzhezhishi.controller'), encoding='utf-8', errors='ignore').read()
for m in re.finditer(r'm_Name: "?(\\u[0-9A-Fa-f]{4}|[^"\n]*)"?', c):
    pass
for m in re.finditer(r'--- !u!1102 &(-?\d+)\nAnimatorState:\n(.*?)(?=\n--- |\Z)', c, re.S):
    nm = re.search(r'm_Name: (.*)', m.group(2)).group(1).strip()
    mo = re.search(r'm_Motion: \{fileID: 7400000, guid: (\w+)', m.group(2))
    print('  state', m.group(1), nm, '->', mo.group(1) if mo else '?')

print()
print('frames per folder:')
for d in sorted(os.listdir(base)):
    p = os.path.join(base, d)
    if os.path.isdir(p):
        pngs = [f for f in os.listdir(p) if f.endswith('.png')]
        print('  %-10s %d png' % (d, len(pngs)))

import os, re, shutil

root = r'Assets\Resources\物体\植物'
outdir = r'Tools\BeforeUnbeatableFalse'
os.makedirs(outdir, exist_ok=True)

pat = re.compile(rb'(?m)^([ \t]*)unbeatable: 1([ \t]*\r?)$')
changed = []
for dp, dn, fs in os.walk(root):
    for f in fs:
        if not f.endswith('.prefab'):
            continue
        p = os.path.join(dp, f)
        b = open(p, 'rb').read()
        nb, n = pat.subn(rb'\1unbeatable: 0\2', b)
        if n:
            bkp = os.path.join(outdir, f)
            if not os.path.exists(bkp):
                shutil.copyfile(p, bkp)
            open(p, 'wb').write(nb)
            changed.append((p, n))
            print('changed', f, n)

print('total files changed:', len(changed))
# 再全工程确认
left = []
for dp, dn, fs in os.walk(r'Assets'):
    for f in fs:
        if f.endswith(('.prefab', '.unity', '.asset')):
            p = os.path.join(dp, f)
            b = open(p, 'rb').read()
            if pat.search(b):
                left.append(p)
print('remaining unbeatable: 1:', left)

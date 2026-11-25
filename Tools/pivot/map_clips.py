import os, re, sys, json
from collections import defaultdict

ROOT = r"Assets\Resources\精灵\boss"

# guid -> png path
guid2png = {}
for dirpath, dirnames, filenames in os.walk(ROOT):
    for f in filenames:
        if f.lower().endswith('.png.meta'):
            txt = open(os.path.join(dirpath, f), encoding='utf-8').read()
            m = re.search(r'^guid:\s*([0-9a-f]+)', txt, re.M)
            if m:
                guid2png[m.group(1)] = os.path.join(dirpath, f[:-5])

def rel(p):
    return os.path.relpath(p, ROOT)

for dirpath, dirnames, filenames in os.walk(ROOT):
    for f in sorted(filenames):
        if not f.endswith('.anim'):
            continue
        path = os.path.join(dirpath, f)
        txt = open(path, encoding='utf-8').read()
        guids = re.findall(r'guid:\s*([0-9a-f]{32})', txt)
        # keep order of appearance, unique
        seen = []
        for g in guids:
            if g not in seen:
                seen.append(g)
        print('=' * 100)
        print('CLIP:', rel(path))
        folders = defaultdict(int)
        missing = []
        for g in seen:
            p = guid2png.get(g)
            if p:
                folders[os.path.dirname(rel(p))] += 1
            else:
                missing.append(g)
        for fo, n in folders.items():
            print(f'   {n:3d}  {fo}')
        if missing:
            print('   missing guids:', missing)

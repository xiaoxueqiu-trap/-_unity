import glob, re, os

HUNSE = 'b60396f948e65bc4ab6ac1506de124ae'
for pat in ['Assets/**/obj_cardfight*.prefab', 'Assets/**/obj_boss5.prefab', 'Assets/**/obj_boss10.prefab',
            'Assets/**/obj_boss2.prefab', 'Assets/**/obj_boss4.prefab']:
    for p in glob.glob(pat, recursive=True)[:6]:
        s = open(p, encoding='utf-8', errors='ignore').read()
        mats = set(re.findall(r'm_Materials:\n  - \{fileID: \d+, guid: (\w+)', s))
        print('%-70s %s' % (p, 'HUNSE' if HUNSE in mats else mats))

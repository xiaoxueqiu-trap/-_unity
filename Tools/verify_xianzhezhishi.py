import os, re, glob

BASE = r'Assets\Resources\精灵\boss\芙兰\贤者之石'
ctrl = os.path.join(BASE, 'anim_xianzhezhishi.controller')
s = open(ctrl, encoding='utf-8', errors='ignore').read()

anim_by_guid = {}
for m in glob.glob(os.path.join('Assets', '**', '*.anim.meta'), recursive=True):
    g = re.search(r'guid:\s*(\w+)', open(m, encoding='utf-8', errors='replace').read())
    if g:
        anim_by_guid[g.group(1)] = m[:-5]

states = re.findall(r'--- !u!1102 &(-?\d+)\nAnimatorState:\n(.*?)(?=\n--- |\Z)', s, re.S)
print('states:', len(states))
ok = 0
for sid, body in states:
    nm = re.search(r'm_Name: (.*)', body).group(1).strip()
    mo = re.search(r'm_Motion: \{fileID: 7400000, guid: (\w+)', body)
    g = mo.group(1) if mo else None
    path = anim_by_guid.get(g)
    print('  %-28s -> %s' % (nm, path or ('MISSING ' + str(g))))
    if path:
        ok += 1
print('resolved', ok, '/', len(states))

d = re.search(r'm_DefaultState: \{fileID: (-?\d+)\}', s)
dname = ''
for sid, body in states:
    if sid == d.group(1):
        dname = re.search(r'm_Name: (.*)', body).group(1).strip()
print('default state:', dname)

# prefab -> controller
p = r'Assets\Resources\物体\boss\第3期\芙兰\obj_boss10_xianzhezhishi.prefab'
t = open(p, encoding='utf-8', errors='ignore').read()
cg = re.search(r'm_Controller: \{fileID: 9100000, guid: (\w+)', t).group(1)
cg_meta = re.search(r'guid:\s*(\w+)', open(ctrl + '.meta', encoding='utf-8', errors='replace').read()).group(1)
print('prefab controller guid:', cg, '| controller meta:', cg_meta, '| match:', cg == cg_meta)

# 抽查轴心
for el in ['金', '木', '水', '火', '土']:
    for kind in ['出现', '消失']:
        d2 = os.path.join(BASE, el + kind)
        f = sorted([x for x in os.listdir(d2) if x.endswith('.png')], key=lambda x: int(x[:-4]))[0]
        m = open(os.path.join(d2, f + '.meta'), encoding='utf-8', errors='replace').read()
        al = re.search(r'alignment:\s*(\d+)', m).group(1)
        pv = re.search(r'spritePivot:\s*\{[^}]*\}', m).group(0)
        print('  %-8s %-8s align=%s %s' % (el, kind, al, pv))

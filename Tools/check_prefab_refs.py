import re

for p in [r'Assets\Resources\物体\boss\第1期\obj_boss1blood.prefab',
          r'Assets\Resources\物体\boss\第4期\骚灵三姐妹\obj_boss7blood.prefab',
          r'Assets\Resources\物体\boss\第3期\芙兰\obj_boss10blood.prefab']:
    s = open(p, encoding='utf-8', errors='ignore').read()
    ids = set(re.findall(r'--- !u!\d+ &(-?\d+)', s))
    refs = re.findall(r'\{fileID: (-?\d+)\}', s)
    missing = [r for r in refs if r != '0' and r not in ids]
    dup = [i for i in ids if s.count('--- !u!') and len(re.findall(r'&' + re.escape(i) + r'\n', s)) > 1]
    print(p)
    print('  objects', len(ids), 'refs', len(refs), 'missing refs', sorted(set(missing))[:5], 'dup ids', dup[:3])
    # 白条相关
    for m in re.finditer(r'--- !u!212 &(-?\d+)\nSpriteRenderer:\n(.*?)(?=\n--- |\Z)', s, re.S):
        body = m.group(2)
        if 'white' in body.lower() or '880000000000000000' in body:
            print('  white SR order', re.search(r'm_SortingOrder: (-?\d+)', body).group(1),
                  'mat', re.search(r'm_Materials:\n  - \{[^}]*\}', body).group(0).replace('\n', ' '))

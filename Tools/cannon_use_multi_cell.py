import re, os, glob

P = r'Assets\Resources\物体\植物\加农炮\Event_jianongpao.cs'
raw = open(P, 'rb').read()
s = raw.decode('gb18030')
nl = '\r\n' if '\r\n' in s else '\n'
L = s.split(nl)


def find(pred, start=0):
    for i in range(start, len(L)):
        if pred(L[i]):
            return i
    return -1


def block_end(i):
    depth = 0
    started = False
    for j in range(i, len(L)):
        depth += L[j].count('{') - L[j].count('}')
        if '{' in L[j]:
            started = True
        if started and depth == 0:
            return j
    raise RuntimeError('unclosed from %d' % (i + 1))


cuts = []

# 1) temp_grasspos2 字段
i = find(lambda l: l.strip() == 'private Vector3Int temp_grasspos2;')
assert i >= 0, 'field'
cuts.append((i, i))

# 2) Awake 里的第二格注册
i = find(lambda l: l.strip().startswith('temp_grasspos2 = grass_script.scr_grass_reversal'), 0)
assert i >= 0, 'awake reg'
j = i
while 'Add(this);' not in L[j]:
    j += 1
# 往上吞掉一个空行、往下吞掉一个空行
a, b = i, j
if a - 1 >= 0 and L[a - 1].strip() == '':
    a -= 1
if b + 1 < len(L) and L[b + 1].strip() == '':
    b += 1
cuts.append((a, b))

# 3~5) place_set / delete_this / undelete_this 重写整个删掉
for sig in ['public override plantparent place_set(', 'public override void delete_this()', 'protected override void undelete_this()']:
    i = find(lambda l: l.strip().startswith(sig))
    assert i >= 0, sig
    end = block_end(i)
    a, b = i, end
    # 吞掉方法前面的空行
    if a - 1 >= 0 and L[a - 1].strip() == '':
        a -= 1
    cuts.append((a, b))

cuts.sort(key=lambda x: x[0], reverse=True)
for a, b in cuts:
    L = L[:a] + L[b + 1:]

out = nl.join(L)
open(P, 'wb').write(out.encode('gb18030'))
print('cannon patched; braces', out.count('{'), out.count('}'), 'lines', len(L))

# ---------------- prefab：加 occupy_offset ----------------
prefabs = glob.glob('Assets/Resources/物体/植物/加农炮/*.prefab', recursive=True)
print('prefabs:', prefabs)
for pf in prefabs:
    t = open(pf, encoding='utf-8', errors='ignore').read()
    if 'occupy_offset' in t:
        print('already has occupy_offset:', pf)
        continue
    # 在 Event_jianongpao 的 MonoBehaviour 里、temp_grasspos 后面插入
    def add(m):
        body = m.group(0)
        if 'bd7334f44d52293498c4d20d52398af3' not in body:
            return body
        if 'occupy_offset' in body:
            return body
        return re.sub(r'(\n  temp_grasspos: \{[^}]*\})',
                      r'\1\n  occupy_offset:\n  - {x: 1, y: 0}', body, count=1)
    t2 = re.sub(r'--- !u!114 &-?\d+\nMonoBehaviour:\n.*?(?=\n--- |\Z)', add, t, flags=re.S)
    if t2 != t:
        open(pf, 'w', encoding='utf-8', newline='').write(t2)
        print('occupy_offset added ->', pf)
    else:
        print('!! not added', pf)

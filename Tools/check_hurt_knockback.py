import os, re

p = r'Assets\Resources\脚本\p_and_z_script.cs'
b = open(p, 'rb').read()
s = None
for e in ('utf-8-sig', 'gb18030'):
    try:
        s = b.decode(e); break
    except Exception:
        pass
L = s.replace('\r', '').split('\n')

# 找 scr_hurt_calculate 的完整签名
i = next(i for i, l in enumerate(L) if 'scr_hurt_calculate' in l and 'public static' in l)
print('signature:')
print(' ', L[i].strip()[:400])
print()

# 在函数体内找位置修改
depth = 0
started = False
end = None
for j in range(i, len(L)):
    depth += L[j].count('{') - L[j].count('}')
    if '{' in L[j]:
        started = True
    if started and depth == 0:
        end = j
        break
body = L[i:end + 1]
print('function lines:', i + 1, '-', end + 1)
for k, l in enumerate(body):
    if re.search(r'(position\s*\+=|position\s*-=|self_transform\.position|beichi|jitui|knock|change_line_y|\.hit\s*=\s*true)', l):
        print('%4d %s' % (i + 1 + k, l.strip()[:150]))

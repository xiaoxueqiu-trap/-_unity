P = r'Assets\Resources\物体\植物\plantparent.cs'
raw = open(P, 'rb').read()
s = raw.decode('utf-8-sig')
bom = raw[:3] == b'\xef\xbb\xbf'
nl = '\r\n' if '\r\n' in s else '\n'
L = s.split(nl)

# 1) delete_this 里的旧写法 → 带标记的写法
idx = None
for i, l in enumerate(L):
    if l.strip() == '//睡着的植物被销毁/禁用：不再需要咖啡豆，计数 -1（走 sleep 属性，同时避免复活后重复计数）':
        idx = i
        break
assert idx is not None, 'delete_this comment'
# 期望后面两行是 if (sleep) / sleep = false;
assert L[idx + 1].strip() == 'if (sleep)', L[idx + 1]
assert L[idx + 2].strip() == 'sleep = false;', L[idx + 2]
ind = L[idx + 1][:len(L[idx + 1]) - len(L[idx + 1].lstrip())]
new_del = [
    ind[:0] + '            //睡着的植物被销毁/禁用：不再需要咖啡豆，计数 -1（重新启用时会在 OnEnable 里还回去）',
    '            if (sleep && !sleep_count_removed)',
    '            {',
    '                sleep_count_removed = true;',
    '                if (global.plant_sleep_num > 0)',
    '                    global.plant_sleep_num -= 1;',
    '            }',
]
L = L[:idx] + new_del + L[idx + 3:]

# 2) OnEnable 里 is_delete_this = false; 之后还计数（第一处 = OnEnable）
pos = None
for i, l in enumerate(L):
    if l.strip() == 'is_delete_this = false;':
        pos = i
        break
assert pos is not None
new_en = [
    '            //复活/重新启用：如果之前因为禁用扣掉了睡觉计数，这里还回去',
    '            if (sleep_count_removed)',
    '            {',
    '                sleep_count_removed = false;',
    '                if (sleep)',
    '                    global.plant_sleep_num += 1;',
    '            }',
]
L = L[:pos + 1] + new_en + L[pos + 1:]

out = nl.join(L)
d = out.encode('utf-8')
if bom:
    d = b'\xef\xbb\xbf' + d
open(P, 'wb').write(d)
print('plantparent patched; braces', out.count('{'), out.count('}'), 'lines', len(L))

P = r'Assets\Resources\物体\植物\plantparent.cs'
raw = open(P, 'rb').read()
s = raw.decode('utf-8-sig')
bom = raw[:3] == b'\xef\xbb\xbf'
nl = '\r\n' if '\r\n' in s else '\n'
L = s.split(nl)

# 找到 undelete_this 里的 is_delete_this = false;（第二处）
idxs = [i for i, l in enumerate(L) if l.strip() == 'is_delete_this = false;']
assert len(idxs) == 2, idxs
pos = idxs[1]
block = [
    '            //复活：把之前因为删除扣掉的睡觉计数还回去',
    '            if (sleep_count_removed)',
    '            {',
    '                sleep_count_removed = false;',
    '                if (sleep)',
    '                    global.plant_sleep_num += 1;',
    '            }',
]
L = L[:pos + 1] + block + L[pos + 1:]

out = nl.join(L)
d = out.encode('utf-8')
if bom:
    d = b'\xef\xbb\xbf' + d
open(P, 'wb').write(d)
print('undelete_this patched; braces', out.count('{'), out.count('}'), 'lines', len(L))

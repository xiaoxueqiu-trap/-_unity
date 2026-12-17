import os, re

def read(p):
    b = open(p, 'rb').read()
    bom = b[:3] == b'\xef\xbb\xbf'
    try:
        s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
    except Exception:
        s = b.decode('gb18030'); enc = 'gb18030'
    sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
    return s.replace(sep, '\n'), enc, bom, sep

def write(p, t, enc, bom, sep):
    out = t.replace('\n', sep)
    data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
    if bom and enc == 'utf-8-sig':
        data = b'\xef\xbb\xbf' + data
    open(p, 'wb').write(data)

# ---------- 1) 栈位分配步长改为 2 ----------
p = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'global.cs' in fs:
        p = os.path.join(dp, 'global.cs')
        break
t, enc, bom, sep = read(p)
b0 = (t.count('{'), t.count('}'))
a = 'zhanwei_zheng_id[zhanwei_select] += 1;'
b = 'zhanwei_zheng_id[zhanwei_select] += 2;'
assert t.count(a) == 1
t = t.replace(a, b, 1)
c = 'zhanwei_fu_id[-zhanwei_select - 1] -= 1;'
d = 'zhanwei_fu_id[-zhanwei_select - 1] -= 2;'
assert t.count(c) == 1
t = t.replace(c, d, 1)
b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1]
write(p, t, enc, bom, sep)
print('global: zhanwei step = 2')

# ---------- 2) 特效排序：zhanwei_nowid -> zhanwei_nowid + 1 ----------
SORT_RE = re.compile(r'(global\.sorting_set\(o,\s*layer_id,\s*)zhanwei_nowid(\s*\))')
STUFF_RE = re.compile(r'(scr_stuff_throw\([^;]*?,\s*(?:layer_id|_layer_id),\s*)zhanwei_nowid(\s*,)', re.S)

total_sort = 0
total_stuff = 0
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p2 = os.path.join(dp, f)
        t2, enc2, bom2, sep2 = read(p2)
        n1 = len(SORT_RE.findall(t2))
        n2 = len(STUFF_RE.findall(t2))
        if n1 == 0 and n2 == 0:
            continue
        t3 = SORT_RE.sub(r'\1zhanwei_nowid + 1\2', t2)
        t3 = STUFF_RE.sub(r'\1zhanwei_nowid + 1\2', t3)
        b3 = (t3.count('{'), t3.count('}'))
        assert b3 == (t2.count('{'), t2.count('}')), (f, b3)
        write(p2, t3, enc2, bom2, sep2)
        total_sort += n1
        total_stuff += n2
        print('  %-26s sorting_set=%d stuff_throw=%d' % (f, n1, n2))
print('total sorting_set:', total_sort, 'stuff_throw:', total_stuff)

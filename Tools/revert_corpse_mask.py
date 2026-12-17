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

PAT = re.compile(r'item\.draw_event\(tempcolor\.r, tempcolor\.g, tempcolor\.b, is_mask \|\| is_water \|\| dead_in_water, view_pos\.y - mask_depth - \(is_water \|\| dead_in_water \? water_depth : 0f\), is_fuhuo, imitate, 模仿灰色倍率\);')

NEW = 'item.draw_event(tempcolor.r, tempcolor.g, tempcolor.b, is_mask, view_pos.y - mask_depth, is_fuhuo, imitate, 模仿灰色倍率);'

total = 0
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        t, enc, bom, sep = read(p)
        if 'draw_event(tempcolor' not in t:
            continue
        n = len(PAT.findall(t))
        if n == 0:
            continue
        t2 = PAT.sub(NEW, t)
        write(p, t2, enc, bom, sep)
        total += n
        print('reverted', f, n)
print('total', total)

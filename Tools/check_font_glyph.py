import struct

def read_sfnt(data, off=0):
    tag = data[off:off + 4]
    if tag == b'ttcf':
        num = struct.unpack('>I', data[off + 8:off + 12])[0]
        first = struct.unpack('>I', data[off + 12:off + 16])[0]
        return read_sfnt(data, first)
    numTables = struct.unpack('>H', data[off + 4:off + 6])[0]
    tables = {}
    for i in range(numTables):
        p = off + 12 + i * 16
        t = data[p:p + 4]
        o, l = struct.unpack('>II', data[p + 8:p + 16])
        tables[t] = (o, l)
    return tables

def cmap_has(data, tables, cp):
    if b'cmap' not in tables:
        return None
    base, _ = tables[b'cmap']
    n = struct.unpack('>H', data[base + 2:base + 4])[0]
    subs = []
    for i in range(n):
        p = base + 4 + i * 8
        pid, eid, off = struct.unpack('>HHI', data[p:p + 8])
        subs.append((pid, eid, base + off))
    best = None
    for pid, eid, so in subs:
        fmt = struct.unpack('>H', data[so:so + 2])[0]
        if fmt in (4, 12):
            best = (fmt, so)
            if fmt == 12:
                break
    if not best:
        return False
    fmt, so = best
    if fmt == 4:
        segX2 = struct.unpack('>H', data[so + 6:so + 8])[0]
        seg = segX2 // 2
        end = [struct.unpack('>H', data[so + 14 + 2 * i:so + 16 + 2 * i])[0] for i in range(seg)]
        start_off = so + 16 + segX2
        start = [struct.unpack('>H', data[start_off + 2 * i:start_off + 2 + 2 * i])[0] for i in range(seg)]
        for i in range(seg):
            if start[i] <= cp <= end[i]:
                return True
        return False
    else:
        ngroups = struct.unpack('>I', data[so + 12:so + 16])[0]
        for i in range(ngroups):
            p = so + 16 + i * 12
            s, e, _ = struct.unpack('>III', data[p:p + 12])
            if s <= cp <= e:
                return True
        return False

import os
fonts = [
    r'Assets\Resources\font\FZXKFW.TTF',
    r'Assets\Resources\font\PVZ\simhei.ttf',
    r'Assets\Resources\font\PVZ\simkai.ttf',
    r'Assets\Resources\font\PVZ\NotoSansHans-中.otf',
    r'Assets\Resources\font\PVZ\simfang.ttf',
    r'Assets\Resources\font\PVZ\方正粗黑宋简体.ttf',
    r'Assets\Resources\font\PVZ\方正艺黑简体.ttf',
    r'Assets\Resources\font\PVZ\方正卡通简体.ttf',
    r'Assets\Resources\font\PVZ\方正粗圆简体.TTF',
    r'Assets\Resources\font\simsun.ttc',
]
for f in fonts:
    if not os.path.exists(f):
        print('missing', f)
        continue
    data = open(f, 'rb').read()
    try:
        tables = read_sfnt(data)
        has = cmap_has(data, tables, 0x6D29)
        print('%-58s 洩(U+6D29): %s' % (os.path.basename(f), 'YES' if has else 'no'))
    except Exception as ex:
        print('%-58s ERROR %s' % (os.path.basename(f), ex))

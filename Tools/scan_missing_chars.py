import struct, os, re

def read_sfnt(data, off=0):
    if data[off:off + 4] == b'ttcf':
        first = struct.unpack('>I', data[off + 12:off + 16])[0]
        return read_sfnt(data, first)
    numTables = struct.unpack('>H', data[off + 4:off + 6])[0]
    tables = {}
    for i in range(numTables):
        p = off + 12 + i * 16
        tables[data[p:p + 4]] = struct.unpack('>II', data[p + 8:p + 16])
    return tables

def load_cps(path):
    data = open(path, 'rb').read()
    tables = read_sfnt(data)
    base, _ = tables[b'cmap']
    n = struct.unpack('>H', data[base + 2:base + 4])[0]
    out = set()
    for i in range(n):
        p = base + 4 + i * 8
        pid, eid, off = struct.unpack('>HHI', data[p:p + 8])
        so = base + off
        fmt = struct.unpack('>H', data[so:so + 2])[0]
        if fmt == 4:
            segX2 = struct.unpack('>H', data[so + 6:so + 8])[0]
            seg = segX2 // 2
            end = [struct.unpack('>H', data[so + 14 + 2 * k:so + 16 + 2 * k])[0] for k in range(seg)]
            so2 = so + 16 + segX2
            start = [struct.unpack('>H', data[so2 + 2 * k:so2 + 2 + 2 * k])[0] for k in range(seg)]
            for k in range(seg):
                if start[k] == 0xFFFF:
                    continue
                for c in range(start[k], end[k] + 1):
                    out.add(c)
        elif fmt == 12:
            ng = struct.unpack('>I', data[so + 12:so + 16])[0]
            for k in range(ng):
                p2 = so + 16 + k * 12
                s, e, _ = struct.unpack('>III', data[p2:p2 + 12])
                for c in range(s, e + 1):
                    out.add(c)
    return out

have = load_cps(r'Assets\Resources\font\FZXKFW.TTF')
print('FZXKFW glyphs:', len(have))

# 扫所有 .cs 里的中文字符串字面量
str_pat = re.compile(r'"([^"\\\n]*(?:\\.[^"\\\n]*)*)"')
missing = {}
for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        q = os.path.join(dp, f)
        b = open(q, 'rb').read()
        s = None
        for e in ('utf-8-sig', 'gb18030'):
            try:
                s = b.decode(e); break
            except Exception:
                pass
        if s is None:
            continue
        for m in str_pat.finditer(s):
            lit = m.group(1)
            if not any('\u4e00' <= c <= '\u9fff' for c in lit):
                continue
            for c in lit:
                if ord(c) > 127 and ord(c) not in have:
                    key = c
                    missing.setdefault(key, set()).add((os.path.basename(q), lit[:30]))

print('missing CJK chars in .cs string literals:', len(missing))
for c, where in sorted(missing.items(), key=lambda x: -len(x[1]))[:40]:
    files = sorted(set(w[0] for w in where))
    print('  %s U+%04X  x%d  %s' % (c, ord(c), len(where), ', '.join(files[:4])))

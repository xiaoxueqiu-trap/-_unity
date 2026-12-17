import struct, os, re

# ---- 简易 TTF cmap 查询 ----
def read_sfnt(data, off=0):
    tag = data[off:off + 4]
    if tag == b'ttcf':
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

def cps_of(data, tables):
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
            start_off = so + 16 + segX2
            start = [struct.unpack('>H', data[start_off + 2 * k:start_off + 2 + 2 * k])[0] for k in range(seg)]
            for k in range(seg):
                if start[k] == 0xFFFF:
                    continue
                for c in range(start[k], end[k] + 1):
                    out.add(c)
        elif fmt == 12:
            ngroups = struct.unpack('>I', data[so + 12:so + 16])[0]
            for k in range(ngroups):
                p2 = so + 16 + k * 12
                s, e, _ = struct.unpack('>III', data[p2:p2 + 12])
                for c in range(s, e + 1):
                    out.add(c)
    return out

fzx = r'Assets\Resources\font\FZXKFW.TTF'
data = open(fzx, 'rb').read()
tables = read_sfnt(data)
have = cps_of(data, tables)
print('FZXKFW.TTF glyph count:', len(have))

s = '神具「洩矢的铁轮」'
missing = [c for c in s if ord(c) not in have]
print('string:', s)
print('missing chars:', ['%s(U+%04X)' % (c, ord(c)) for c in missing])

for c in '泄泪涙洩矢铁轮':
    print('  %s U+%04X : %s' % (c, ord(c), 'YES' if ord(c) in have else 'no'))

# ---- 找 FZXKFW SDF 字体资源 ----
print()
for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if not f.endswith('.asset'):
            continue
        q = os.path.join(dp, f)
        try:
            t = open(q, encoding='utf-8', errors='ignore').read()
        except Exception:
            continue
        if 'm_CharacterTable' in t and 'FZXKFW' in t and 'm_SourceFontFile' in t:
            m = re.search(r'm_Name: (.*)', t)
            print('font asset:', q, '|', m.group(1).strip() if m else f)
            for key in ('m_AtlasPopulationMode', 'm_IsMultiAtlasTexturesEnabled', 'm_AtlasWidth', 'm_AtlasHeight', 'm_FallbackFontAssetTable'):
                mm = re.search(re.escape(key) + r':\s*(.*)', t)
                if mm:
                    print('   %-32s %s' % (key, mm.group(1).strip()[:80]))
            src = re.search(r'm_SourceFontFile: \{fileID: (\d+), guid: (\w+)', t)
            print('   source font guid:', src.group(2) if src else '?')

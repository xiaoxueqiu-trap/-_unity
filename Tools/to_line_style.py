import os

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e, b[:3] == b'\xef\xbb\xbf'
        except Exception:
            pass
    return None, None, False

def write(p, s, enc, bom):
    d = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
    if bom and enc == 'utf-8-sig':
        d = b'\xef\xbb\xbf' + d
    open(p, 'wb').write(d)

def find(n):
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if n in fs:
            return os.path.join(dp, n)
    return None

# 1) Event_fightcontrol 改用 terrain_info.line_style
p = find('Event_fightcontrol.cs')
s, enc, bom = read(p)
crlf = '\r\n' in s
t = s.replace('\r\n', '\n').replace('\r', '\n')
old1 = ('                    if(global.fight_data.每行特殊类型.Length >= line_now)\n'
        '                        a.is_in_waterline = global.fight_data.每行特殊类型[line_now - 1] == 1;')
new1 = ('                    if (global.terrain != null && global.terrain.terrain_infos != null &&\n'
        '                        line_now - 1 >= 0 && line_now - 1 < global.terrain.terrain_infos.Length)\n'
        '                        a.is_in_waterline = global.terrain.terrain_infos[line_now - 1].line_style == 1;')
assert t.count(old1) == 1, ('old1', t.count(old1))
t = t.replace(old1, new1, 1)
old2 = ('        var types = global.fight_data != null ? global.fight_data.每行特殊类型 : null;\n'
        '        if (types == null || row - 1 < 0 || row - 1 >= types.Length)\n'
        '            return 0;\n'
        '        return types[row - 1];')
new2 = ('        if (global.terrain == null || global.terrain.terrain_infos == null)\n'
        '            return 0;\n'
        '        if (row - 1 < 0 || row - 1 >= global.terrain.terrain_infos.Length)\n'
        '            return 0;\n'
        '        return global.terrain.terrain_infos[row - 1].line_style;')
assert t.count(old2) == 1, ('old2', t.count(old2))
t = t.replace(old2, new2, 1)
write(p, t.replace('\n', '\r\n') if crlf else t, enc, bom)
print('fightcontrol ok')

# 2) Fight_data 删除 每行特殊类型 / 行数
p = find('Fight_data.cs')
s, enc, bom = read(p)
crlf = '\r\n' in s
t = s.replace('\r\n', '\n').replace('\r', '\n')
L = t.split('\n')
L2 = []
for l in L:
    if '每行特殊类型' in l:
        continue
    if 'public int 行数 =>' in l:
        continue
    if '由每行特殊类型的长度决定' in l:
        continue
    L2.append(l)
t = '\n'.join(L2)
write(p, t.replace('\n', '\r\n') if crlf else t, enc, bom)
print('Fight_data cleaned, lines', len(L) - len(L2))

import os, re, shutil

def read(p):
    b = open(p, 'rb').read()
    bom = b[:3] == b'\xef\xbb\xbf'
    try:
        s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
    except Exception:
        s = b.decode('gb18030'); enc = 'gb18030'
    sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
    return s.replace('\r\n', '\n').replace('\r', '\n'), enc, bom, sep

def write(p, t, enc, bom, sep):
    d = t.replace('\n', sep).encode('gb18030' if enc == 'gb18030' else 'utf-8')
    if bom and enc == 'utf-8-sig':
        d = b'\xef\xbb\xbf' + d
    open(p, 'wb').write(d)

# 不包含：Event_lianzou.cs（boss1 生成的僵尸）、Event_boss_bean.cs（早苗 skill1 的五谷丰登米弹）
names = [
    'Event_boss1_bayunchen.cs', 'Event_boss1_bayunlan.cs', 'Event_boss1_fenshouji.cs',
    'Event_boss1_jinzhitongxing.cs', 'Event_boss1_lieche.cs', 'Event_boss1_yaomen.cs',
    'Event_boss1_youyouzi.cs', 'Event_boss1_zhenxie.cs', 'Event_boss1hudie.cs',
    'Event_boss1noyangguang.cs', 'Event_boss2star.cs', 'Event_boss3bottle.cs',
    'Event_boss3star.cs', 'Event_boss4chahuo.cs', 'Event_boss4huan.cs',
    'Event_boss4huodan.cs', 'Event_boss4pressmoon.cs', 'Event_boss4qufang.cs',
    'Event_boss4qufangfire.cs', 'Event_boss4throwmoon.cs', 'Event_boss5paopao.cs',
    'Event_boss9feidao.cs', 'Event_boss10_heidong.cs', 'Event_boss10_laiwanting.cs',
    'Event_boss10_zhongbiao.cs', 'Event_boss10baobao.cs', 'Event_boss10hongmeiling.cs',
    'Event_boss10paqiuli.cs', 'Event_boss10star.cs', 'Event_daozhong_star.cs',
    'Event_mopao.cs',
]

bak = r'Tools\BeforeBossHelperSoundPriority20'
os.makedirs(bak, exist_ok=True)
total = 0
for nm in names:
    p = None
    for dp, dn, fs in os.walk('Assets'):
        if nm in fs:
            p = os.path.join(dp, nm); break
    if not p:
        print('missing', nm); continue
    t, enc, bom, sep = read(p)
    if not os.path.exists(os.path.join(bak, nm)):
        shutil.copy2(p, os.path.join(bak, nm))
    inserts = []
    for m in re.finditer(r'GameWorld\.sound_play\s*\(', t):
        pstart = t.index('(', m.start())
        depth = 0
        i = pstart
        while i < len(t):
            c = t[i]
            if c == '/' and i + 1 < len(t) and t[i + 1] == '/':
                nl = t.find('\n', i); i = nl if nl >= 0 else len(t); continue
            if c == '/' and i + 1 < len(t) and t[i + 1] == '*':
                end = t.find('*/', i + 2); i = end + 2 if end >= 0 else len(t); continue
            if c == '"':
                i += 1
                while i < len(t):
                    if t[i] == '\\': i += 2; continue
                    if t[i] == '"': break
                    i += 1
                i += 1; continue
            if c == "'":
                i += 1
                while i < len(t):
                    if t[i] == '\\': i += 2; continue
                    if t[i] == "'": break
                    i += 1
                i += 1; continue
            if c == '(':
                depth += 1
            elif c == ')':
                depth -= 1
                if depth == 0:
                    break
            i += 1
        inner = t[pstart + 1:i]
        d = 0; commas = 0; j = 0
        while j < len(inner):
            c = inner[j]
            if c == '"':
                j += 1
                while j < len(inner):
                    if inner[j] == '\\': j += 2; continue
                    if inner[j] == '"': break
                    j += 1
            elif c in '([{': d += 1
            elif c in ')]}': d -= 1
            elif c == ',' and d == 0: commas += 1
            j += 1
        if commas not in (0, 1):
            print('  >1 arg call in', nm, ':', inner.strip()[:80])
            continue
        if commas == 1:
            print('  already has 2nd arg in', nm, ':', inner.strip()[:80])
            continue
        inserts.append(i)
    for i in reversed(inserts):
        t = t[:i] + ', 0' + t[i:]
    assert t.count('{') == t.count('}'), nm
    write(p, t, enc, bom, sep)
    total += len(inserts)
    print('%-30s %2d calls' % (nm, len(inserts)))
print('files', len(names), 'calls', total)

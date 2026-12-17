import re, os

LOG = r'C:\Users\Lenovo\AppData\Local\Unity\Editor\Editor.log'
data = open(LOG, 'r', encoding='utf-8', errors='replace').read().split('\n')
last = max([i for i, l in enumerate(data) if 'Csc Library/Bee' in l] or [0])

# 只取 "Event_partical 未包含 anim_name" 的这些行
targets = []
for l in data[last:]:
    if 'error CS1061' in l and 'anim_name' in l and 'Event_partical' in l:
        m = re.match(r'(Assets\\[^\s]+\.cs)\((\d+),', l.strip())
        if m:
            targets.append((m.group(1), int(m.group(2))))

print('targets:', len(targets))

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e, b[:3] == b'\xef\xbb\xbf'
        except Exception:
            pass
    raise RuntimeError('decode ' + p)

def write(p, s, enc, bom):
    d = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
    if bom and enc == 'utf-8-sig':
        d = b'\xef\xbb\xbf' + d
    open(p, 'wb').write(d)

by_file = {}
for f, ln in targets:
    by_file.setdefault(f, set()).add(ln)

total = 0
for f, lines in by_file.items():
    p = f.replace('\\', os.sep)
    if not os.path.exists(p):
        print('MISSING', p); continue
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    L = s.split(nl)
    for ln in lines:
        i = ln - 1
        if not (0 <= i < len(L)):
            print('LINE OOR', p, ln); continue
        old = L[i]
        new = re.sub(r'anim_name\s*=\s*("[^"]*")\s*;', r'Play(\1);', old)
        if new != old:
            L[i] = new
            total += 1
        else:
            print('NO MATCH', p, ln, old.strip()[:100])
    write(p, nl.join(L), enc, bom)
    print('patched', os.path.basename(p), len(lines))

print('total lines changed:', total)

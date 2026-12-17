import os

CH = '\u6d29'   # 涙

def decode(b):
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass
    return None

hits = []
for root in ('Assets', 'ProjectSettings', 'Packages'):
    if not os.path.isdir(root):
        continue
    for dp, dn, fs in os.walk(root):
        for f in fs:
            q = os.path.join(dp, f)
            try:
                b = open(q, 'rb').read()
            except Exception:
                continue
            s = decode(b)
            if s is None:
                continue
            if CH in s:
                for i, l in enumerate(s.replace('\r', '').split('\n')):
                    if CH in l:
                        hits.append((q, i + 1, l.strip()[:140]))
                        break

for q, ln, txt in hits:
    print('%s:%d %s' % (q, ln, txt))
print('total', len(hits))

import os

CH = '\u6d29'   # 涙

def decodings(b):
    out = []
    for e in ('utf-8-sig', 'utf-8', 'gb18030'):
        try:
            out.append((e, b.decode(e)))
        except Exception:
            pass
    return out

hits = []
exts = ('.cs', '.asset', '.prefab', '.unity', '.txt', '.json', '.anim', '.controller', '.csv', '.txt')
for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if not f.endswith(exts):
            continue
        q = os.path.join(dp, f)
        try:
            b = open(q, 'rb').read()
        except Exception:
            continue
        for enc, s in decodings(b):
            if CH in s:
                # 打印上下文
                idx = s.find(CH)
                ctx = s[max(0, idx - 40): idx + 40].replace('\r', ' ').replace('\n', ' ')
                hits.append((q, enc, ctx))
                break

for q, enc, ctx in hits:
    print('%-72s [%s] %s' % (q, enc, ctx))
print('total', len(hits))

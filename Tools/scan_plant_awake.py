import os, re

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass

def block(t, m):
    ob = t.index('{', m.end())
    depth = 0
    for k in range(ob, len(t)):
        if t[k] == '{':
            depth += 1
        elif t[k] == '}':
            depth -= 1
            if depth == 0:
                return m.start(), ob, k + 1
    raise Exception('brace mismatch')

root = r'Assets\Resources\物体\植物'
SIG = re.compile(r'[ \t]*(?:protected|public|private)[ \t]+override[ \t]+void[ \t]+Awake[ \t]*\([ \t]*\)')
variants = {}
for dp, dn, fs in os.walk(root):
    for f in sorted(fs):
        if not f.endswith('.cs'):
            continue
        t = read(os.path.join(dp, f)).replace('\r\n', '\n').replace('\r', '\n')
        m = SIG.search(t)
        if not m:
            continue
        s0, ob, end = block(t, m)
        body = t[ob + 1:end - 1]
        body = body.replace('base.Awake();', '')
        sig = re.sub(r'\s+', '', body)
        variants.setdefault(sig, []).append(f)

for i, (body, files) in enumerate(variants.items()):
    print('==== variant %d: %d files: %s' % (i, len(files), files[:6]))
    print(body[:900])
    print()

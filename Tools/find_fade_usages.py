import os, re

pat = re.compile(r'_Fade')
test = re.compile(r'"_Fade"')
for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if not (f.endswith('.cs') or f.endswith('.shader') or f.endswith('.mat') or f.endswith('.prefab') or f.endswith('.unity')):
            continue
        p = os.path.join(dp, f)
        b = open(p, 'rb').read()
        s = None
        for e in ('utf-8-sig', 'gb18030'):
            try:
                s = b.decode(e); break
            except Exception:
                pass
        if s is None:
            try:
                s = b.decode('utf-8', 'ignore')
            except Exception:
                continue
        hits = [(i + 1, l.strip()[:130]) for i, l in enumerate(s.replace(chr(13), '').split(chr(10))) if '_Fade' in l]
        if hits:
            print('=' * 80)
            print(p, len(hits))
            for ln, txt in hits[:12]:
                print('   %4d %s' % (ln, txt))

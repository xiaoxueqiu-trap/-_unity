import os, re

pat = re.compile(r'"\s*_Fade\s*"')
for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if not (f.endswith('.cs') or f.endswith('.shader') or f.endswith('.mat')):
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
            continue
        if pat.search(s) or ('_Fade' in s and f.endswith('.shader')):
            print('=' * 70)
            print(p)
            for i, l in enumerate(s.replace(chr(13), '').split(chr(10))):
                if '_Fade' in l:
                    print('   %4d %s' % (i + 1, l.strip()[:120]))

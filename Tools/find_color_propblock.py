import os, re

pat = re.compile(r'SetColor\s*\(\s*"_Color"')
pat2 = re.compile(r'SetColor\s*\(\s*"_Fade"')
for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if not f.endswith('.cs'):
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
        for i, l in enumerate(s.replace(chr(13), '').split(chr(10))):
            if pat.search(l) or pat2.search(l):
                print('%-58s %4d %s' % (p, i + 1, l.strip()[:110]))

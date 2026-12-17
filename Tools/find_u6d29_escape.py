import os, re

pat = re.compile(r'6[Dd]29')

for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if not f.endswith(('.cs', '.asset', '.prefab', '.unity', '.txt', '.json', '.bytes', '.csv', '.xml')):
            continue
        q = os.path.join(dp, f)
        try:
            b = open(q, 'rb').read()
        except Exception:
            continue
        try:
            s = b.decode('utf-8-sig')
        except Exception:
            try:
                s = b.decode('gb18030')
            except Exception:
                continue
        for i, l in enumerate(s.replace('\r', '').split('\n')):
            if pat.search(l) and ('\\u' in l or 'char' in l or '0x' in l):
                print('%s:%d %s' % (q, i + 1, l.strip()[:160]))

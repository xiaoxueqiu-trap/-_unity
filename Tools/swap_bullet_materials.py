import glob, re

HUNSE = '{fileID: 2100000, guid: b60396f948e65bc4ab6ac1506de124ae, type: 2}'
files = sorted(glob.glob('Assets/Resources/物体/子弹/**/*.prefab', recursive=True))
total = 0
for p in files:
    raw = open(p, 'rb').read()
    s = raw.decode('utf-8', 'surrogateescape')
    nl = '\r\n' if '\r\n' in s else '\n'

    def repl(m):
        global total
        body = m.group(1)
        lines = body.split(nl)
        out = []
        for ln in lines:
            if ln.strip().startswith('- {fileID:') and 'guid:' in ln:
                indent = ln[:len(ln) - len(ln.lstrip())]
                out.append(indent + '- ' + HUNSE)
                total += 1
            else:
                out.append(ln)
        return 'm_Materials:' + nl + nl.join(out)

    s2 = re.sub(r'm_Materials:' + re.escape(nl) + r'((?:  - .*' + re.escape(nl) + r')+)', repl, s)
    if s2 != s:
        open(p, 'wb').write(s2.encode('utf-8', 'surrogateescape'))
        print('updated', p)
print('material entries replaced:', total)

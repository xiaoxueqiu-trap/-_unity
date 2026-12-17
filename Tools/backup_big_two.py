import os, re, shutil

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e, b[:3] == b'\xef\xbb\xbf'
        except Exception:
            pass
    return None, None, False

bak = r'Tools\Pilot_backup'
names = ['Event_zombieboom', 'Event_boss8fuhuopartical']
files = []
for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        q = os.path.join(dp, f)
        s, enc, bom = read(q)
        if s is None:
            continue
        if any(('GetComponent<' + n + '>') in s for n in names):
            files.append(q)
# 类文件本身
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if f[:-3] in names and f.endswith('.cs'):
            files.append(os.path.join(dp, f))
files = sorted(set(files))
print('involved files:', len(files))
for q in files:
    dest = os.path.join(bak, os.path.relpath(q, 'Assets\\Resources'))
    os.makedirs(os.path.dirname(dest), exist_ok=True)
    shutil.copy2(q, dest)
print('backed up')

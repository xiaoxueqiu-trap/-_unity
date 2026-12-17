import os, re

files = ['Event_luzhang.cs', 'Event_pujiang.cs', 'Event_tiemen.cs', 'Event_tiemenluzhang.cs']
str_pat = re.compile(r'"([^"\\\n]*(?:\\.[^"\\\n]*)*)"')

for name in files:
    p = None
    for dp, dn, fs in os.walk('Assets'):
        if name in fs:
            p = os.path.join(dp, name); break
    if not p:
        print('missing', name); continue
    b = open(p, 'rb').read()
    s = None
    enc = None
    for e in ('utf-8-sig', 'gb18030'):
        try:
            s = b.decode(e); enc = e; break
        except Exception:
            pass
    print('=' * 26, name, '| encoding:', enc)
    for m in str_pat.finditer(s):
        lit = m.group(1)
        if any(ord(c) in (0xFFFD, 0x04B5) for c in lit):
            print('   bad literal: %r' % lit)
            print('   bytes     :', lit.encode(enc or 'utf-8', errors='replace')[:60])

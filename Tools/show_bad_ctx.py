import os, re

for name in ['Event_pujiang.cs']:
    p = None
    for dp, dn, fs in os.walk('Assets'):
        if name in fs:
            p = os.path.join(dp, name); break
    b = open(p, 'rb').read()
    s = b.decode('utf-8-sig')
    L = s.replace('\r', '').split('\n')
    for i, l in enumerate(L):
        if '\ufffd' in l or '\u04b5' in l:
            for k in range(max(0, i - 4), min(len(L), i + 4)):
                print('%4d %s' % (k + 1, L[k][:150]))
            print('---')

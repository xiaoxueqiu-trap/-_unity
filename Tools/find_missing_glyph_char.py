import os, re

CH = '\u6d29'          # 涙
ESC = '\\u6D29'
ESC_L = '\\u6d29'
GBK = CH.encode('gb18030')

hits = []
for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if not f.endswith(('.prefab', '.asset', '.unity', '.cs', '.txt', '.json', '.anim', '.controller', '.mat')):
            continue
        q = os.path.join(dp, f)
        try:
            b = open(q, 'rb').read()
        except Exception:
            continue
        found = []
        # 直接 UTF-8 中文
        if CH.encode('utf-8') in b:
            found.append('utf8')
        if ESC.encode('ascii') in b or ESC_L.encode('ascii') in b:
            found.append('escaped')
        if GBK in b:
            found.append('gbk')
        if found:
            hits.append((q, found))

for q, how in hits:
    print('%-70s %s' % (q, ','.join(how)))
print('total', len(hits))

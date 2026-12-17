import os, re

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass

root = r'Assets\Resources\物体\植物'

def method_span(t, sig_re):
    m = re.search(sig_re, t)
    if not m:
        return None
    ob = t.index('{', m.end())
    depth = 0
    for k in range(ob, len(t)):
        if t[k] == '{':
            depth += 1
        elif t[k] == '}':
            depth -= 1
            if depth == 0:
                return (m.start(), ob, k)
    raise Exception('brace')

for f in sorted(os.listdir(root)):
    if not f.endswith('.cs') or f == 'plantparent.cs':
        continue
    s = read(os.path.join(root, f))
    t = s.replace('\r\n', '\n').replace('\r', '\n')
    cls = re.findall(r'\bclass\s+(\w+)\s*:\s*(\w+)', t)
    on_en = method_span(t, r'protected\s+override\s+void\s+OnEnable\s*\(\s*\)')
    on_st = method_span(t, r'protected\s+override\s+void\s+On_Start_Init\s*\(\s*\)')
    body = t[on_st[1]:on_st[2]] if on_st else ''
    has = '//绘制' in body
    n = body.count('//绘制')
    print('%-30s cls=%-24s OnEnable=%s OnStart=%s drawMarks=%d' % (
        f, cls[:1], 'Y' if on_en else '-', 'Y' if on_st else '-', n))

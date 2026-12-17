import os, re

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e, b[:3] == b'\xef\xbb\xbf'
        except Exception:
            pass
    raise RuntimeError('decode ' + p)

def write(p, s, enc, bom):
    d = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
    if bom and enc == 'utf-8-sig':
        d = b'\xef\xbb\xbf' + d
    open(p, 'wb').write(d)

def remove_support_block(path):
    s, enc, bom = read(path)
    nl = '\r\n' if '\r\n' in s else '\n'
    L = s.split(nl)
    idx = None
    for i, l in enumerate(L):
        if 'SystemInfo.supportsRenderTextures' in l and not l.strip().startswith('//'):
            idx = i
            break
    if idx is None:
        return 'not-found'
    # 找到 if 行的 '{'
    j = idx
    while j < len(L) and '{' not in L[j]:
        j += 1
    if j >= len(L):
        return 'no-brace'
    depth = 0
    end = None
    for k in range(j, len(L)):
        depth += L[k].count('{') - L[k].count('}')
        if depth == 0:
            end = k
            break
    if end is None:
        return 'no-close'
    out = L[:idx] + L[end + 1:]
    # 去掉紧跟的一行空行，保持紧凑
    if idx < len(out) and out[idx].strip() == '':
        del out[idx]
    write(path, nl.join(out), enc, bom)
    return 'removed lines %d-%d' % (idx + 1, end + 1)

base = r'Assets\100BestEffectPack\Standard Assets\Effects\ImageEffects\Scripts'
for f in ['Blur.cs', 'ContrastStretch.cs', 'ImageEffectBase.cs', 'NoiseAndScratches.cs', 'PostEffectsBase.cs']:
    p = os.path.join(base, f)
    print(f, '->', remove_support_block(p))

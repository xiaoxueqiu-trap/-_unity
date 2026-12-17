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

EFFECTS = r'Assets\100BestEffectPack\Standard Assets\Effects\ImageEffects\Scripts'

# ---- 1) 删掉 MarkRestoreExpected() 空调用 ----
mark_files = ['Bloom.cs', 'DepthOfField.cs', 'MotionBlur.cs', 'Tonemapping.cs']
for f in mark_files:
    p = os.path.join(EFFECTS, f)
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    L = s.split(nl)
    out = [l for l in L if 'MarkRestoreExpected(' not in l]
    write(p, nl.join(out), enc, bom)
    print('MarkRestoreExpected removed:', f, len(L) - len(out))

# ---- 2) SystemInfo.supportsImageEffects -> supportsRenderTextures ----
sup_files = ['Blur.cs', 'ContrastStretch.cs', 'ImageEffectBase.cs', 'NoiseAndScratches.cs',
             'PostEffectsBase.cs', 'ScreenSpaceAmbientOcclusion.cs']
for f in sup_files:
    p = os.path.join(EFFECTS, f)
    if not os.path.exists(p):
        continue
    s, enc, bom = read(p)
    n = s.count('SystemInfo.supportsImageEffects')
    if n:
        s = s.replace('SystemInfo.supportsImageEffects', 'SystemInfo.supportsRenderTextures')
        write(p, s, enc, bom)
    print('supportsImageEffects -> supportsRenderTextures:', f, n)

# ---- 3) gaosi.cs：cameraColorTargetHandle + cmd.Blit ----
p = r'Assets\Resources\测试\gaosi.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
L = s.split(nl)
n1 = n2 = 0
for i, l in enumerate(L):
    if 'cameraColorTarget' in l and 'cameraColorTargetHandle' not in l:
        L[i] = l.replace('cameraColorTarget', 'cameraColorTargetHandle'); n1 += 1
    m = re.match(r'(\s*)Blit\(cmd,\s*(.+)\);(\s*)$', l)
    if m:
        L[i] = m.group(1) + 'cmd.Blit(' + m.group(2) + ');' + m.group(3); n2 += 1
write(p, nl.join(L), enc, bom)
print('gaosi: cameraColorTargetHandle', n1, 'cmd.Blit', n2)

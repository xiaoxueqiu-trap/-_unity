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

# ---------- 1) shader：删掉 _Fade ----------
p = r'Assets\Resources\着色器\sha_hunse.shader'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'

s = s.replace('        _Fade ("Fade ", Range(0,1)) = 1.0' + nl, '', 1)
s = s.replace('            float _Fade;' + nl, '', 1)
s = s.replace('// ===== 透明度：_Color.a 和 _Fade，RGB 与 A 必须同步乘 =====',
              '// ===== 透明度：_Color.a（SpriteRenderer.color 的 alpha 已在上方乘进 col），RGB 与 A 必须同步乘 =====', 1)
s = s.replace('float fade = _Color.a * _Fade;', 'float fade = _Color.a;', 1)
assert '_Fade' not in s, 'shader still has _Fade'
write(p, s, enc, bom)
print('shader: _Fade removed; braces', s.count('{'), s.count('}'))

# ---------- 2) mat_hunse.mat：删掉序列化的 _Fade ----------
p = r'Assets\Resources\着色器\mat_hunse.mat'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
before = s.count('_Fade')
s = re.sub(r'\s*- _Fade: [^\r\n]*\r?\n', nl, s, count=1)
write(p, s, enc, bom)
print('mat: _Fade removed', before, '->', s.count('_Fade'))

# ---------- 3) 两个脚本：_Fade -> SpriteRenderer.color 的 alpha ----------
for p in [r'Assets\Resources\物体\植物\Event_heye.cs', r'Assets\Resources\物体\植物\Event_longqiujun.cs']:
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    L = s.split(nl)
    out = []
    inserted = 0
    for l in L:
        if re.search(r'_propBlock\.SetFloat\("_Fade",', l):
            continue  # 删掉 _Fade 设置
        if l.strip() == '_renderer.SetPropertyBlock(_propBlock);':
            indent = l[:len(l) - len(l.lstrip())]
            out.append(indent + '//透明度改由 SpriteRenderer.color 控制（shader 已不再使用 _Fade）')
            out.append(indent + '_renderer.color = new Color(_renderer.color.r, _renderer.color.g, _renderer.color.b, longqiujun_skill ? 0.5f : 1f);')
            inserted += 1
        out.append(l)
    s2 = nl.join(out)
    write(p, s2, enc, bom)
    print('patched', os.path.basename(p), 'inserted', inserted, 'braces', s2.count('{'), s2.count('}'))

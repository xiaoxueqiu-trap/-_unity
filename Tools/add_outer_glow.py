import re

SH = r'Assets\TextMesh Pro\Shaders\TMP_SDF-TextGlow.shader'
MAT = r'Assets\Resources\着色器\mat_text_glow.mat'

# ---------- 1) shader：把 underlay 也强制打开（underlay 才能做真正的外发光） ----------
s = open(SH, encoding='utf-8-sig').read()
nl = '\r\n' if '\r\n' in s else '\n'
print('before:', s.count('#if UNDERLAY_ON'), s.count('#if UNDERLAY_INNER'), s.count('#if (UNDERLAY_ON || UNDERLAY_INNER)'))

s = s.replace('#if UNDERLAY_ON', '#if 1', 1)
s = s.replace('#if UNDERLAY_INNER', '#if 0', 1)
s = s.replace('#if (UNDERLAY_ON || UNDERLAY_INNER)', '#if 1')
s = s.replace('// _GlowColor / _GlowOuter / _GlowPower / _GlowOffset 控制蓝色外发光；不需要勾选 GLOW_ON，始终生效',
              '// 外发光：GLOW + UNDERLAY 都强制开启（不需要材质关键字）\n'
              '// _UnderlayColor/_UnderlayDilate/_UnderlaySoftness = 外发光颜色/范围/柔和度；_GlowColor/_GlowOuter/_GlowPower = 内圈亮边'.replace('\n', nl))
open(SH, 'w', encoding='utf-8-sig', newline='').write(s)
print('after :', s.count('#if UNDERLAY_ON'), s.count('#if UNDERLAY_INNER'), s.count('#if (UNDERLAY_ON || UNDERLAY_INNER)'))

# ---------- 2) 材质：underlay 当外发光用 ----------
m = open(MAT, encoding='utf-8').read()
def setval(text, key, val):
    new, n = re.subn(r'- ' + key + r': [-\d.]+', '- ' + key + ': ' + val, text, count=1)
    assert n == 1, ('missing', key)
    return new

m = re.sub(r'- _UnderlayColor: \{[^}]*\}', '- _UnderlayColor: {r: 1, g: 1, b: 1, a: 0.75}', m, count=1)
m = setval(m, '_UnderlayDilate', '0.45')
m = setval(m, '_UnderlaySoftness', '0.9')
m = setval(m, '_UnderlayOffsetX', '0')
m = setval(m, '_UnderlayOffsetY', '0')
m = setval(m, '_GlowOuter', '0.35')
m = setval(m, '_GlowPower', '0.5')
open(MAT, 'w', encoding='utf-8', newline='').write(m)

for k in ['_UnderlayColor', '_UnderlayDilate', '_UnderlaySoftness', '_GlowColor', '_GlowOuter', '_GlowPower']:
    mm = re.search(r'- ' + k + r': [^\n]*', m)
    print(k, '->', mm.group(0) if mm else 'NONE')

import os, re, glob

NL = chr(13) + chr(10)
BULLET_DIR = r'Assets\Resources\物体\子弹'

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

GUARD = 'if (global.is_shiting) return;   //时停：子弹冻结，不移动/不旋转/不播动画'

# ---------- 1) shootbulletparent：Update 冻结 + rotation_set 冻结 + Animator 暂停 ----------
p = os.path.join(BULLET_DIR, 'shootbulletparent.cs')
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
L = s.split(nl)

# 1.1 Update 里 gray 之后插入冻结
for i, l in enumerate(L):
    if l.strip() == 'shiting_gray_update();':
        L.insert(i + 1, '        ' + GUARD)
        break

# 1.2 rotation_set 冻结
for i, l in enumerate(L):
    if l.strip().startswith('protected float rotation_set('):
        # 找到方法体 '{' 行
        j = i
        while j < len(L) and '{' not in L[j]:
            j += 1
        L.insert(j + 1, '        if (global.is_shiting) return transform.eulerAngles.z;   //时停不旋转')
        break
s = nl.join(L)

# 1.3 Animator 暂停：在 shiting_gray_update 里加
m = re.search(r'(protected void shiting_gray_update\(\)\r?\n\s*\{\r?\n)', s)
if m:
    insert = (m.group(1) +
              '        //时停：有 Animator 的子弹暂停动画' + nl +
              '        if (_shiting_animators == null)' + nl +
              '            _shiting_animators = GetComponentsInChildren<Animator>(true);' + nl +
              '        for (int i = 0; i < _shiting_animators.Length; i++)' + nl +
              '        {' + nl +
              '            if (_shiting_animators[i] != null)' + nl +
              '                _shiting_animators[i].speed = global.is_shiting ? 0f : 1f;' + nl +
              '        }' + nl)
    s = s.replace(m.group(1), insert, 1)
    s = s.replace('    private SpriteRenderer[] _shiting_srs;' + nl,
                  '    private SpriteRenderer[] _shiting_srs;' + nl +
                  '    private Animator[] _shiting_animators;' + nl, 1)
write(p, s, enc, bom)
print('patched shootbulletparent')

# ---------- 2) throwbulletparent：同样处理 ----------
p = os.path.join(BULLET_DIR, 'throwbulletparent.cs')
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'
L = s.split(nl)
for i, l in enumerate(L):
    if l.strip() == 'shiting_gray_update();':
        L.insert(i + 1, '        ' + GUARD)
        break
s = nl.join(L)
m = re.search(r'(protected void shiting_gray_update\(\)\r?\n\s*\{\r?\n)', s)
if m:
    insert = (m.group(1) +
              '        //时停：有 Animator 的子弹暂停动画' + nl +
              '        if (_shiting_animators == null)' + nl +
              '            _shiting_animators = GetComponentsInChildren<Animator>(true);' + nl +
              '        for (int i = 0; i < _shiting_animators.Length; i++)' + nl +
              '        {' + nl +
              '            if (_shiting_animators[i] != null)' + nl +
              '                _shiting_animators[i].speed = global.is_shiting ? 0f : 1f;' + nl +
              '        }' + nl)
    s = s.replace(m.group(1), insert, 1)
    s = s.replace('    private SpriteRenderer[] _shiting_srs;' + nl,
                  '    private SpriteRenderer[] _shiting_srs;' + nl +
                  '    private Animator[] _shiting_animators;' + nl, 1)
write(p, s, enc, bom)
print('patched throwbulletparent')

# ---------- 3) 各子弹子类：base.Update() 之后冻结 ----------
subs = ['Event_baozi.cs', 'Event_basketball.cs', 'Event_bean.cs', 'Event_boss_bean.cs',
        'Event_butter.cs', 'Event_corn.cs', 'Event_jianci_bullet.cs', 'Event_juanxincai.cs',
        'Event_melom.cs', 'Event_star.cs', 'Event_wintermelom.cs']
for f in subs:
    p = os.path.join(BULLET_DIR, f)
    if not os.path.exists(p):
        print('missing', f); continue
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    L = s.split(nl)
    done = False
    for i, l in enumerate(L):
        if l.strip() == 'base.Update();':
            indent = l[:len(l) - len(l.lstrip())]
            L.insert(i + 1, '')
            L.insert(i + 1, indent + GUARD)
            done = True
            break
    s = nl.join(L)
    write(p, s, enc, bom)
    print(('patched ' if done else 'NO base.Update '), f)

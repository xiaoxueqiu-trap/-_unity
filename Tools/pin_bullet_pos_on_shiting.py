import os

NL = chr(13) + chr(10)
ROOT = r'Assets\Resources\物体\子弹'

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

FIELDS = ('    //时停：冻结瞬间的位置快照，防止任何东西在时停中把子弹挪走' + NL +
          '    private bool _shiting_pos_cached = false;' + NL +
          '    private Vector3 _shiting_main_pos;' + NL +
          '    private Vector3 _shiting_root_pos;' + NL)

PINS = ('        if (global.is_shiting > 0)' + NL +
        '        {' + NL +
        '            if (!_shiting_pos_cached)' + NL +
        '            {' + NL +
        '                _shiting_pos_cached = true;' + NL +
        '                _shiting_main_pos = main.localPosition;' + NL +
        '                _shiting_root_pos = transform.position;' + NL +
        '            }' + NL +
        '            main.localPosition = _shiting_main_pos;' + NL +
        '            transform.position = _shiting_root_pos;' + NL +
        '            return;   //时停：位置/旋转/动画冻结，碰撞在子类里照常' + NL +
        '        }' + NL +
        '        _shiting_pos_cached = false;' + NL)

OLD_GUARD = 'if (global.is_shiting > 0) return;   //时停：子弹冻结，不移动/不旋转/不播动画'

for f in ['shootbulletparent.cs', 'throwbulletparent.cs']:
    p = os.path.join(ROOT, f)
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    flds = FIELDS.replace(NL, nl)
    pins = PINS.replace(NL, nl)
    # 1) 加字段
    anchor = '    private Animator[] _shiting_animators;' + nl
    assert anchor in s, (f, 'animators field')
    s = s.replace(anchor, anchor + flds, 1)
    # 2) 替换原来的早退守卫为位置锁
    old = '        ' + OLD_GUARD + nl
    assert old in s, (f, 'guard')
    s = s.replace(old, pins, 1)
    # 3) 粒子暂停：在 shiting_gray_update 里加
    p_anchor = '        //时停：有 Animator 的子弹暂停动画' + nl
    assert p_anchor in s, (f, 'anim block')
    parts = ('        //时停：粒子动画一并暂停' + nl +
             '        if (_shiting_ps == null)' + nl +
             '            _shiting_ps = GetComponentsInChildren<ParticleSystem>(true);' + nl +
             '        for (int i = 0; i < _shiting_ps.Length; i++)' + nl +
             '        {' + nl +
             '            if (_shiting_ps[i] == null)' + nl +
             '                continue;' + nl +
             '            if (global.is_shiting > 0)' + nl +
             '            {' + nl +
             '                if (_shiting_ps[i].isPlaying)' + nl +
             '                    _shiting_ps[i].Pause();' + nl +
             '            }' + nl +
             '            else if (_shiting_ps[i].isPaused)' + nl +
             '                _shiting_ps[i].Play();' + nl +
             '        }' + nl)
    s = s.replace(p_anchor, parts + p_anchor, 1)
    s = s.replace('    private Animator[] _shiting_animators;' + nl,
                  '    private Animator[] _shiting_animators;' + nl +
                  '    private ParticleSystem[] _shiting_ps;' + nl, 1)
    write(p, s, enc, bom)
    print('patched', f)

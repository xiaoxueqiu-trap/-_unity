import os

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

for f in ['shootbulletparent.cs', 'throwbulletparent.cs']:
    p = os.path.join(ROOT, f)
    s, enc, bom = read(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    body = ('    //时停：Animator 在 Update 之后才更新，这里再锁一次位置，防止动画把子弹挪走' + nl +
            '    protected virtual void LateUpdate()' + nl +
            '    {' + nl +
            '        if (global.is_shiting > 0 && _shiting_pos_cached)' + nl +
            '        {' + nl +
            '            main.localPosition = _shiting_main_pos;' + nl +
            '            transform.position = _shiting_root_pos;' + nl +
            '        }' + nl +
            '    }' + nl + nl)
    anchor = '    protected float rotation_set(int rotation_rank)' + nl
    assert anchor in s, (f, 'rotation_set anchor')
    s = s.replace(anchor, body + anchor, 1)
    write(p, s, enc, bom)
    print('LateUpdate added to', f)

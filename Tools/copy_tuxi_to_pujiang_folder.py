import os

BASE = r'Assets\Resources\物体\僵尸\普僵'
FILES = ['Event_luzhang.cs', 'Event_qizhi.cs', 'Event_tiemen.cs',
         'Event_tiemenluzhang.cs', 'Event_tietong.cs', 'Event_tietongtiemen.cs']

def read(p):
    b = open(p, 'rb').read()
    bom = b[:3] == b'\xef\xbb\xbf'
    try:
        s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
    except Exception:
        s = b.decode('gb18030'); enc = 'gb18030'
    sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
    return s.replace(sep, '\n'), enc, bom, sep

def write(p, t, enc, bom, sep):
    out = t.replace('\n', sep)
    data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
    if bom and enc == 'utf-8-sig':
        data = b'\xef\xbb\xbf' + data
    open(p, 'wb').write(data)

BLOCK_A = '''        if (tuxi)
        {
            characterSkin.AddSkin(skeletonData.FindSkin("shuicao"));
        }
'''

BLOCK_B = '''        if (tuxi)
        {
            skinSwapper.SetPartState("shuicao0", UnityEngine.Random.Range(0, 4));
            skinSwapper.SetPartState("shuicao1", UnityEngine.Random.Range(0, 4));
            skinSwapper.SetPartState("shuicao2", UnityEngine.Random.Range(0, 4));
        }
'''

HEAD_HIDE = '''            if(tuxi)
                skeleton.FindSlot("shuicao2").A = 0;
'''

for f in FILES:
    p = os.path.join(BASE, f)
    t, enc, bom, sep = read(p)
    b0 = (t.count('{'), t.count('}'))

    if 'shuicao' in t:
        print('skip (already has shuicao):', f)
        continue

    # A: 在 SetSkin 前加
    old_a = '        skeleton.SetSkin(characterSkin);\n'
    assert t.count(old_a) == 1, (f, 'A', t.count(old_a))
    t = t.replace(old_a, BLOCK_A + old_a, 1)

    # B: 在 Init 后加
    old_b = '        skinSwapper.Init();\n'
    assert t.count(old_b) == 1, (f, 'B', t.count(old_b))
    t = t.replace(old_b, old_b + BLOCK_B, 1)

    # C: throw_head 里第二次出现 Zombie_head 的 A=0 之后
    anchor = 'skeleton.FindSlot("Zombie_head").A = 0;'
    idx1 = t.find(anchor)
    idx2 = t.find(anchor, idx1 + 1)
    assert idx1 >= 0 and idx2 > idx1, (f, 'head anchors', idx1, idx2)
    line_end = t.index('\n', idx2) + 1
    t = t[:line_end] + HEAD_HIDE + t[line_end:]

    b1 = (t.count('{'), t.count('}'))
    assert b1[0] - b0[0] == b1[1] - b0[1], (f, b0, b1)
    write(p, t, enc, bom, sep)
    print('patched', f, b0, '->', b1)

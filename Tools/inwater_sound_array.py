import os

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

# ---------- 1) zombie_normal 加随机播放方法 ----------
p = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'zombie_normal.cs' in fs:
        p = os.path.join(dp, 'zombie_normal.cs')
        break
t, enc, bom, sep = read(p)
b0 = (t.count('{'), t.count('}'))

if 'play_inwater_sound' not in t:
    anchor = '    protected virtual void exit_water()'
    helper = '''    //随机播放一个入水音效
    protected void play_inwater_sound()
    {
        var arr = zombie_prefab_use != null ? zombie_prefab_use.inwater_sound : null;
        if (arr == null || arr.Length == 0)
            return;
        GameWorld.Instance.sound_play(arr[UnityEngine.Random.Range(0, arr.Length)]);
    }

'''
    assert t.count(anchor) == 1, ('anchor', t.count(anchor))
    t = t.replace(anchor, helper + anchor, 1)
    b1 = (t.count('{'), t.count('}'))
    assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
    write(p, t, enc, bom, sep)
    print('zombie_normal: play_inwater_sound added', b0, '->', b1)

# ---------- 2) 把所有调用替换 ----------
OLD = 'GameWorld.Instance.sound_play(zombie_prefab_use.inwater_sound);'
NEW = 'play_inwater_sound();'
total = 0
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p2 = os.path.join(dp, f)
        t2, enc2, bom2, sep2 = read(p2)
        n = t2.count(OLD)
        if n == 0:
            continue
        t2 = t2.replace(OLD, NEW)
        write(p2, t2, enc2, bom2, sep2)
        total += n
        print('replaced', f, n)
print('total replaced', total)

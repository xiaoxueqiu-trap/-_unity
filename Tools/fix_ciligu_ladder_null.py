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

def find_file(name):
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if name in fs:
            return os.path.join(dp, name)
    raise Exception('not found: ' + name)

# ---------- Event_ciligu.cs ----------
p = find_file('Event_ciligu.cs')
t, enc, bom, sep = read(p)
b0 = (t.count('{'), t.count('}'))
old = '''                                var obj = component2.ladder;
                                if (obj != null)
                                {
                                    var ladder = obj.GetComponent<Event_ladder>().main_child;'''
new = '''                                var obj = component2.ladder;
                                if (obj != null)
                                {
                                    var ladder_e = obj.GetComponent<Event_ladder>();
                                    //梯子对象平时是禁用的（首次激活才跑 Awake），这里先保证初始化
                                    ladder_e.Event_Init_Set();
                                    var ladder = ladder_e.main_child;'''
assert t.count(old) == 1, ('ciligu', t.count(old))
t = t.replace(old, new, 1)
b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
write(p, t, enc, bom, sep)
print('Event_ciligu patched', b0, '->', b1)

# ---------- Event_ladder.cs: plant 为空时不崩 ----------
p = find_file('Event_ladder.cs')
t, enc, bom, sep = read(p)
b0 = (t.count('{'), t.count('}'))
old = '''        main = transform.GetChild(0);
        main_child = main.GetChild(0).GetComponent<SpriteRenderer>();
        main.localPosition = plant.terrain;'''
new = '''        main = transform.GetChild(0);
        main_child = main.GetChild(0).GetComponent<SpriteRenderer>();
        if (plant != null)
            main.localPosition = plant.terrain;'''
assert t.count(old) == 1, ('ladder init', t.count(old))
t = t.replace(old, new, 1)
b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
write(p, t, enc, bom, sep)
print('Event_ladder patched', b0, '->', b1)

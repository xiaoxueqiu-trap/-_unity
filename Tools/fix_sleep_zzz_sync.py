import io, os

def read(path):
    b = open(path, 'rb').read()
    bom = b.startswith(b'\xef\xbb\xbf')
    enc = 'gb18030'
    try:
        s = b.decode('utf-8-sig')
        enc = 'utf-8-sig'
    except Exception:
        s = b.decode('gb18030')
        enc = 'gb18030'
    return s, enc

def write(path, s, enc):
    if enc == 'utf-8-sig':
        open(path, 'wb').write(b'\xef\xbb\xbf' + s.encode('utf-8'))
    else:
        open(path, 'wb').write(s.encode(enc))

NL = '\r\n'

# ---------- 1) plantparent: 加 set_sleep ----------
p = r'Assets\Resources\物体\植物\plantparent.cs'
s, enc = read(p)
anchor = '    public void delete_this()' + NL
assert s.count(anchor) == 1, s.count(anchor)
method = (
'    //设置睡眠状态，并同步 zzz 的显示与 is_other_stuff[3]' + NL +
'    public void set_sleep(bool value)' + NL +
'    {' + NL +
'        sleep = value;' + NL +
'        if (sleeping == null)' + NL +
'            return;' + NL +
'' + NL +
'        bool show = sleep && !no_sleep;' + NL +
'        sleeping.gameObject.SetActive(show);' + NL +
'        is_other_stuff[3] = show;' + NL +
'        if (show)' + NL +
'        {' + NL +
'            sleeping.transform.position = main.position + other_stuff_offset[2];' + NL +
'            var anim = sleeping.GetComponent<Animator>();' + NL +
'            if (anim != null)' + NL +
'                anim.Play("zzz");' + NL +
'        }' + NL +
'    }' + NL)
s = s.replace(anchor, method + anchor, 1)
write(p, s, enc)
print('patched plantparent (enc %s)' % enc)

# ---------- 2) Event_plantwillset ----------
p = r'Assets\Resources\物体\控制\Event_plantwillset.cs'
s, enc = read(p)
assert s.count('a.sleep = is_sleep;') == 1, s.count('a.sleep = is_sleep;')
s = s.replace('a.sleep = is_sleep;', 'a.set_sleep(is_sleep);')
write(p, s, enc)
print('patched Event_plantwillset (enc %s)' % enc)

# ---------- 3) Event_mofangzhe ----------
p = r'Assets\Resources\物体\植物\Event_mofangzhe.cs'
s, enc = read(p)
assert s.count('a.sleep = is_sleep;') == 1, s.count('a.sleep = is_sleep;')
s = s.replace('a.sleep = is_sleep;', 'a.set_sleep(is_sleep);')
write(p, s, enc)
print('patched Event_mofangzhe (enc %s)' % enc)

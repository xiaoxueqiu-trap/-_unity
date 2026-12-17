import glob, re

# ---------- A) sha_hunse.shader：GBK -> UTF-8（Unity 只认 UTF-8，否则 "Failed to load ... corrupted"） ----------
p = r'Assets\Resources\着色器\sha_hunse.shader'
b = open(p, 'rb').read()
s = b.decode('gb18030')
open(p, 'wb').write(b'\xef\xbb\xbf' + s.encode('utf-8'))
print('converted sha_hunse.shader to UTF-8 (BOM)')

# ---------- B) 修正材质引用：之前误用了 shader 的 guid，应指向 mat_hunse.mat 的 guid ----------
WRONG = '3a3151e3630d4ea40b2256118a72d392'   # sha_hunse.shader 的 guid
RIGHT = 'b60396f948e65bc4ab6ac1506de124ae'   # mat_hunse.mat 的 guid

files = list(glob.glob(r'Assets/Resources/物体/子弹/**/*.prefab', recursive=True))
files.append(r'Assets\Resources\房间\r_roof.unity')
n = 0
for f in files:
    raw = open(f, 'rb').read()
    t = raw.decode('utf-8', 'surrogateescape')
    if WRONG not in t:
        continue
    t2 = t.replace(WRONG, RIGHT)
    open(f, 'wb').write(t2.encode('utf-8', 'surrogateescape'))
    n += 1
print('fixed material guid in files:', n)

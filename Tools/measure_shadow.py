import os, re, struct

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass
    return None

meta = None
for dp, dn, fs in os.walk(r'Assets'):
    for f in fs:
        if f.lower() == 'plantshadow.png.meta':
            meta = os.path.join(dp, f)
            break
print('meta:', meta)
t = read(meta)
for k in ['spritePixelsToUnits', 'spriteMode', 'spritePivot', 'spriteMeshType', 'textureType', 'spriteBorder', 'spriteExtrude']:
    mm = re.search(k + r':\s*(.*)', t)
    if mm:
        print(' ', k, mm.group(1)[:100])
img = meta[:-5]
eb = open(img, 'rb').read()
w, h = struct.unpack('>II', eb[16:24])
print('png', w, h)

# 再确认预览 prefab 中 shadow 的 sprite rect size

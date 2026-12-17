import os, re, struct

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass
    return None

# 卡片资产
p = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'card_xiangrikui.asset' in fs:
        p = os.path.join(dp, 'card_xiangrikui.asset')
        break
b = open(p, 'rb').read()
s = b.decode('utf-8', 'ignore')
# 解码 \uXXXX
s = re.sub(r'\\u([0-9A-Fa-f]{4})', lambda m: chr(int(m.group(1), 16)), s)
m = re.search(r'"?图案"?\s*:\s*\{fileID:\s*\d+,\s*guid:\s*([0-9a-f]{32})', s)
print('图案 guid:', m.group(1) if m else None)
guid = m.group(1)

# 找 meta
meta = None
for dp, dn, fs in os.walk(r'Assets'):
    for f in fs:
        if f.endswith('.meta'):
            t = read(os.path.join(dp, f))
            if t and guid in t:
                meta = os.path.join(dp, f)
                break
    if meta:
        break
print('meta:', meta)
if meta:
    t = read(meta)
    for k in ['spritePixelsToUnits', 'spriteMode', 'spritePivot', 'spriteMeshType', 'textureType', 'spriteBorder']:
        mm = re.search(k + r':\s*(.*)', t)
        if mm:
            print(' ', k, mm.group(1)[:100])
    img = meta[:-5]
    eb = open(img, 'rb').read()
    if img.lower().endswith('.png'):
        w, h = struct.unpack('>II', eb[16:24])
        print('png size', w, h)

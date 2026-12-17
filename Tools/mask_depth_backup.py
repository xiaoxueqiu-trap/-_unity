import os, re, shutil

# 复用 mask_depth_fix.py 的类-继承映射部分来得到 gset
src = open(r'Tools\mask_depth_fix.py', encoding='utf-8').read()
head = src.split('changed_files = []')[0]
g = {}
exec(head, g)
gset = g['gset']


def read_any(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass
    return None


out = r'Tools\BeforeMaskDepth'
os.makedirs(out, exist_ok=True)
n = 0
for dp, dn, fs in os.walk('Assets'):
    for f in fs:
        if not f.endswith('.prefab'):
            continue
        p = os.path.join(dp, f)
        s = read_any(p)
        if s is None:
            continue
        blocks = re.split(r'(?=^--- !u!)', s, flags=re.M)
        for blk in blocks:
            m = re.search(r'm_Script: \{fileID: 11500000, guid: ([0-9a-f]{32})', blk)
            if m and m.group(1) in gset and re.search(r'^\s*mask_depth:', blk, re.M):
                shutil.copy2(p, os.path.join(out, f))
                n += 1
                break
print('backed up', n)

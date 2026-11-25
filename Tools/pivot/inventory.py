import os, re, struct, sys, json
from collections import defaultdict

ROOT = r"Assets\Resources\精灵\boss"

def png_size(path):
    with open(path, 'rb') as f:
        data = f.read(33)
    if data[:8] != b'\x89PNG\r\n\x1a\n':
        return None
    w, h = struct.unpack('>II', data[16:24])
    return w, h

def read_meta(path):
    txt = open(path, encoding='utf-8').read()
    def grab(key, default=None):
        m = re.search(r'^\s*%s:\s*(.+)$' % key, txt, re.M)
        return m.group(1).strip() if m else default
    return {
        'alignment': grab('alignment'),
        'spritePivot': grab('spritePivot'),
        'ppu': grab('spritePixelsToUnits'),
        'spriteMode': grab('spriteMode'),
    }

chars = sys.argv[1:]
for rel in chars:
    base = os.path.join(ROOT, rel)
    print('=' * 80)
    print(base)
    for dirpath, dirnames, filenames in os.walk(base):
        pngs = sorted([f for f in filenames if f.lower().endswith('.png')])
        if not pngs:
            continue
        print('-' * 70)
        print(os.path.relpath(dirpath, base), f'({len(pngs)} files)')
        for f in pngs:
            p = os.path.join(dirpath, f)
            sz = png_size(p)
            m = read_meta(p + '.meta') if os.path.exists(p + '.meta') else None
            print(f'  {f:22s} {str(sz):12s} pivot={m["spritePivot"] if m else "-":28s} align={m["alignment"] if m else "-"} ppu={m["ppu"] if m else "-"}')

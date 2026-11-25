import os, re, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont

ROOT = r"Assets\Resources\精灵\boss"
FONT = r"C:\Windows\Fonts\msyh.ttc"
font = ImageFont.truetype(FONT, 22)
font_s = ImageFont.truetype(FONT, 18)

def read_meta(path):
    txt = open(path, encoding='utf-8').read()
    m = re.search(r'spritePivot:\s*\{x:\s*([\d.eE+-]+),\s*y:\s*([\d.eE+-]+)\}', txt)
    a = re.search(r'^\s*alignment:\s*(\d+)', txt, re.M)
    return ((float(m.group(1)), float(m.group(2))) if m else (0.5, 0.5)), (int(a.group(1)) if a else 0)

def frames(d):
    ps = [f for f in os.listdir(d) if f.lower().endswith('.png')]
    return sorted(ps, key=lambda s: int(re.sub(r'\D', '', s) or 0))

def tile(p, piv, size=(560, 620), anchor=(280, 520), label='', ghost=None, gpx=None):
    W, H = size
    c = Image.new('RGBA', size, (24, 24, 28, 255))
    d = ImageDraw.Draw(c)
    ax, ay = anchor
    for gx in range(0, W, 40):
        d.line([(gx, 0), (gx, H)], fill=(40, 40, 46, 255))
    for gy in range(0, H, 40):
        d.line([(0, gy), (W, gy)], fill=(40, 40, 46, 255))
    c.alpha_composite(Image.new('RGBA', size, (0, 0, 0, 0)))
    if ghost is not None:
        gw, gh = ghost.size
        gx0 = int(round(ax - gpx[0] * gw)); gy0 = int(round(ay - (gh - gpx[1] * gh)))
        red = Image.new('RGBA', ghost.size, (255, 40, 40, 0))
        red.putalpha(ghost.split()[3].point(lambda v: int(v * 0.45)))
        c.alpha_composite(red, (gx0, gy0))
    im = Image.open(p).convert('RGBA')
    w, h = im.size
    x = int(round(ax - piv[0] * w)); y = int(round(ay - (h - piv[1] * h)))
    c.alpha_composite(im, (x, y))
    # ground line + center line
    d.line([(0, ay), (W, ay)], fill=(0, 220, 120, 255), width=2)
    d.line([(ax, 0), (ax, H)], fill=(0, 150, 255, 180), width=1)
    d.rectangle([ax - 4, ay - 4, ax + 4, ay + 4], outline=(255, 255, 0, 255), width=2)
    d.text((8, 6), label, font=font, fill=(255, 255, 255, 255))
    return c

def build(key, char, idle_folder, items, cols=3, out=None, ghost=True):
    base = os.path.join(ROOT, char)
    idle_dir = os.path.join(base, idle_folder)
    ip, _ = read_meta(os.path.join(idle_dir, frames(idle_dir)[0] + '.meta'))
    gi = Image.open(os.path.join(idle_dir, frames(idle_dir)[0])).convert('RGBA')
    rows = (len(items) + cols - 1) // cols
    W, H = 560, 620
    out_img = Image.new('RGBA', (W * cols, H * rows), (24, 24, 28, 255))
    for i, (name, p) in enumerate(items):
        piv, al = read_meta(p + '.meta')
        t = tile(p, piv, label=f'{name}  align={al}', ghost=gi if ghost else None, gpx=ip)
        out_img.alpha_composite(t, ((i % cols) * W, (i // cols) * H))
    out_img.convert('RGB').save(out)
    print(out, out_img.size)

if __name__ == '__main__':
    which = sys.argv[1]
    sets = {
        'sanae': ('东风谷早苗', 'idle', [('十字斩', '十字斩', '10.png'), ('发弹幕', '发弹幕', '1.png'), ('画星星', '画星星', '12.png')]),
        'clown': ('克劳恩皮丝(和取访)', 'idle', [
            ('一直举', '一直举', '15.png'), ('举火把', '举火把', '11.png'), ('击晕', '击晕', '14.png'),
            ('发射', '发射', '14.png'), ('叉字火', '叉字火', '6.png'), ('放火', '放火', '7.png'),
            ('水柱', '水柱', '15.png'), ('火弹', '火弹', '1.png'), ('火苗', '火苗', '12.png')]),
        'marisa': ('雾雨魔理沙', '待机', [
            ('冲1', '冲1', '10.png'), ('冲2', '冲2', '1.png'), ('冲3', '冲3', '7.png'),
            ('发射', '发射', '10.png'), ('魔炮', '魔炮', '12.png'), ('瓶子爆裂', '瓶子爆裂', '3.png'),
            ('星星特效', '星星特效', '3.png')]),
        'suwako': ('克劳恩皮丝(和取访)', '取访idle', [('取访攻击', '取访攻击', '7.png'), ('取访蹲起', '取访蹲起', '12.png')]),
    }
    char, idle_folder, clips = sets[which]
    base = os.path.join(ROOT, char)
    items = []
    for name, folder, f in clips:
        items.append((name, os.path.join(base, folder, f)))
    build(which, char, idle_folder, items, out=f'Tools/pivot/out/tiles_{which}.png')

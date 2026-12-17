import os, re, json
import numpy as np
from PIL import Image, ImageDraw, ImageFont

ROOT = r'Assets\Resources\精灵\boss\芙兰'
PLAN = json.load(open(r'Tools\flan_pivot_plan.json', encoding='utf-8'))
OUT = r'Tools\pivot\out\flan_check_after.png'

def read_pivot(meta):
    s = open(meta, encoding='utf-8').read()
    pv = re.search(r'spritePivot:\s*\{x:\s*([\d.eE+-]+),\s*y:\s*([\d.eE+-]+)\}', s)
    return (float(pv.group(1)), float(pv.group(2))) if pv else (0.5, 0.5)

def load(p):
    im = Image.open(p).convert('RGBA')
    return im, read_pivot(p + '.meta')

def tile(ref_im, ref_p, clip_im, clip_p, label, W=560, H=560):
    c = Image.new('RGBA', (W, H), (30, 30, 36, 255))
    ax, ay = W // 2, int(H * 0.78)
    # reference as red ghost
    r = ref_im.copy()
    red = Image.new('RGBA', r.size, (255, 60, 60, 0))
    red.putalpha(r.split()[3].point(lambda v: int(v * 0.35)))
    c.alpha_composite(red, (int(ax - ref_p[0] * r.size[0]), int(ay - (r.size[1] - ref_p[1] * r.size[1]))))
    c.alpha_composite(clip_im, (int(ax - clip_p[0] * clip_im.size[0]), int(ay - (clip_im.size[1] - clip_p[1] * clip_im.size[1]))))
    d = ImageDraw.Draw(c)
    d.line([(0, ay), (W, ay)], fill=(0, 190, 110, 180))
    d.line([(ax, 0), (ax, H)], fill=(0, 130, 240, 110))
    d.text((8, 8), label, fill=(255, 255, 120))
    return c

SEL = [
    ('芙兰', 'idle2', ('idle', '0.png'), ('idle2', '1.png')),
    ('芙兰', '举剑撞', ('idle', '0.png'), ('举剑撞', '1.png')),
    ('芙兰', '召唤1', ('idle', '0.png'), ('召唤1', '2.png')),
    ('芙兰', '开枪', ('idle', '0.png'), ('开枪', '10.png')),
    ('芙兰', '砍', ('idle', '0.png'), ('砍', '5.png')),
    ('蕾咪', '蕾咪/idle2', ('蕾咪', 'idle', '0.png'), ('蕾咪', 'idle2', '1.png')),
    ('蕾咪', '蕾咪/扔枪', ('蕾咪', 'idle', '0.png'), ('蕾咪', '扔枪', '5.png')),
    ('蕾咪', '蕾咪/召唤蝙蝠', ('蕾咪', 'idle', '0.png'), ('蕾咪', '召唤蝙蝠', '5.png')),
    ('帕秋莉', '帕秋莉/出场', ('帕秋莉', '出场', '19.png'), ('帕秋莉', '出场', '21.png')),
    ('帕秋莉', '帕秋莉/召唤贤者石', ('帕秋莉', '出场', '19.png'), ('帕秋莉', '召唤贤者石', '10.png')),
    ('不夜城', '不夜城/start', ('不夜城', 'idle', '0.png'), ('不夜城', 'start', '4.png')),
]

tiles = []
for gname, clip, reff, clipf in SEL:
    ref_p = read_pivot(os.path.join(ROOT, *reff) + '.meta')
    ref_im = Image.open(os.path.join(ROOT, *reff)).convert('RGBA')
    clip_path = os.path.join(ROOT, *clipf)
    if not os.path.exists(clip_path):
        continue
    clip_im, cur_p = load(clip_path)
    # new pivot from plan
    cur_p = read_pivot(clip_path + '.meta')
    new_p = (cur_p[0] * clip_im.size[0], cur_p[1] * clip_im.size[1])
    im = tile(ref_im, ref_p, clip_im, (new_p[0] / clip_im.size[0], new_p[1] / clip_im.size[1]), f'{clip}  new=({new_p[0]:.0f},{new_p[1]:.0f})')
    tiles.append(im)

cols = 3
rows = (len(tiles) + cols - 1) // cols
sheet = Image.new('RGBA', (cols * 560, rows * 560), (18, 18, 22, 255))
for i, im in enumerate(tiles):
    sheet.alpha_composite(im, ((i % cols) * 560, (i // cols) * 560))
sheet.convert('RGB').save(OUT)
print(OUT, sheet.size, 'tiles', len(tiles))

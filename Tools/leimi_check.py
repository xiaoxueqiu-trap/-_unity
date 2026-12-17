import os, re, json
from PIL import Image, ImageDraw

ROOT = r'Assets\Resources\精灵\boss\芙兰\蕾咪'
PLAN = json.load(open(r'Tools\leimi_pivot_plan.json', encoding='utf-8'))
OUT = r'Tools\pivot\out\leimi_check.png'
W = H = 620

def read_pivot(meta):
    s = open(meta, encoding='utf-8').read()
    m = re.search(r'spritePivot:\s*\{x:\s*([\d.eE+-]+),\s*y:\s*([\d.eE+-]+)\}', s)
    return (float(m.group(1)), float(m.group(2))) if m else (0.5, 0.5)

def frames(d):
    ps = [f for f in os.listdir(d) if f.lower().endswith('.png')]
    return sorted(ps, key=lambda s: int(re.sub(r'\D', '', s) or 0))

ref_path = os.path.join(ROOT, 'idle', '0.png')
ref_im = Image.open(ref_path).convert('RGBA')
ref_pv = read_pivot(ref_path + '.meta')

def tile(im, pv, label, color):
    c = Image.new('RGBA', (W, H), (26, 26, 32, 255))
    ax, ay = W // 2, int(H * 0.80)
    red = Image.new('RGBA', ref_im.size, (255, 70, 70, 0))
    red.putalpha(ref_im.split()[3].point(lambda v: int(v * 0.32)))
    c.alpha_composite(red, (int(ax - ref_pv[0] * ref_im.size[0]), int(ay - (ref_im.size[1] - ref_pv[1] * ref_im.size[1]))))
    c.alpha_composite(im, (int(ax - pv[0] * im.size[0]), int(ay - (im.size[1] - pv[1] * im.size[1]))))
    d = ImageDraw.Draw(c)
    d.line([(0, ay), (W, ay)], fill=(0, 210, 120, 200))
    d.line([(ax, 0), (ax, H)], fill=(0, 140, 240, 120))
    d.text((8, 8), label, fill=color)
    return c

tiles = []
for item in PLAN:
    clip = item['clip']
    d = os.path.join(ROOT, clip)
    fr = frames(d)
    pick = {'idle': 0, 'idle2': 1, '开大': 3, '扔枪': 5, '撞击': 4, '撞击后': 1, '转换2形态': 3, '召唤蝙蝠': 5}.get(clip, len(fr) // 2)
    f = fr[min(pick, len(fr) - 1)]
    im = Image.open(os.path.join(d, f)).convert('RGBA')
    cur = read_pivot(os.path.join(d, f + '.meta'))
    px, py = item['pivot']
    tiles.append((tile(im, (cur[0] * im.size[0], cur[1] * im.size[1]), f'{clip}/{f} BEFORE', (255, 110, 110)),
                  tile(im, (px / im.size[0], py / im.size[1]), f'{clip}/{f} AFTER', (120, 255, 150))))

rows = len(tiles)
sheet = Image.new('RGBA', (2 * W, rows * H), (16, 16, 20, 255))
for i, (b, a) in enumerate(tiles):
    sheet.alpha_composite(b, (0, i * H))
    sheet.alpha_composite(a, (W, i * H))
sheet.convert('RGB').save(OUT)
print(OUT, sheet.size, 'rows', rows)

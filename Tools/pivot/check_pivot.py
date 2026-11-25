import os, re, sys, json
import numpy as np
from PIL import Image, ImageDraw, ImageFont

sys.path.insert(0, os.path.dirname(__file__))
from register3 import read_meta, bl_mask, best_offset, clip_frames, ROOT

FONT = r"C:\Windows\Fonts\msyh.ttc"
font = ImageFont.truetype(FONT, 19)
font_s = ImageFont.truetype(FONT, 16)

CHARS = {
    'sanae': ('东风谷早苗', 'idle', ['十字斩', '发弹幕', '画星星']),
    'clown': ('克劳恩皮丝(和取访)', 'idle', ['一直举', '举火把', '击晕', '发射']),
    'suwako': ('克劳恩皮丝(和取访)', '取访idle', ['取访攻击', '取访蹲起']),
    'marisa': ('雾雨魔理沙', '待机', ['冲1', '冲2', '冲3', '发射']),
}

def anchor_placement(im, pivot_px, ax, ay):
    w, h = im.size
    return ax - pivot_px[0], ay - (h - pivot_px[1])

def render(char, idle_folder, clip, proposed, out, frames_per=1, cols=3):
    base = os.path.join(ROOT, char)
    idle_dir = os.path.join(base, idle_folder)
    ref = os.path.join(idle_dir, clip_frames(idle_dir)[0])
    ip, _ = read_meta(ref + '.meta')
    gi = Image.open(ref).convert('RGBA')
    gw, gh = gi.size
    ipx = (ip[0] * gw, ip[1] * gh)

    W, H = 520, 560
    ax, ay = 260, 470
    items = []
    for name, p, piv_px in proposed:
        im = Image.open(p).convert('RGBA')
        items.append((name, im, piv_px))
    rows = (len(items) + cols - 1) // cols
    sheet = Image.new('RGBA', (W * cols, H * rows), (24, 24, 28, 255))
    for i, (name, im, piv_px) in enumerate(items):
        c = Image.new('RGBA', (W, H), (24, 24, 28, 255))
        d = ImageDraw.Draw(c)
        for gx in range(0, W, 40):
            d.line([(gx, 0), (gx, H)], fill=(40, 40, 46, 255))
        for gy in range(0, H, 40):
            d.line([(0, gy), (W, gy)], fill=(40, 40, 46, 255))
        # ghost idle
        gx0, gy0 = anchor_placement(gi, ipx, ax, ay)
        red = Image.new('RGBA', gi.size, (255, 40, 40, 0))
        red.putalpha(gi.split()[3].point(lambda v: int(v * 0.42)))
        c.alpha_composite(red, (int(gx0), int(gy0)))
        x0, y0 = anchor_placement(im, piv_px, ax, ay)
        c.alpha_composite(im, (int(x0), int(y0)))
        d.line([(0, ay), (W, ay)], fill=(0, 200, 120, 200), width=1)
        d.line([(ax, 0), (ax, H)], fill=(0, 140, 255, 140), width=1)
        d.rectangle([ax - 4, ay - 4, ax + 4, ay + 4], outline=(255, 255, 0, 255), width=2)
        d.text((8, 6), name, font=font, fill=(255, 255, 255, 255))
        sheet.alpha_composite(c, ((i % cols) * W, (i // cols) * H))
    sheet.convert('RGB').save(out)
    print('wrote', out, sheet.size)

if __name__ == '__main__':
    data = json.load(open('Tools/pivot/out/analysis.json', encoding='utf-8'))
    key = sys.argv[1]
    mode = sys.argv[2] if len(sys.argv) > 2 else 'new'
    char, idle_folder, folders = CHARS[key]
    base = os.path.join(ROOT, char)
    d = data[key]
    items = []
    for name, c in d['clips'].items():
        # pick best-IoU frame
        best = max(c['rows'], key=lambda r: r['iou'])
        p = os.path.join(base, name, best['file'])
        if mode == 'new':
            piv = (d['ref_pivot'][0] + c['dx_top'], d['ref_pivot'][1] + c['dy_top'])
        elif mode == 'med':
            piv = (d['ref_pivot'][0] + c['dx'], d['ref_pivot'][1] + c['dy'])
        elif mode == 'file':
            mt, _ = read_meta(p + '.meta')
            sz = Image.open(p).size
            piv = (mt[0] * sz[0], mt[1] * sz[1])
        else:
            piv = tuple(c['cur'])
        items.append((f'{name} {best["file"]}', p, piv))
    render(char, idle_folder, None, items, f'Tools/pivot/out/check_{key}_{mode}.png')

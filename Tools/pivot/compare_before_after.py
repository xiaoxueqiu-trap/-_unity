import os, re, sys, json
import numpy as np
from PIL import Image, ImageDraw, ImageFont
sys.path.insert(0, os.path.dirname(__file__))
from register3 import read_meta, clip_frames, ROOT

FONT = r"C:\Windows\Fonts\msyh.ttc"
font = ImageFont.truetype(FONT, 20)

CHARS = {
    'sanae': ('东风谷早苗', 'idle', ['十字斩', '发弹幕', '画星星']),
    'clown': ('克劳恩皮丝(和取访)', 'idle', ['一直举', '举火把', '击晕', '发射']),
    'suwako': ('克劳恩皮丝(和取访)', '取访idle', ['取访攻击', '取访蹲起']),
    'marisa': ('雾雨魔理沙', '待机', ['冲1', '冲2', '冲3', '发射']),
}

def build(key):
    data = json.load(open('Tools/pivot/out/analysis.json', encoding='utf-8'))
    d = data[key]
    char, idle_folder, clips = CHARS[key]
    base = os.path.join(ROOT, char)
    idle_dir = os.path.join(base, idle_folder)
    ref = os.path.join(idle_dir, clip_frames(idle_dir)[0])
    ip, _ = read_meta(ref + '.meta')
    gi = Image.open(ref).convert('RGBA')
    gw, gh = gi.size
    ipx = (ip[0] * gw, ip[1] * gh)

    W, H = 430, 500
    ax, ay = 215, 410
    cols = len(clips)
    sheet = Image.new('RGBA', (W * cols, H * 2), (22, 22, 26, 255))
    for row, mode in enumerate(['before', 'after']):
        for i, clip in enumerate(clips):
            c = d['clips'][clip]
            best = max(c['rows'], key=lambda r: r['iou'])
            p = os.path.join(base, clip, best['file'])
            im = Image.open(p).convert('RGBA')
            if mode == 'before':
                piv = tuple(c['cur'])
            else:
                mt, _ = read_meta(p + '.meta')
                piv = (mt[0] * im.size[0], mt[1] * im.size[1])
            cc = Image.new('RGBA', (W, H), (24, 24, 28, 255))
            dr = ImageDraw.Draw(cc)
            for gx in range(0, W, 40):
                dr.line([(gx, 0), (gx, H)], fill=(38, 38, 44, 255))
            for gy in range(0, H, 40):
                dr.line([(0, gy), (W, gy)], fill=(38, 38, 44, 255))
            red = Image.new('RGBA', gi.size, (255, 40, 40, 0))
            red.putalpha(gi.split()[3].point(lambda v: int(v * 0.40)))
            cc.alpha_composite(red, (int(ax - ipx[0]), int(ay - (gh - ipx[1]))))
            cc.alpha_composite(im, (int(ax - piv[0]), int(ay - (im.size[1] - piv[1]))))
            dr.line([(0, ay), (W, ay)], fill=(0, 190, 110, 190))
            dr.line([(ax, 0), (ax, H)], fill=(0, 130, 240, 120))
            tag = '修复前' if mode == 'before' else '修复后'
            col = (255, 90, 90) if mode == 'before' else (90, 255, 140)
            dr.rectangle([0, 0, W - 1, H - 1], outline=(60, 60, 70), width=1)
            dr.text((10, 8), f'{tag}  {clip}', font=font, fill=col)
            sheet.alpha_composite(cc, (i * W, row * H))
    out = f'Tools/pivot/out/compare_{key}.png'
    sheet.convert('RGB').save(out)
    print(out, sheet.size)

if __name__ == '__main__':
    for k in (sys.argv[1:] or CHARS):
        build(k)

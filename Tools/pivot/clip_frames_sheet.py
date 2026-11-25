import os, re, sys, json
import numpy as np
from PIL import Image, ImageDraw, ImageFont
sys.path.insert(0, os.path.dirname(__file__))
from register3 import read_meta, clip_frames, ROOT

FONT = r"C:\Windows\Fonts\msyh.ttc"
font = ImageFont.truetype(FONT, 18)

CHARS = {
    'sanae': ('东风谷早苗', 'idle'),
    'clown': ('克劳恩皮丝(和取访)', 'idle'),
    'suwako': ('克劳恩皮丝(和取访)', '取访idle'),
    'marisa': ('雾雨魔理沙', '待机'),
}

def sheet(key, clip, mode='new', nframes=4, out=None):
    data = json.load(open('Tools/pivot/out/analysis.json', encoding='utf-8'))
    d = data[key]
    char, idle_folder = CHARS[key]
    base = os.path.join(ROOT, char)
    idle_dir = os.path.join(base, idle_folder)
    ref = os.path.join(idle_dir, clip_frames(idle_dir)[0])
    ip, _ = read_meta(ref + '.meta')
    gi = Image.open(ref).convert('RGBA')
    gw, gh = gi.size
    ipx = (ip[0] * gw, ip[1] * gh)

    c = d['clips'][clip]
    if mode == 'new':
        piv = (d['ref_pivot'][0] + c['dx_top'], d['ref_pivot'][1] + c['dy_top'])
    else:
        piv = tuple(c['cur'])
    fr = clip_frames(os.path.join(base, clip))
    idx = np.linspace(0, len(fr) - 1, min(nframes, len(fr))).astype(int)
    W, H = 460, 520
    ax, ay = 230, 430
    sheet = Image.new('RGBA', (W * len(idx), H), (24, 24, 28, 255))
    for i, j in enumerate(idx):
        f = fr[j]
        im = Image.open(os.path.join(base, clip, f)).convert('RGBA')
        cc = Image.new('RGBA', (W, H), (24, 24, 28, 255))
        dr = ImageDraw.Draw(cc)
        for gx in range(0, W, 40):
            dr.line([(gx, 0), (gx, H)], fill=(40, 40, 46, 255))
        for gy in range(0, H, 40):
            dr.line([(0, gy), (W, gy)], fill=(40, 40, 46, 255))
        red = Image.new('RGBA', gi.size, (255, 40, 40, 0))
        red.putalpha(gi.split()[3].point(lambda v: int(v * 0.42)))
        cc.alpha_composite(red, (int(ax - ipx[0]), int(ay - (gh - ipx[1]))))
        cc.alpha_composite(im, (int(ax - piv[0]), int(ay - (im.size[1] - piv[1]))))
        dr.line([(0, ay), (W, ay)], fill=(0, 200, 120, 200))
        dr.line([(ax, 0), (ax, H)], fill=(0, 140, 255, 140))
        dr.text((8, 6), f'{clip} {f} {mode}', font=font, fill=(255, 255, 255, 255))
        sheet.alpha_composite(cc, (i * W, 0))
    out = out or f'Tools/pivot/out/frames_{key}_{clip}_{mode}.png'
    out = out.replace(' ', '_')
    sheet.convert('RGB').save(out)
    print(out, sheet.size)

if __name__ == '__main__':
    sheet(sys.argv[1], sys.argv[2], sys.argv[3] if len(sys.argv) > 3 else 'new')

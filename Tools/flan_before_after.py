import os, re, zipfile, json
from PIL import Image, ImageDraw

ROOT = r'Assets\Resources\精灵\boss\芙兰'
ZIP = r'Tools\pivot\backup\flan_meta_before.zip'
OUT = r'Tools\pivot\out\flan_before_after.png'
W = H = 620

def read_pivot_text(txt):
    m = re.search(r'spritePivot:\s*\{x:\s*([\d.eE+-]+),\s*y:\s*([\d.eE+-]+)\}', txt)
    return (float(m.group(1)), float(m.group(2))) if m else (0.5, 0.5)

def pivot_meta(p):
    return read_pivot_text(open(p, encoding='utf-8').read())

def tile(ref_im, ref_p, clip_im, clip_p, label, color):
    c = Image.new('RGBA', (W, H), (26, 26, 32, 255))
    ax, ay = W // 2, int(H * 0.80)
    red = Image.new('RGBA', ref_im.size, (255, 70, 70, 0))
    red.putalpha(ref_im.split()[3].point(lambda v: int(v * 0.32)))
    c.alpha_composite(red, (int(ax - ref_p[0] * ref_im.size[0]), int(ay - (ref_im.size[1] - ref_p[1] * ref_im.size[1]))))
    c.alpha_composite(clip_im, (int(ax - clip_p[0] * clip_im.size[0]), int(ay - (clip_im.size[1] - clip_p[1] * clip_im.size[1]))))
    d = ImageDraw.Draw(c)
    d.line([(0, ay), (W, ay)], fill=(0, 210, 120, 200))
    d.line([(ax, 0), (ax, H)], fill=(0, 140, 240, 120))
    d.text((8, 8), label, fill=color)
    return c

SEL = [
    ('idle', '0.png', 'idle', '1.png'),
    ('砍', '5.png', 'idle', '0.png'),
    ('开枪', '10.png', 'idle', '0.png'),
    ('召唤1', '2.png', 'idle', '0.png'),
    ('蕾咪/扔枪', '5.png', '蕾咪/idle', '0.png'),
    ('帕秋莉/召唤贤者石', '10.png', '帕秋莉/出场', '19.png'),
]

ref_cache = {}
z = zipfile.ZipFile(ZIP)
rows = []
for clip, frame, refclip, refframe in SEL:
    refp = os.path.join(ROOT, *refclip.split('/'), refframe)
    if refclip not in ref_cache:
        ref_cache[refclip] = (Image.open(refp).convert('RGBA'), pivot_meta(refp + '.meta'))
    ref_im, ref_pv = ref_cache[refclip]
    cp = os.path.join(ROOT, *clip.split('/'), frame)
    if not os.path.exists(cp):
        continue
    im = Image.open(cp).convert('RGBA')
    new_p = pivot_meta(cp + '.meta')
    arc = os.path.relpath(cp + '.meta', ROOT)
    if arc in z.namelist():
        old_p = read_pivot_text(z.read(arc).decode('utf-8'))
    else:
        old_p = new_p
    rows.append((clip, im, old_p, new_p, ref_im, ref_pv))

cols = 2
sheet = Image.new('RGBA', (cols * W, len(rows) * H), (16, 16, 20, 255))
for i, (clip, im, old_p, new_p, ref_im, ref_pv) in enumerate(rows):
    before = tile(ref_im, ref_pv, im, old_p, clip + '  BEFORE', (255, 110, 110))
    after = tile(ref_im, ref_pv, im, new_p, clip + '  AFTER', (120, 255, 150))
    sheet.alpha_composite(before, (0, i * H))
    sheet.alpha_composite(after, (W, i * H))
# label column headers
d = ImageDraw.Draw(sheet)
sheet.convert('RGB').save(OUT)
print(OUT, sheet.size, 'rows', len(rows))

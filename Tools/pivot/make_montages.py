import os, re, sys
sys.path.insert(0, os.path.dirname(__file__))
from montage_lib import main, read_meta, load_rgba, cell, ROOT
from PIL import Image
import numpy as np

sets = {
    'sanae': ('东风谷早苗', 'idle', [
        ('十字斩', None), ('发弹幕', None), ('画星星', None)]),
    'clown': ('克劳恩皮丝(和取访)', 'idle', [
        ('一直举', None), ('举火把', None), ('击晕', None), ('发射', None),
        ('叉字火', None), ('放火', None), ('水柱', None), ('火弹', None), ('火苗', None)]),
    'marisa': ('雾雨魔理沙', '待机', [
        ('冲1', None), ('冲2', None), ('冲3', None), ('发射', None),
        ('魔炮', None), ('瓶子爆裂', None), ('星星特效', None)]),
    'suwako': ('克劳恩皮丝(和取访)', '取访idle', [
        ('取访攻击', None), ('取访蹲起', None)]),
}

which = sys.argv[1] if len(sys.argv) > 1 else None
for key, (char, idle_folder, clips) in sets.items():
    if which and key != which:
        continue
    base = os.path.join(ROOT, char)
    idle0 = os.path.join(base, idle_folder, '0.png')
    ip, _ = read_meta(idle0 + '.meta')
    gi = load_rgba(idle0)
    labels = [('idle ' + idle_folder, idle0, ip)]
    for cd, fn in clips:
        d = os.path.join(base, cd)
        pngs = sorted([f for f in os.listdir(d) if f.lower().endswith('.png')],
                      key=lambda s: int(re.sub(r'\D', '', s) or 0))
        # choose middle frame
        p = os.path.join(d, pngs[len(pngs) // 2])
        piv, _ = read_meta(p + '.meta')
        labels.append((f'{cd} {os.path.basename(p)}', p, piv))
    cols = 3
    rows = (len(labels) + cols - 1) // cols
    W, H = 760, 720
    out = Image.new('RGBA', (W * cols, H * rows), (26, 26, 30, 255))
    for i, (name, p, piv) in enumerate(labels):
        im = load_rgba(p)
        cc = cell(im, piv, gi, ip, label=name)
        out.alpha_composite(cc, ((i % cols) * W, (i // cols) * H))
    os.makedirs('Tools/pivot/out', exist_ok=True)
    out.convert('RGB').save(f'Tools/pivot/out/{key}.png')
    print(f'wrote Tools/pivot/out/{key}.png {out.size}')

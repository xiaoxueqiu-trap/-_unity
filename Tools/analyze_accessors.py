import os, re
from collections import defaultdict

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass
    return None

NAMES = ['Event_boss10huomiao', 'Event_boss7_1fashe', 'Event_boss7_1wave', 'Event_boss8dangkacao',
         'Event_boss_image', 'Event_bullet_effect', 'Event_danken', 'Event_fight_start',
         'Event_imitate_card', 'Event_imitate_zombie_card', 'Event_jala_fire', 'Event_jala_fire_over',
         'Event_ladder', 'Event_lawncar', 'Event_portal', 'Event_prompt', 'Event_seedbank',
         'Event_shovel', 'Event_wuwang_light', 'Event_zaboni_ice_mask']

files = {}
for dp, dn, fs in os.walk(r'Assets\Resources'):
    for f in fs:
        if f.endswith('.cs'):
            p = os.path.join(dp, f)
            s = read(p)
            if s is not None:
                files[p] = s

# 每个类的字段/属性使用点
report = {}
for n in NAMES:
    hits = []
    for p, s in files.items():
        base = os.path.basename(p)
        if base == n + '.cs':
            continue
        L = s.replace('\r\n', '\n').split('\n')
        for i, l in enumerate(L):
            st = l.strip()
            if 'GetComponent<' + n + '>' in l:
                hits.append((base, i + 1, 'GetComponent', st[:100]))
            # 公共变量拖拽：字段声明或直接使用变量名
            elif re.search(r'\b' + n + r'\b', l) and ('public ' in l or 'SerializeField' in l) and 'class ' not in l:
                hits.append((base, i + 1, 'field-decl', st[:100]))
    report[n] = hits

for n in NAMES:
    hits = report[n]
    print('=' * 12, n, '| 访问点:', len(hits))
    for h in hits:
        print('    %-28s %4d [%s] %s' % (h[0], h[1], h[2], h[3]))

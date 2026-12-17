import os, re

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e, b[:3] == b'\xef\xbb\xbf'
        except Exception:
            pass
    return None, None, False

def write(p, s, enc, bom):
    d = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
    if bom and enc == 'utf-8-sig':
        d = b'\xef\xbb\xbf' + d
    open(p, 'wb').write(d)

TARGETS = ['Event_boss10_fenshen', 'Event_boss1cardchange', 'Event_boss1noyangguang', 'Event_boss4qufang',
           'Event_boss7_4changdi', 'Event_boss_font', 'Event_fightcontrol', 'Event_jianengpao_bullet',
           'Event_jianongpao_mubiao', 'Event_partical', 'Event_shuicaochanrao', 'Event_sun',
           'Event_whitescreen', 'Event_zombie_death', 'boss_blood_parent']

for cls in TARGETS:
    p = None
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if cls + '.cs' in fs:
            p = os.path.join(dp, cls + '.cs')
            break
    if p is None:
        print('MISSING', cls)
        continue
    s, enc, bom = read(p)
    m = re.search(r'class\s+' + cls + r'\s*:\s*MonoBehaviour', s)
    if not m:
        print('skip (base != MonoBehaviour)', cls)
        continue
    s = s.replace(m.group(0), 'class ' + cls + ' : UnitScript', 1)
    assert s.count('{') == s.count('}')
    write(p, s, enc, bom)
    print('now UnitScript:', cls)

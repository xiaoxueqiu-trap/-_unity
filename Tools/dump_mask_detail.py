import re, sys

def detail(path, names):
    t = open(path, encoding='utf-8', errors='ignore').read()
    objs = {}
    for m in re.finditer(r'--- !u!(\d+) &(-?\d+)\n(\w+):\n(.*?)(?=\n--- |\Z)', t, re.S):
        objs[m.group(2)] = (m.group(3), m.group(4))
    print('=' * 90)
    print(path)
    # 找 GameObject 名字 -> 组件
    for fid, (cls, body) in objs.items():
        if cls != 'GameObject':
            continue
        nm = re.search(r'm_Name:\s*(.*)', body)
        name = nm.group(1).strip() if nm else ''
        if name not in names:
            continue
        print('### GO', fid, repr(name))
        for cid in re.findall(r'- component:\s*\{fileID:\s*(-?\d+)\}', body):
            if cid not in objs:
                continue
            ccls, cbody = objs[cid]
            print('   ---', ccls, 'fileID', cid)
            keep = ['m_LocalPosition', 'm_LocalScale', 'm_IsActive', 'm_Sprite:', 'm_Materials', 'm_Color:',
                    'm_SortingLayer', 'm_SortingOrder', 'm_SortingLayerID', 'm_SpriteMaskInteraction',
                    'm_MaskInteraction', 'm_IsCustomRangeActive', 'm_Sprite:', 'm_FrontSortingLayer',
                    'm_FrontSortingOrder', 'm_BackSortingLayer', 'm_BackSortingOrder',
                    'm_IsCustomRangeActive', 'm_SortingLayer', 'm_SortingOrder', 'm_SortingLayerID']
            for l in cbody.split(chr(10)):
                t2 = l.strip()
                if any(t2.startswith(k) for k in keep):
                    print('       ', t2[:120])

for p in sys.argv[1:]:
    detail(p, {'mask', 'mask (1)', 'xuetiao', 'white_xuetiao', 'main', '条', '槽'})

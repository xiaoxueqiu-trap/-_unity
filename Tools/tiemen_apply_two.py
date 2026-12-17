import os, re

FILES = ['Event_tiemenluzhang.cs', 'Event_tietongtiemen.cs']
BASE = r'Assets\Resources\物体\僵尸\普僵'

def read(p):
    b = open(p, 'rb').read()
    bom = b[:3] == b'\xef\xbb\xbf'
    try:
        s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
    except Exception:
        s = b.decode('gb18030'); enc = 'gb18030'
    return s, enc, bom

def write(p, t, enc, bom):
    data = t.encode('gb18030' if enc == 'gb18030' else 'utf-8')
    if bom and enc == 'utf-8-sig':
        data = b'\xef\xbb\xbf' + data
    open(p, 'wb').write(data)

SETTER = '''    //铁门在水中半截显示：
    //切换到水中动画（anim_swim / anim_water_eat / anim_swim_la）时打开 screendoor_waterline 下的 _waterline 附件；
    //切到其它动画、或铁门被打掉时关掉
    private void waterline_set(bool in_water_anim)
    {
        var slot = skeleton.FindSlot("screendoor_waterline");
        if (slot != null)
        {
            bool has_door = defence_rank != 3;
            Attachment att = null;
            if (in_water_anim && has_door && skeleton.Skin != null)
                att = skeleton.Skin.GetAttachment(slot.Data.Index, "_waterline");

            slot.Attachment = att;
        }
    }

'''

for f in FILES:
    p = os.path.join(BASE, f)
    s, enc, bom = read(p)
    crlf = '\r\n' in s
    t = s.replace('\r\n', '\n').replace('\r', '\n')
    b0 = (t.count('{'), t.count('}'))

    # 1) 皮肤混合：去掉 null 判断，和铁门一致
    old = '''        if (skeletonData.FindSkin("screen_waterline") != null)
            characterSkin.AddSkin(skeletonData.FindSkin("screen_waterline"));'''
    new = '''        characterSkin.AddSkin(skeletonData.FindSkin("screen_waterline"));'''
    assert t.count(old) == 1, (f, 'skin', t.count(old))
    t = t.replace(old, new, 1)

    # 2) 删除旧 waterline_refresh 方法（含注释）
    idx = t.find('    private void waterline_refresh()')
    assert idx > 0, (f, 'no refresh method')
    # 向上找到注释起点
    start = t.rfind('\n', 0, idx)
    # 注释块起点：从方法名往上找连续的注释行
    lines = t[:idx].split('\n')
    cnt = 0
    while cnt < len(lines) and lines[len(lines) - 1 - cnt].strip().startswith('//'):
        cnt += 1
    head_start = len('\n'.join(lines[:len(lines) - cnt]))
    if head_start < len(t) and t[head_start:head_start + 1] == '\n':
        head_start += 1
    # 方法体结束
    ob = t.index('{', idx)
    depth = 0
    end = -1
    for k in range(ob, len(t)):
        if t[k] == '{':
            depth += 1
        elif t[k] == '}':
            depth -= 1
            if depth == 0:
                end = k + 1
                break
    assert end > 0
    # 连同行尾换行一起删
    while end < len(t) and t[end] in '\r\n':
        end += 1
    t = t[:head_start] + t[end:]

    # 3) 删掉 Update 里的调用
    call = '''        //铁门水线插槽刷新（水中动画才开，门没了就关）
        waterline_refresh();
'''
    if t.count(call) == 1:
        t = t.replace(call, '', 1)

    # 4) 插入新的 waterline_set
    anchor = '    private void throw_hand()'
    assert t.count(anchor) == 1, (f, 'anchor', t.count(anchor))
    t = t.replace(anchor, SETTER + anchor, 1)

    # 5) 每个 animation_play 后调用
    out = []
    for l in t.split('\n'):
        out.append(l)
        m = re.search(r'animation_script\.animation_play\(spineAnimationState,\s*0,\s*ani_(walk|fight|la|death)\[anim_is_swim\]', l)
        if m:
            indent = l[:len(l) - len(l.lstrip())]
            if m.group(1) == 'death':
                out.append(indent + 'waterline_set(false);')
            else:
                out.append(indent + 'waterline_set(anim_is_swim == 1);')
    t = '\n'.join(out)

    # 6) 破门处补 Zombie_screendoor_whitewater A=0
    lines = t.split('\n')
    out = []
    for i, l in enumerate(lines):
        out.append(l)
        if 'Zombie_outerarm_hand").A = 1;' in l:
            # 只有破门分支才加：看前几行有没有 screendoor1 的 A=0
            ctx = '\n'.join(lines[max(0, i - 6):i])
            if 'Zombie_screendoor1").A = 0' in ctx and 'screendoor_whitewater' not in ctx:
                indent = l[:len(l) - len(l.lstrip())]
                out.append(indent + 'skeleton.FindSlot("Zombie_screendoor_whitewater").A = 0;')
    t = '\n'.join(out)

    b1 = (t.count('{'), t.count('}'))
    assert b1[0] - b0[0] == b1[1] - b0[1], (f, b0, b1)
    write(p, t.replace('\n', '\r\n') if crlf else t, enc, bom)
    print('patched', f, b0, '->', b1)

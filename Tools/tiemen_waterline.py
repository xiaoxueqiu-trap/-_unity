import os

FILES = ['Event_tiemen.cs', 'Event_tiemenluzhang.cs', 'Event_tietongtiemen.cs']
BASE = r'Assets\Resources\物体\僵尸\普僵'

def read(p):
    b = open(p, 'rb').read()
    bom = b[:3] == b'\xef\xbb\xbf'
    try:
        s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
    except Exception:
        s = b.decode('gb18030'); enc = 'gb18030'
    sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
    return s.replace(sep, '\n'), enc, bom, sep

def write(p, t, enc, bom, sep):
    out = t.replace('\n', sep)
    data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
    if bom and enc == 'utf-8-sig':
        data = b'\xef\xbb\xbf' + data
    open(p, 'wb').write(data)

SKIN_ADD = '''        //铁门在水中半截显示：额外混合 screen_waterline 皮肤（提供 _waterline 附件）
        if (skeletonData.FindSkin("screen_waterline") != null)
            characterSkin.AddSkin(skeletonData.FindSkin("screen_waterline"));

        skeleton.SetSkin(characterSkin);'''

HELPER = '''    //铁门在水中半截显示：
    //门还在 + 正在播水中动画（anim_swim / anim_water_eat / anim_swim_la）时，
    //打开 screendoor_waterline 插槽下的 _waterline 附件；
    //门被打掉：关掉该附件，并把 Zombie_screendoor_whitewater 的 A 设为 0
    private void waterline_refresh()
    {
        bool has_door = defence_rank != 3;

        string ani = "";
        var entry = spineAnimationState.GetCurrent(0);
        if (entry != null && entry.Animation != null)
            ani = entry.Animation.Name;

        bool water_anim = ani == "anim_swim" || ani == "anim_water_eat" || ani == "anim_swim_la";

        var slot = skeleton.FindSlot("screendoor_waterline");
        if (slot != null)
        {
            Attachment att = null;
            if (has_door && water_anim && skeleton.Skin != null)
                att = skeleton.Skin.GetAttachment(slot.Data.Index, "_waterline");

            slot.Attachment = att;
        }

        if (!has_door)
        {
            var whitewater = skeleton.FindSlot("Zombie_screendoor_whitewater");
            if (whitewater != null)
                whitewater.A = 0;
        }
    }

'''

for f in FILES:
    p = os.path.join(BASE, f)
    t, enc, bom, sep = read(p)
    b0 = (t.count('{'), t.count('}'))

    # 1) 混合 skin
    old = '        skeleton.SetSkin(characterSkin);'
    assert t.count(old) == 1, (f, 'setskin', t.count(old))
    t = t.replace(old, SKIN_ADD, 1)

    # 2) 插入方法（在 Update 之前）
    anchor = '    protected override void Update()'
    assert t.count(anchor) == 1, (f, 'update anchor', t.count(anchor))
    t = t.replace(anchor, HELPER + anchor, 1)

    # 3) Update 开头调用
    old2 = '''    protected override void Update()
    {
        base.Update();
'''
    new2 = '''    protected override void Update()
    {
        base.Update();

        //铁门水线插槽刷新（水中动画才开，门没了就关）
        waterline_refresh();
'''
    assert t.count(old2) == 1, (f, 'update body', t.count(old2))
    t = t.replace(old2, new2, 1)

    b1 = (t.count('{'), t.count('}'))
    assert b1[0] - b0[0] == b1[1] - b0[1], (f, b0, b1)
    write(p, t, enc, bom, sep)
    print('patched', f, b0, '->', b1)

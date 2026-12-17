import os, re

p = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'Event_tiemen.cs' in fs:
        p = os.path.join(dp, 'Event_tiemen.cs')
        break

b = open(p, 'rb').read()
bom = b[:3] == b'\xef\xbb\xbf'
try:
    s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
except Exception:
    s = b.decode('gb18030'); enc = 'gb18030'
sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
t = s.replace(sep, '\n')
b0 = (t.count('{'), t.count('}'))

# 1) 用 waterline_set(bool) 替换原来的 waterline_refresh()
old_helper = '''    // Update is called once per frame
    //铁门在水中半截显示：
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
    }

    protected override void Update()'''

new_helper = '''    // Update is called once per frame
    protected override void Update()''' 
# 这里先只删旧方法，新方法稍后插入

assert t.count(old_helper) == 1, ('helper', t.count(old_helper))
t = t.replace(old_helper, new_helper, 1)

# 2) 去掉 change_water_idle 里原来那次调用
old_call = '''        //铁门水线插槽刷新（水中动画才开，门没了就关）
        waterline_refresh();
'''
assert t.count(old_call) == 1, ('call', t.count(old_call))
t = t.replace(old_call, '', 1)

# 3) 插在 throw_hand 之前（找一个确定存在的锚点）
anchor = '    private void throw_hand()'
assert t.count(anchor) == 1, ('anchor throw_hand', t.count(anchor))
setter = '''    //铁门在水中半截显示：
    //切换到水中动画（anim_swim / anim_water_eat / anim_swim_la）时打开 screendoor_waterline 下的 _waterline 附件；
    //切到其它动画、或铁门被打掉时关掉；门被打掉还要把 Zombie_screendoor_whitewater 的 A 设为 0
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

        if (defence_rank == 3)
        {
            var whitewater = skeleton.FindSlot("Zombie_screendoor_whitewater");
            if (whitewater != null)
                whitewater.A = 0;
        }
    }

''' + anchor
t = t.replace(anchor, setter, 1)

# 4) 每次 animation_play 后面紧接着调用
lines = t.split('\n')
out = []
for l in lines:
    out.append(l)
    m = re.search(r'animation_script\.animation_play\(spineAnimationState,\s*0,\s*ani_(walk|fight|la|death)\[anim_is_swim\]', l)
    if m:
        indent = l[:len(l) - len(l.lstrip())]
        if m.group(1) == 'death':
            out.append(indent + 'waterline_set(false);')
        else:
            out.append(indent + 'waterline_set(anim_is_swim == 1);')

t = '\n'.join(out)

b1 = (t.count('{'), t.count('}'))
assert b1[0] - b0[0] == b1[1] - b0[1], (b0, b1)
out_s = t.replace('\n', sep)
data = out_s.encode('gb18030' if enc == 'gb18030' else 'utf-8')
if bom and enc == 'utf-8-sig':
    data = b'\xef\xbb\xbf' + data
open(p, 'wb').write(data)
print('tiemen: waterline_set per animation_play; braces', b0, '->', b1)

import os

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

TEMPLATE = '''var characterSkin = new Skin("yibian");
var skeletonData = skeleton.Data;
if (hete_sanxian)
{
    characterSkin.AddSkin(skeletonData.FindSkin("sanxian"));
    animation_script.animation_play(spineAnimationState, 2, "异变/sanxian_shooting", true, 0.8f);
}

if (hete_data != null)
{
    if(hete_data.皮肤 != "")
    {
        characterSkin.AddSkin(skeletonData.FindSkin(hete_data.皮肤));
        if (hete_data.动画 != "")
        {
            animation_script.animation_play(spineAnimationState, 1, "异变/" + hete_data.插槽图, true, hete_data.动画速度);
            hete_Entry = spineAnimationState.GetCurrent(1);
        }
    }
    else
    {
        characterSkin.AddSkin(skeletonData.FindSkin("main"));
        if(hete_data.插槽图 != null)
        {
            animation_script.scr_change_ani_pic(skeletonAnimation, 1, "Zombie_head", hete_data.插槽图, hete_data.位置.x, hete_data.位置.y);
            skeleton.FindSlot("Zombie_head").A = 0;
            skeleton.FindSlot("Zombie_hair").A = 0;
            skeleton.FindSlot("Zombie_tongue").A = 0;
            skeleton.FindSlot("Zombie_jaw").A = 0;
        }
        else
        {
            Debug.LogWarning("皮肤和插槽图都不存在");
        }
    }
}
else
{
    characterSkin.AddSkin(skeletonData.FindSkin("main"));
}
skeleton.SetSkin(characterSkin);
skinSwapper.Init();'''

FILES = ['Event_luzhang.cs', 'Event_tiemen.cs', 'Event_tiemenluzhang.cs', 'Event_tietong.cs', 'Event_tietongtiemen.cs']

def find(n):
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if n in fs:
            return os.path.join(dp, n)
    return None

for f in FILES:
    p = find(f)
    s, enc, bom = read(p)
    crlf = '\r\n' in s
    t = s.replace('\r\n', '\n').replace('\r', '\n')
    L = t.split('\n')
    starts = [i for i, l in enumerate(L) if 'new Skin("yibian")' in l]
    assert len(starts) == 1, (f, starts)
    st = starts[0]
    en = None
    for k in range(st, len(L)):
        if 'skinSwapper.Init();' in L[k]:
            en = k
            break
    assert en is not None
    indent = L[st][:len(L[st]) - len(L[st].lstrip())]
    new_lines = [(indent + x) if x.strip() else '' for x in TEMPLATE.split('\n')]
    L[st:en + 1] = new_lines
    t = '\n'.join(L)
    ok = t.count('{') == t.count('}')
    assert ok, (f, t.count('{'), t.count('}'))
    write(p, t.replace('\n', '\r\n') if crlf else t, enc, bom)
    print('fixed', f, 'braces', t.count('{'))

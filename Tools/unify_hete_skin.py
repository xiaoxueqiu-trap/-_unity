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

def brace_end(t, open_idx):
    depth = 0
    for k in range(open_idx, len(t)):
        if t[k] == '{':
            depth += 1
        elif t[k] == '}':
            depth -= 1
            if depth == 0:
                return k
    return -1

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

FILES = ['Event_banwu.cs', 'Event_binche.cs', 'Event_xiaochou.cs', 'Event_xiaogui.cs', 'Event_juren.cs',
         'Event_futi.cs', 'Event_toulan.cs', 'Event_chengan.cs', 'Event_luzhang.cs', 'Event_tiemen.cs',
         'Event_tiemenluzhang.cs', 'Event_tietong.cs', 'Event_tietongtiemen.cs', 'Event_ganlanqiu.cs',
         'Event_qiqiu.cs', 'Event_haitun.cs', 'Event_qianshui.cs', 'Event_kuanggong.cs', 'Event_wuwang.cs',
         'Event_dubao.cs', 'Event_tiaotiao.cs']

def find(n):
    for dp, dn, fs in os.walk(r'Assets\Resources'):
        if n in fs:
            return os.path.join(dp, n)
    return None

total = 0
for name in FILES:
    p = find(name)
    if not p:
        print('MISSING', name)
        continue
    s, enc, bom = read(p)
    crlf = '\r\n' in s
    t = s.replace('\r\n', '\n').replace('\r', '\n')
    b0 = (t.count('{'), t.count('}'))
    idx = 0
    replaced = 0
    while True:
        i = t.find('if (hete_data != null)', idx)
        if i < 0:
            break
        ob = t.index('{', i)
        oe = brace_end(t, ob)
        body = t[ob:oe]
        idx = oe + 1
        if '皮肤' not in body:
            continue
        # 是否带 else 分支
        tail_start = oe + 1
        rest = t[tail_start:]
        stripped = rest.lstrip(' \t')
        if stripped.startswith('else'):
            # 找 else 的 { }
            e_pos = tail_start + (len(rest) - len(stripped))
            eb = t.index('{', e_pos)
            ee = brace_end(t, eb)
            end = ee + 1
        else:
            end = oe + 1
        # 行首缩进
        ls = t.rfind('\n', 0, i) + 1
        indent = t[ls:i]
        # 模板行缩进：base + 4
        lines = []
        for ln in TEMPLATE.split('\n'):
            lines.append(indent + ln if ln.strip() == '' else indent + ln)
        # TEMPLATE 的相对缩进已含 0 级，这里统一加 indent
        new_block = '\n'.join((indent + ln) for ln in TEMPLATE.split('\n'))
        t = t[:ls] + new_block + t[end:]
        replaced += 1
        idx = ls + len(new_block)
    if not replaced:
        print('no-skin-block', name)
        continue
    b1 = (t.count('{'), t.count('}'))
    if b1[0] - b0[0] != b1[1] - b0[1]:
        print('!! brace mismatch', name, b0, b1)
        continue
    write(p, t.replace('\n', '\r\n') if crlf else t, enc, bom)
    print('converted', name, replaced)
    total += replaced
print('total', total)

import os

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

# ---------- 1) swapper：自动判断部位所属皮肤是否已叠加 ----------
p = r'Assets\Resources\测试\SpineSkinSwapper.cs'
t, enc, bom, sep = read(p)
old = '        var skeleton = skeletonAnimation.Skeleton;\n\n        Skin sourceSkin = string.IsNullOrEmpty(part.sourceSkinName)'
new = '''        //部位所属的皮肤没被 AddSkin 到当前皮肤时跳过（比如普通僵尸没有叠加 shuicao）
        bool is_base_skin = string.IsNullOrEmpty(part.sourceSkinName)
                             || part.sourceSkinName == "main"
                             || part.sourceSkinName == "default";
        if (!is_base_skin && skin.GetAttachment(part.slotIndex, part.attachmentNames[0]) == null)
            return;

        var skeleton = skeletonAnimation.Skeleton;

        Skin sourceSkin = string.IsNullOrEmpty(part.sourceSkinName)'''
assert t.count(old) == 1, t.count(old)
t = t.replace(old, new, 1)
write(p, t, enc, bom, sep)
print('swapper ok')

# ---------- 2) Event_pujiang：去掉手动开关 ----------
p2 = None
for dp, dn, fs in os.walk(r'Assets\Resources'):
    if 'Event_pujiang.cs' in fs:
        p2 = os.path.join(dp, 'Event_pujiang.cs')
        break
t2, enc2, bom2, sep2 = read(p2)
old2 = '''        //没加 shuicao 皮肤时关掉水草部位，避免普通僵尸被混上水草
        skinSwapper.SetPartActive("shuicao0", tuxi);
        skinSwapper.SetPartActive("shuicao1", tuxi);
        skinSwapper.SetPartActive("shuicao2", tuxi);
'''
assert t2.count(old2) == 1, t2.count(old2)
t2 = t2.replace(old2, '', 1)
assert t2.count('{') == t2.count('}')
write(p2, t2, enc2, bom2, sep2)
print('pujiang cleaned')

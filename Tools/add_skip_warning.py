p = r'Assets\Resources\测试\SpineSkinSwapper.cs'
b = open(p, 'rb').read()
bom = b[:3] == b'\xef\xbb\xbf'
try:
    s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
except Exception:
    s = b.decode('gb18030'); enc = 'gb18030'
sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
t = s.replace(sep, '\n')

# 1) 需要 HashSet
if 'using System.Collections.Generic;' not in t:
    old_using = 'using System;'
    assert t.count(old_using) >= 1
    t = t.replace(old_using, 'using System;\nusing System.Collections.Generic;', 1)
    print('using added')

# 2) 静态已警告集合
old = '    private Skin lastAppliedSkin;'
new = '''    //已提示过的部位（同一部位只提示一次，避免刷屏）
    private static readonly HashSet<string> warnedParts = new HashSet<string>();

    private Skin lastAppliedSkin;'''
assert t.count(old) == 1
t = t.replace(old, new, 1)

# 3) 跳过时给一次警告
old2 = '''        if (!is_base_skin && skin.GetAttachment(part.slotIndex, part.attachmentNames[0]) == null)
            return;'''
new2 = '''        if (!is_base_skin && skin.GetAttachment(part.slotIndex, part.attachmentNames[0]) == null)
        {
            var key = part.slotName + "|" + part.sourceSkinName;
            if (warnedParts.Add(key))
                Debug.LogWarning($"[SpineSkinSwapper] 部位 {part.slotName} 需要皮肤 {part.sourceSkinName}，当前皮肤里没有，已跳过");
            return;
        }'''
assert t.count(old2) == 1, t.count(old2)
t = t.replace(old2, new2, 1)

assert t.count('{') == t.count('}')
out = t.replace('\n', sep)
data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
if bom and enc == 'utf-8-sig':
    data = b'\xef\xbb\xbf' + data
open(p, 'wb').write(data)
print('warning added')

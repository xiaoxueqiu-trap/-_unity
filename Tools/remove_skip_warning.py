p = r'Assets\Resources\测试\SpineSkinSwapper.cs'
b = open(p, 'rb').read()
bom = b[:3] == b'\xef\xbb\xbf'
try:
    s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
except Exception:
    s = b.decode('gb18030'); enc = 'gb18030'
sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
t = s.replace(sep, '\n')

# 1) 去掉跳过时的警告，恢复静默
old = '''        if (!is_base_skin && skin.GetAttachment(part.slotIndex, part.attachmentNames[0]) == null)
        {
            var key = part.slotName + "|" + part.sourceSkinName;
            if (warnedParts.Add(key))
                Debug.LogWarning($"[SpineSkinSwapper] 部位 {part.slotName} 需要皮肤 {part.sourceSkinName}，当前皮肤里没有，已跳过");
            return;
        }'''
new = '''        //该部位所属的皮肤没有被 AddSkin 到当前皮肤时直接跳过（属于正常情况，不提示）
        if (!is_base_skin && skin.GetAttachment(part.slotIndex, part.attachmentNames[0]) == null)
            return;'''
assert t.count(old) == 1, t.count(old)
t = t.replace(old, new, 1)

# 2) 去掉静态集合
old2 = '''    //已提示过的部位（同一部位只提示一次，避免刷屏）
    private static readonly HashSet<string> warnedParts = new HashSet<string>();

'''
assert t.count(old2) == 1, t.count(old2)
t = t.replace(old2, '', 1)

# 3) 去掉新增的 using
old3 = 'using System;\nusing System.Collections.Generic;'
if old3 in t:
    t = t.replace(old3, 'using System;', 1)

assert t.count('{') == t.count('}')
out = t.replace('\n', sep)
data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
if bom and enc == 'utf-8-sig':
    data = b'\xef\xbb\xbf' + data
open(p, 'wb').write(data)
print('warning removed')

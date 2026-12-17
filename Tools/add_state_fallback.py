p = r'Assets\Resources\测试\SpineSkinSwapper.cs'
b = open(p, 'rb').read()
bom = b[:3] == b'\xef\xbb\xbf'
try:
    s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
except Exception:
    s = b.decode('gb18030'); enc = 'gb18030'
sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
t = s.replace(sep, '\n')

old = '''        if (target == null)
        {
            Debug.LogError($"[SpineSkinSwapper] 找不到附件: {targetName} "'''

new = '''        //状态图在当前皮肤里不存在时退回状态 0，避免报错并保持显示
        if (target == null && part.currentState != 0)
        {
            part.currentState = 0;
            targetName = part.attachmentNames[0];
            target = sourceSkin.GetAttachment(part.slotIndex, targetName);
        }

        if (target == null)
        {
            Debug.LogError($"[SpineSkinSwapper] 找不到附件: {targetName} "'''

print('match:', t.count(old))
assert t.count(old) == 1
t = t.replace(old, new, 1)
assert t.count('{') == t.count('}')

out = t.replace('\n', sep)
data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
if bom and enc == 'utf-8-sig':
    data = b'\xef\xbb\xbf' + data
open(p, 'wb').write(data)
print('fallback added')

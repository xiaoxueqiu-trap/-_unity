p = r'Assets\Resources\测试\SpineSkinSwapper.cs'
b = open(p, 'rb').read()
bom = b[:3] == b'\xef\xbb\xbf'
try:
    s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
except Exception:
    s = b.decode('gb18030'); enc = 'gb18030'
sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
t = s.replace(sep, '\n')

old = '''        //部位所属的皮肤没被 AddSkin 到当前皮肤时跳过（比如普通僵尸没有叠加 shuicao）
        bool is_base_skin = string.IsNullOrEmpty(part.sourceSkinName)
                             || part.sourceSkinName == "main"
                             || part.sourceSkinName == "default";
        //该部位所属的皮肤没有被 AddSkin 到当前皮肤时直接跳过（属于正常情况，不提示）
'''
new = '''        //部位所属的皮肤没被 AddSkin 到当前皮肤时直接跳过（属于正常情况，例如普通僵尸没叠加 shuicao）
        bool is_base_skin = string.IsNullOrEmpty(part.sourceSkinName)
                            || part.sourceSkinName == "main"
                            || part.sourceSkinName == "default";
'''
assert t.count(old) == 1, t.count(old)
t = t.replace(old, new, 1)
out = t.replace('\n', sep)
data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
if bom and enc == 'utf-8-sig':
    data = b'\xef\xbb\xbf' + data
open(p, 'wb').write(data)
print('comment tidied')

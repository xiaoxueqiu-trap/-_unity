import re

p = r'Assets\Resources\物体\僵尸\普僵\obj_pujiang.prefab'
b = open(p, 'rb').read()
bom = b[:3] == b'\xef\xbb\xbf'
try:
    s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
except Exception:
    s = b.decode('gb18030'); enc = 'gb18030'
sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
t = s.replace(sep, '\n')

# 真正的 shuicao 皮肤附件名（来自 zombie.json）
good = ['shuicao0', 'shuicao2', 'shuicao3', 'shuicao4']

blocks = t.split('\n- slotName: ')
fixed = 0
out = [blocks[0]]
for blk in blocks[1:]:
    if 'sourceSkinName: shuicao' in blk:
        # 替换 attachmentNames 列表
        new_list = 'attachmentNames:\n' + ''.join('    - %s\n' % n for n in good).rstrip('\n')
        blk2, n = re.subn(r'attachmentNames:\n(?:    - .*\n)+', new_list + '\n', blk, count=1)
        if n:
            fixed += 1
            blk = blk2
    out.append(blk)
t = '\n- slotName: '.join(out)

# 去掉多余空行
t = re.sub(r'\n{3,}', '\n\n', t)

outb = t.replace('\n', sep)
data = outb.encode('gb18030' if enc == 'gb18030' else 'utf-8')
if bom and enc == 'utf-8-sig':
    data = b'\xef\xbb\xbf' + data
open(p, 'wb').write(data)
print('fixed parts:', fixed)
i = t.find('sourceSkinName: shuicao')
print(t[i-200:i+400])

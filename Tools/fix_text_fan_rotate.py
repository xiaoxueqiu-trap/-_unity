CS = r'Assets\Resources\脚本\Event_text_fan.cs'
PF = r'Assets\Resources\物体\boss\第3期\芙兰\obj_boss10baobao.prefab'

raw = open(CS, 'rb').read()
s = raw.decode('utf-8-sig')
bom = raw[:3] == b'\xef\xbb\xbf'
nl = '\r\n' if '\r\n' in s else '\n'

# 1) 加 rotate_chars 参数
old_field = ('    [Tooltip("保持扇形整体还在原来的高度附近（上下居中）")]' + nl +
             '    public bool keep_centered = true;' + nl)
new_field = ('    [Tooltip("每个字是否跟着扇形旋转；关掉 = 字形保持正向，只把位置排成弧形")]' + nl +
             '    public bool rotate_chars = false;' + nl +
             nl +
             old_field)
assert s.count(old_field) == 1, 'field anchor'
s = s.replace(old_field, new_field, 1)

# 2) 旋转方向修正 + 可关闭
old_rot = ('                //每个字跟着切线转' + nl +
           '                rot = a * dir;' + nl)
new_rot = ('                //每个字跟着切线转（方向要去掉符号才是贴弧线的方向；rotate_chars 关掉时保持字形正向）' + nl +
           '                rot = rotate_chars ? -a * dir : 0f;' + nl)
assert s.count(old_rot) == 1, 'rot anchor'
s = s.replace(old_rot, new_rot, 1)

d = s.encode('utf-8')
if bom:
    d = b'\xef\xbb\xbf' + d
open(CS, 'wb').write(d)
print('cs patched; braces', s.count('{'), s.count('}'), 'lines', len(s.split(nl)))

# 3) prefab 补字段
p = open(PF, encoding='utf-8', errors='ignore').read()
if 'rotate_chars' in p:
    print('prefab already has rotate_chars')
else:
    i = p.find('guid: 4ea54dd4c2294ca384a12424949c78e8')
    j = p.find('  keep_centered: 1\n', i)
    assert j > 0
    p = p[:j] + '  keep_centered: 1\n  rotate_chars: 0\n' + p[j + len('  keep_centered: 1\n'):]
    open(PF, 'w', encoding='utf-8', newline='').write(p)
    print('prefab patched')

p = open(PF, encoding='utf-8', errors='ignore').read()
k = p.find('guid: 4ea54dd4c2294ca384a12424949c78e8')
start = p.rfind('--- !u!114', 0, k)
print(p[start:start + 650])

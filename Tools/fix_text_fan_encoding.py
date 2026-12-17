CS = r'Assets\Resources\脚本\Event_text_fan.cs'
PF = r'Assets\Resources\物体\boss\第3期\芙兰\obj_boss10baobao.prefab'

# 1) 代码改回 UTF-8 BOM + CRLF
raw = open(CS, 'rb').read()
try:
    text = raw.decode('utf-8-sig')
except Exception:
    text = raw.decode('gb18030')
text = text.replace('\r\n', '\n').replace('\n', '\r\n')
open(CS, 'wb').write(b'\xef\xbb\xbf' + text.encode('utf-8'))
print('cs re-encoded; braces', text.count('{'), text.count('}'), 'lines', len(text.split('\r\n')))

# 2) prefab 组件补 keep_centered 字段
s = open(PF, encoding='utf-8', errors='ignore').read()
if 'keep_centered' in s:
    print('prefab already has keep_centered')
else:
    old = '  invert: 0\n'
    # 只替换 Event_text_fan 那一段（guid 定位）
    key = 'guid: 4ea54dd4c2294ca384a12424949c78e8'
    i = s.find(key)
    assert i > 0, 'component not found'
    j = s.find('  invert: 0\n', i)
    assert j > 0, 'invert field not found'
    s = s[:j] + '  invert: 0\n  keep_centered: 1\n' + s[j + len(old):]
    open(PF, 'w', encoding='utf-8', newline='').write(s)
    print('prefab patched')

# 3) 打印组件最终内容
s = open(PF, encoding='utf-8', errors='ignore').read()
k = s.find('guid: 4ea54dd4c2294ca384a12424949c78e8')
start = s.rfind('--- !u!114', 0, k)
end = s.find('\n--- ', k)
print('=== component block ===')
print(s[start:end][:900])

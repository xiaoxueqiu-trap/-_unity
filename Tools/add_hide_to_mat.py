MAT = r'Assets\Resources\着色器\mat_boss_bg_fade.mat'
s = open(MAT, encoding='utf-8', errors='ignore').read()

if '_LeftHide' in s:
    print('already has hide params')
else:
    i = s.find('m_Floats:')
    j = s.find('m_Colors:', i)
    assert i > 0 and j > i, 'float block not found'
    block = s[i:j]
    print('current float block:', repr(block))
    # 保持原有顺序，在 _RightFade 后面插入两个隐藏参数
    line = '    - _RightFade:'
    k = block.find(line)
    assert k >= 0
    end = block.find('\n', k) + 1
    ins = '    - _LeftHide: 0\n    - _RightHide: 0\n'
    block2 = block[:end] + ins + block[end:]
    s = s[:i] + block2 + s[j:]
    open(MAT, 'w', encoding='utf-8', newline='').write(s)
    print('patched')

print()
print(open(MAT, encoding='utf-8', errors='ignore').read())

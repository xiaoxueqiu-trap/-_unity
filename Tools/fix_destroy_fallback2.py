import re

P = r'Assets\Resources\物体\控制\Event_plantwillset.cs'
raw = open(P, 'rb').read()
s = raw.decode('gb18030')
bom = raw[:3] == b'\xef\xbb\xbf'
nl = '\r\n'

pat = re.compile(
    r'(?P<ind>[ \t]*)if \(card_data\.更换的植物是否消失\)[ \t]*\r?\n'
    r'(?P<ind2>[ \t]*)\{[ \t]*\r?\n'
    r'[ \t]*//多格升级卡：把每一格里匹配到的植物都清掉[^\r\n]*\r?\n'
    r'(?P<ind3>[ \t]*)for \(int _ri = 0; _ri < replace_plants\.Count; _ri\+\+\)[ \t]*\r?\n'
    r'(?P=ind3)\{[ \t]*\r?\n'
    r'[ \t]*if \(replace_plants\[_ri\] != null\)[ \t]*\r?\n'
    r'[ \t]*Destroy\(replace_plants\[_ri\]\.gameObject\);[ \t]*\r?\n'
    r'(?P=ind3)\}[ \t]*\r?\n'
    r'(?P=ind3)replace_plants\.Clear\(\);[ \t]*\r?\n'
    r'(?P=ind2)\}'
)


def repl(m):
    ind = m.group('ind')
    ind2 = m.group('ind2')
    ind3 = m.group('ind3')
    out = [
        ind + 'if (card_data.更换的植物是否消失)',
        ind2 + '{',
        ind3 + '//多格升级卡：把每一格里匹配到的植物都清掉（如两棵玉米投手一起消失）',
        ind3 + 'if (replace_plants.Count > 0)',
        ind3 + '{',
        ind3 + '    for (int _ri = 0; _ri < replace_plants.Count; _ri++)',
        ind3 + '    {',
        ind3 + '        if (replace_plants[_ri] != null)',
        ind3 + '            Destroy(replace_plants[_ri].gameObject);',
        ind3 + '    }',
        ind3 + '    replace_plants.Clear();',
        ind3 + '}',
        ind3 + 'else if (mainplant != null)',
        ind3 + '    Destroy(mainplant.gameObject);',
        ind2 + '}',
    ]
    return nl.join(out)


s2, n = pat.subn(repl, s)
print('replaced', n)
assert n == 2, n

d = s2.encode('gb18030')
if bom:
    d = b'\xef\xbb\xbf' + d
open(P, 'wb').write(d)
print('braces', s2.count('{'), s2.count('}'))

P = r'Assets\Resources\脚本\boss_script.cs'
raw = open(P, 'rb').read()
bom = raw[:3] == b'\xef\xbb\xbf'
s = raw.decode('utf-8-sig')
nl = '\r\n' if '\r\n' in s else '\n'

OLD_SIG = '    public static bool plant_kill(Vector3 pos1, Vector3 pos2,float bean_height = -1,float self_tery = -1,Action<plantparent> action = null)' + nl
NEW_SIG = (
    '    public static bool plant_kill(Vector3 pos1, Vector3 pos2,float bean_height = -1,float self_tery = -1,Action<plantparent> action = null)' + nl +
    '    {' + nl +
    '        return plant_kill_impl(pos1, pos2, bean_height, self_tery, action, null);' + nl +
    '    }' + nl +
    nl +
    '    //按格子强杀：范围内每个格子只要有植物就整格杀掉，并且该格只回调一次（格子里有几棵植物都只回调一次）' + nl +
    '    public static bool plant_kill_cell(Vector3 pos1, Vector3 pos2, Action<Vector3Int> on_cell_killed, float bean_height = -1, float self_tery = -1)' + nl +
    '    {' + nl +
    '        return plant_kill_impl(pos1, pos2, bean_height, self_tery, null, on_cell_killed);' + nl +
    '    }' + nl +
    nl +
    '    static bool plant_kill_impl(Vector3 pos1, Vector3 pos2, float bean_height, float self_tery, Action<plantparent> action, Action<Vector3Int> on_cell_killed)' + nl
)
assert s.count(OLD_SIG) == 1, ('sig', s.count(OLD_SIG))
start = s.index(OLD_SIG)
s = s.replace(OLD_SIG, NEW_SIG, 1)
body_start = start + len(NEW_SIG)

# 1) impl 内第一次出现的 var pos = new Vector3Int(x, y);
OLD_CELL = '                var pos = new Vector3Int(x, y);' + nl
i = s.index(OLD_CELL, body_start)
assert i > body_start
s = s[:i] + OLD_CELL + '                bool _cell_had_plant = is_plant;   //这一格处理前是否已有植物被处理' + nl + s[i + len(OLD_CELL):]

# 2) impl 内的 return is_plant; 结算处（取 impl 之后第一个）
OLD_TAIL = '        return is_plant;' + nl + '    }' + nl
j = s.index(OLD_TAIL, body_start)
before = s[:j]
# 往回找到这一格的收尾：在 return 之前插入回调
insert = ('                if (on_cell_killed != null && is_plant != _cell_had_plant)' + nl +
          '                    on_cell_killed(pos);   //这一格有植物：整格只回调一次' + nl)
# 找到 return 前最近的 "            }" + nl + "        }" + nl 结构
marker = '                }' + nl + '            }' + nl + '        }' + nl
k = before.rindex(marker)
s = s[:k + len('                }' + nl)] + insert + s[k + len('                }' + nl):]

data = s.encode('utf-8')
if bom:
    data = b'\xef\xbb\xbf' + data
open(P, 'wb').write(data)
print('patched; braces', s.count('{'), s.count('}'))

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
s = s.replace(OLD_SIG, NEW_SIG, 1)

# 每个格子记录进入前状态
OLD_CELL = '                var pos = new Vector3Int(x, y);' + nl
NEW_CELL = ('                var pos = new Vector3Int(x, y);' + nl +
            '                bool _cell_had_plant = is_plant;   //这一格处理前，是否已经有植物被处理' + nl)
assert s.count(OLD_CELL) == 1, ('cell', s.count(OLD_CELL))
s = s.replace(OLD_CELL, NEW_CELL, 1)

# 格子处理完，若这一格有植物则回调一次
OLD_END = ('                    }' + nl +
           '                }' + nl +
           '            }' + nl +
           '        }' + nl +
           '        return is_plant;' + nl +
           '    }' + nl)
NEW_END = ('                    }' + nl +
           '                }' + nl +
           '                if (on_cell_killed != null && is_plant != _cell_had_plant)' + nl +
           '                    on_cell_killed(pos);   //这一格有植物：整格只回调一次' + nl +
           '            }' + nl +
           '        }' + nl +
           '        return is_plant;' + nl +
           '    }' + nl)
assert s.count(OLD_END) == 1, ('end', s.count(OLD_END))
s = s.replace(OLD_END, NEW_END, 1)

data = s.encode('utf-8')
if bom:
    data = b'\xef\xbb\xbf' + data
open(P, 'wb').write(data)
print('patched; braces', s.count('{'), s.count('}'))

import re

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e, b[:3] == b'\xef\xbb\xbf'
        except Exception:
            pass
    raise RuntimeError('decode ' + p)

def write(p, s, enc, bom):
    d = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
    if bom and enc == 'utf-8-sig':
        d = b'\xef\xbb\xbf' + d
    open(p, 'wb').write(d)

# ============ 1) gongyuan_parent：睡眠属性加"已扣过"标记 ============
p = r'Assets\Resources\物体\僵尸\gongyuan_parent.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'

old = ('    //睡觉状态：只有植物会累计 global.plant_sleep_num，醒来时减回去' + nl +
       '    [SerializeField] [HideInInspector] private bool _sleep;' + nl +
       '    public bool sleep' + nl +
       '    {' + nl +
       '        get { return _sleep; }' + nl +
       '        set' + nl +
       '        {' + nl +
       '            if (_sleep == value)' + nl +
       '                return;' + nl +
       '            _sleep = value;' + nl +
       '            if (this is plantparent)' + nl +
       '            {' + nl +
       '                if (value)' + nl +
       '                    global.plant_sleep_num += 1;' + nl +
       '                else if (global.plant_sleep_num > 0)' + nl +
       '                    global.plant_sleep_num -= 1;' + nl +
       '            }' + nl +
       '        }' + nl +
       '    }' + nl)
new = ('    //睡觉状态：只有植物会累计 global.plant_sleep_num，醒来时减回去' + nl +
       '    [SerializeField] [HideInInspector] private bool _sleep;' + nl +
       '    //这株植物因为被禁用/销毁，睡觉计数已经被扣掉（重新启用时要还回去，避免重复计数）' + nl +
       '    [HideInInspector] public bool sleep_count_removed = false;' + nl +
       '    public bool sleep' + nl +
       '    {' + nl +
       '        get { return _sleep; }' + nl +
       '        set' + nl +
       '        {' + nl +
       '            if (_sleep == value)' + nl +
       '                return;' + nl +
       '            _sleep = value;' + nl +
       '            if (this is plantparent)' + nl +
       '            {' + nl +
       '                if (value)' + nl +
       '                {' + nl +
       '                    if (!sleep_count_removed)' + nl +
       '                        global.plant_sleep_num += 1;' + nl +
       '                }' + nl +
       '                else if (sleep_count_removed)' + nl +
       '                {' + nl +
       '                    //之前已经因为禁用扣过了，这里不重复扣' + nl +
       '                    sleep_count_removed = false;' + nl +
       '                }' + nl +
       '                else if (global.plant_sleep_num > 0)' + nl +
       '                    global.plant_sleep_num -= 1;' + nl +
       '            }' + nl +
       '        }' + nl +
       '    }' + nl)
assert s.count(old) == 1, 'sleep property'
s = s.replace(old, new, 1)
write(p, s, enc, bom)
print('gongyuan_parent patched; braces', s.count('{'), s.count('}'))

# ============ 2) plantparent：delete_this 扣计数；OnEnable 还计数 ============
p = r'Assets\Resources\物体\植物\plantparent.cs'
s, enc, bom = read(p)
nl = '\r\n' if '\r\n' in s else '\n'

old_del = ('            //睡着的植物被销毁/禁用：不再需要咖啡豆，计数 -1（走 sleep 属性，同时避免复活后重复计数）' + nl +
           '            if (sleep)' + nl +
           '                sleep = false;' + nl)
new_del = ('            //睡着的植物被销毁/禁用：不再需要咖啡豆，计数 -1（重新启用时会在 OnEnable 里还回去）' + nl +
           '            if (sleep && !sleep_count_removed)' + nl +
           '            {' + nl +
           '                sleep_count_removed = true;' + nl +
           '                if (global.plant_sleep_num > 0)' + nl +
           '                    global.plant_sleep_num -= 1;' + nl +
           '            }' + nl)
assert s.count(old_del) == 1, 'delete_this hook'
s = s.replace(old_del, new_del, 1)

old_en = ('            is_delete_this = false;' + nl +
          '            is_delete_nospeed = false;' + nl)
new_en = ('            is_delete_this = false;' + nl +
          '            is_delete_nospeed = false;' + nl +
          '            //复活/重新启用：如果之前因为禁用扣掉了睡觉计数，这里还回去' + nl +
          '            if (sleep_count_removed)' + nl +
          '            {' + nl +
          '                sleep_count_removed = false;' + nl +
          '                if (sleep)' + nl +
          '                    global.plant_sleep_num += 1;' + nl +
          '            }' + nl)
assert s.count(old_en) == 1, 'OnEnable hook'
s = s.replace(old_en, new_en, 1)
write(p, s, enc, bom)
print('plantparent patched; braces', s.count('{'), s.count('}'))

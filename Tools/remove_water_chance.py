p = r'Assets\Resources\物体\控制\Event_fightcontrol.cs'
b = open(p, 'rb').read()
s = None
for e in ('utf-8-sig', 'gb18030'):
    try:
        s = b.decode(e); enc = e; break
    except Exception:
        pass
bom = b[:3] == b'\xef\xbb\xbf'
nl = '\r\n' if '\r\n' in s else '\n'

# 1) 去掉概率字段
old_field = ('    //水陆两栖的僵尸，到水路的概率' + nl +
             '    [Range(0f, 1f)] [SerializeField] private float water_spawn_chance = 0.35f;' + nl)
assert s.count(old_field) == 1, 'field'
s = s.replace(old_field, '', 1)

# 2) 七波后两栖：不再按概率，正常所有路都可能
old_branch = ('        else' + nl +
              '        {' + nl +
              '            //水陆两栖，第七波之后：按概率决定这次走水路还是正常路' + nl +
              '            if (UnityEngine.Random.value < water_spawn_chance)' + nl +
              '            {' + nl +
              '                allow_normal = false;' + nl +
              '                allow_water = true;' + nl +
              '            }' + nl +
              '            else' + nl +
              '            {' + nl +
              '                allow_normal = true;' + nl +
              '                allow_water = false;' + nl +
              '            }' + nl +
              '        }' + nl)
new_branch = ('        else' + nl +
              '        {' + nl +
              '            //水陆两栖，第七波之后：正常路和水路都算，每条路概率相同' + nl +
              '            allow_normal = true;' + nl +
              '            allow_water = true;' + nl +
              '        }' + nl)
assert s.count(old_branch) == 1, 'branch'
s = s.replace(old_branch, new_branch, 1)

d = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
if bom and enc == 'utf-8-sig':
    d = b'\xef\xbb\xbf' + d
open(p, 'wb').write(d)
print('patched; braces', s.count('{'), s.count('}'))
print()
L = s.replace('\r', '').split('\n')
for i, l in enumerate(L):
    if 'water_start_wave' in l or '水陆两栖，第七波' in l:
        for k in range(max(0, i - 3), min(len(L), i + 8)):
            print('%4d %s' % (k + 1, L[k][:140]))
        print('---')

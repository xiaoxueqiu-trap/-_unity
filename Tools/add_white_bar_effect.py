import re

P = r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10blood.cs'
b = open(P, 'rb').read()
enc = None
for e in ('utf-8-sig', 'gb18030'):
    try:
        s = b.decode(e); enc = e; break
    except Exception:
        pass
bom = b[:3] == b'\xef\xbb\xbf'
nl = '\r\n' if '\r\n' in s else '\n'
print('enc', enc, 'bom', bom)

# 1) 字段
anchor = '    private bool is_alpha = false;' + nl
fields = ('    [Header("白条追赶")]' + nl +
          '    public float white_speed = 0.45f;      //白条每秒减少的比例（1 = 满条）' + nl +
          '    public float white_delay_time = 0.35f; //掉血后白条停顿时间' + nl +
          '    private float white_delay = 0f;' + nl +
          '    private float last_progress = 1f;' + nl)
assert anchor in s, 'field anchor'
s = s.replace(anchor, anchor + fields, 1)

# 2) Update 里的血条逻辑
old = ('            var allhp = main_boss.hp;' + nl +
       '            var now_progress = allhp / hp;' + nl +
       '            mask.localScale = new Vector3(now_progress, 2, 1);' + nl)
new = ('            var allhp = main_boss.hp;' + nl +
       '            var now_progress = allhp / hp;' + nl +
       '            //黄条瞬间到位' + nl +
       '            mask.localScale = new Vector3(now_progress, 2, 1);' + nl +
       nl +
       '            //白条：掉血后停顿一下，再慢慢缩到黄条的位置；回血/初始化时直接对齐' + nl +
       '            if (white_mask != null)' + nl +
       '            {' + nl +
       '                if (now_progress < last_progress)' + nl +
       '                    white_delay = white_delay_time;' + nl +
       '                last_progress = now_progress;' + nl +
       nl +
       '                var ws = white_mask.localScale;' + nl +
       '                if (ws.x > now_progress + 0.0001f)' + nl +
       '                {' + nl +
       '                    if (white_delay > 0f)' + nl +
       '                        white_delay -= Time.deltaTime;' + nl +
       '                    else' + nl +
       '                        ws.x = Mathf.MoveTowards(ws.x, now_progress, white_speed * Time.deltaTime);' + nl +
       '                }' + nl +
       '                else if (ws.x < now_progress)' + nl +
       '                    ws.x = now_progress;' + nl +
       '                white_mask.localScale = new Vector3(ws.x, ws.y, ws.z);' + nl +
       '            }' + nl)
assert s.count(old) == 1, s.count(old)
s = s.replace(old, new, 1)

data = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
if bom and enc == 'utf-8-sig':
    data = b'\xef\xbb\xbf' + data
open(P, 'wb').write(data)
print('patched; braces', s.count('{'), s.count('}'))

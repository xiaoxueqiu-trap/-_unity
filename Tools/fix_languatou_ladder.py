import os, re

def read(p):
    b = open(p, 'rb').read()
    bom = b[:3] == b'\xef\xbb\xbf'
    try:
        s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
    except Exception:
        s = b.decode('gb18030'); enc = 'gb18030'
    sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
    return s.replace('\r\n', '\n').replace('\r', '\n'), enc, bom, sep

def write(p, t, enc, bom, sep):
    out = t.replace('\n', sep)
    data = out.encode('gb18030' if enc == 'gb18030' else 'utf-8')
    if bom and enc == 'utf-8-sig':
        data = b'\xef\xbb\xbf' + data
    open(p, 'wb').write(data)

def find_file(name, sub):
    for dp, dn, fs in os.walk(sub):
        if name in fs:
            return os.path.join(dp, name)
    return None

# ===== 1) Event_languatou.cs =====
p = find_file('Event_languatou.cs', r'Assets\Resources')
t, enc, bom, sep = read(p)
old = '''        if (ladder)
        {
            ladder.position = transform.position;
            _ladder.plant = this;
            ladder.gameObject.SetActive(false);
        }
'''
new = '''        if (ladder)
        {
            ladder.position = transform.position;
            //兜底：prefab 引用若没读到（升级/丢失），退回旧逻辑从 ladder 上取组件
            if (_ladder == null)
                _ladder = ladder.GetComponent<Event_ladder>();
            if (_ladder != null)
            {
                _ladder.plant = this;
                if (ladder_re == null)
                    ladder_re = _ladder.transform.GetChild(0).GetChild(0).GetComponent<SpriteRenderer>();
            }
            ladder.gameObject.SetActive(false);
        }
'''
assert t.count(old) == 1, ('languatou', t.count(old))
t = t.replace(old, new, 1)
assert t.count('{') == t.count('}'), (t.count('{'), t.count('}'))
write(p, t, enc, bom, sep)
print('Event_languatou.cs patched (enc %s)' % enc)

# ===== 2) plantparent.cs init 里 ladder_event 兜底 =====
p = find_file('plantparent.cs', r'Assets\Resources')
t, enc, bom, sep = read(p)
old = '''        if (ladder)
        {
            ladder.position = transform.position;
            ladder_event.plant = this;
            //创建者赋值完字段后立刻初始化（否则梯子首次被用到时 Awake 可能还没跑，main_child 为空）
            ladder_event.Event_Init_Set();
            ladder.gameObject.SetActive(false);
        }
'''
new = '''        if (ladder)
        {
            ladder.position = transform.position;
            //兜底：prefab 引用若没读到（升级/丢失），退回旧逻辑从 ladder 上取组件
            if (ladder_event == null)
                ladder_event = ladder.GetComponent<Event_ladder>();
            if (ladder_event != null)
            {
                ladder_event.plant = this;
                //创建者赋值完字段后立刻初始化（否则梯子首次被用到时 Awake 可能还没跑，main_child 为空）
                ladder_event.Event_Init_Set();
            }
            ladder.gameObject.SetActive(false);
        }
'''
assert t.count(old) == 1, ('plantparent', t.count(old))
t = t.replace(old, new, 1)
assert t.count('{') == t.count('}'), (t.count('{'), t.count('}'))
write(p, t, enc, bom, sep)
print('plantparent.cs patched (enc %s)' % enc)

# ===== 3) obj_languatou.prefab：_ladder 指向与 ladder_event 相同的 stripped 引用 =====
p = find_file('obj_languatou.prefab', r'Assets\Resources')
t, enc, bom, sep = read(p)
old = '_ladder: {fileID: 5502246522727053192}'
new = '_ladder: {fileID: 1080809287820502643}'
assert t.count(old) == 1, ('prefab _ladder', t.count(old))
t = t.replace(old, new, 1)
write(p, t, enc, bom, sep)
print('obj_languatou.prefab _ladder repointed -> 1080809287820502643')

import os, shutil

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
    data = t.replace('\n', sep).encode('gb18030' if enc == 'gb18030' else 'utf-8')
    if bom and enc == 'utf-8-sig':
        data = b'\xef\xbb\xbf' + data
    open(p, 'wb').write(data)

bak = r'Tools\BeforeFightDataPointsGrowth'
os.makedirs(bak, exist_ok=True)

# 1) Fight_data.cs
p = r'Assets\Resources\文件ass\战斗全局数据\Fight_data.cs'
shutil.copy2(p, os.path.join(bak, 'Fight_data.cs'))
t, enc, bom, sep = read(p)
old = '''    public int 初始出怪点数;
    public int 出怪点数上限 = 50;
'''
new = '''    public int 初始出怪点数;
    [Header("每隔3波，出怪点数增加这个值")]
    public int 出怪点数增长值;
    public int 出怪点数上限 = 50;
    [Header("勾选后出怪不受波数限制（任意波都满足出现旗帜条件）")]
    public bool 出怪是否无限制;
'''
assert t.count(old) == 1, ('fight_data field', t.count(old))
t = t.replace(old, new, 1)
assert t.count('{') == t.count('}')
write(p, t, enc, bom, sep)
print('Fight_data.cs patched')

# 2) Event_fightcontrol.cs
p = r'Assets\Resources\物体\控制\Event_fightcontrol.cs'
if not os.path.exists(p):
    for dp, dn, fs in os.walk('Assets'):
        if 'Event_fightcontrol.cs' in fs:
            p = os.path.join(dp, 'Event_fightcontrol.cs'); break
assert os.path.exists(p), 'fightcontrol not found'
shutil.copy2(p, os.path.join(bak, 'Event_fightcontrol.cs'))
t, enc, bom, sep = read(p)

old = '        global.comes = (1 + (global.flag / 3)) * global.fight_data.初始出怪点数;\n'
new = '        global.comes = global.fight_data.初始出怪点数 + (global.flag / 3) * global.fight_data.出怪点数增长值;\n'
assert t.count(old) == 1, ('comes formula', t.count(old))
t = t.replace(old, new, 1)

old = '                if (global.comes >= _data.出怪等级 && global.flag >= _data.出现旗帜)\n'
new = '                if (global.comes >= _data.出怪等级 && (global.fight_data.出怪是否无限制 || global.flag >= _data.出现旗帜))\n'
assert t.count(old) == 1, ('spawn gate', t.count(old))
t = t.replace(old, new, 1)

old = '                if(global.flag >= hete.出现旗帜)\n'
new = '                if(global.fight_data.出怪是否无限制 || global.flag >= hete.出现旗帜)\n'
assert t.count(old) == 1, ('hete gate', t.count(old))
t = t.replace(old, new, 1)

assert t.count('{') == t.count('}')
write(p, t, enc, bom, sep)
print('Event_fightcontrol.cs patched')

# 3) 现有 Fight_data 资产补字段：增长值默认 = 初始出怪点数（保持原来翻倍的效果），是否无限制 = 0
d = r'Assets\Resources\文件ass\战斗全局数据'
INIT = '"\\u521D\\u59CB\\u51FA\\u602A\\u70B9\\u6570": '
GROW = '"\\u51FA\\u602A\\u70B9\\u6570\\u589E\\u957F\\u503C": '
CAP = '"\\u51FA\\u602A\\u70B9\\u6570\\u4E0A\\u9650": '
UNLIM = '"\\u51FA\\u602A\\u662F\\u5426\\u65E0\\u9650\\u5236": '
n = 0
for f in sorted(os.listdir(d)):
    if not f.endswith('.asset'):
        continue
    p = os.path.join(d, f)
    raw = open(p, 'rb').read()
    bom = raw[:3] == b'\xef\xbb\xbf'
    s = raw.decode('utf-8-sig') if bom else raw.decode('utf-8', errors='replace')
    sep = '\r\n' if '\r\n' in s else ('\r' if '\r' in s else '\n')
    t = s.replace('\r\n', '\n')
    lines = t.split('\n')
    if any(l.startswith(GROW) for l in lines) or any(l.startswith(UNLIM) for l in lines):
        print('skip already', f); continue
    init_val = None
    out = []
    for l in lines:
        out.append(l)
        st = l.lstrip()
        ind = l[:len(l) - len(st)]
        if st.startswith(INIT):
            init_val = st[len(INIT):].strip()
            out.append(ind + GROW + (init_val if init_val is not None else '0'))
        elif st.startswith(CAP):
            out.append(ind + UNLIM + '0')
    assert init_val is not None, f
    shutil.copy2(p, os.path.join(bak, f))
    data = '\n'.join(out).replace('\n', sep).encode('utf-8')
    if bom:
        data = b'\xef\xbb\xbf' + data
    open(p, 'wb').write(data)
    n += 1
    print('asset', f, '增长值 =', init_val)
print('assets patched', n)

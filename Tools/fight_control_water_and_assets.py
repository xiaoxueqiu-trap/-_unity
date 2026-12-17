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

# 1) 无限制时水路也可从任意波出现
p = r'Assets\Resources\物体\控制\Event_fightcontrol.cs'
if not os.path.exists(p):
    for dp, dn, fs in os.walk('Assets'):
        if 'Event_fightcontrol.cs' in fs:
            p = os.path.join(dp, 'Event_fightcontrol.cs'); break
if not os.path.exists(os.path.join(bak, 'Event_fightcontrol.cs')):
    shutil.copy2(p, os.path.join(bak, 'Event_fightcontrol.cs'))
t, enc, bom, sep = read(p)
old = '        else if (global.flag < water_start_wave)\n'
new = '        else if (!global.fight_data.出怪是否无限制 && global.flag < water_start_wave)\n'
if old in t:
    assert t.count(old) == 1
    t = t.replace(old, new, 1)
    assert t.count('{') == t.count('}')
    write(p, t, enc, bom, sep)
    print('water_start_wave bypass added')
else:
    print('water bypass already/not found:', '出怪是否无限制' in t)

# 2) 现有 Fight_data 资产补字段：增长值 = 初始出怪点数（保持原来翻倍效果），是否无限制 = 0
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
    if any(l.strip().startswith(GROW) for l in lines) or any(l.strip().startswith(UNLIM) for l in lines):
        print('skip already', f); continue
    init_val = None
    out = []
    for l in lines:
        out.append(l)
        st = l.lstrip()
        ind = l[:len(l) - len(st)]
        if st.startswith(INIT):
            init_val = st[len(INIT):].strip()
            out.append(ind + GROW + init_val)
        elif st.startswith(CAP):
            out.append(ind + UNLIM + '0')
    assert init_val is not None, f
    if not os.path.exists(os.path.join(bak, f)):
        shutil.copy2(p, os.path.join(bak, f))
    data = '\n'.join(out).replace('\n', sep).encode('utf-8')
    if bom:
        data = b'\xef\xbb\xbf' + data
    open(p, 'wb').write(data)
    n += 1
    print('asset', f, '增长值 =', init_val)
print('assets patched', n)

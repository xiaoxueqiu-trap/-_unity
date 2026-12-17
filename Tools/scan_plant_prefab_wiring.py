import os, re

def read(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e)
        except Exception:
            pass

root = r'Assets\Resources\物体\植物'
# 脚本 guid
script_guid = {}
for dp, dn, fs in os.walk(root):
    for f in fs:
        if f.endswith('.cs') and os.path.exists(os.path.join(dp, f + '.meta')):
            s = read(os.path.join(dp, f + '.meta'))
            m = re.search(r'guid:\s*([0-9a-f]{32})', s)
            if m:
                script_guid[m.group(1)] = f[:-3]

# 预编译：跳过辅助脚本
targets = set(n for n in script_guid.values() if n.startswith('Event_') or n == 'Event_jianongpao')

# 每个 prefab 中脚本组件块的字段情况
for dp, dn, fs in os.walk(root):
    for f in sorted(fs):
        if not f.endswith('.prefab'):
            continue
        p = os.path.join(dp, f)
        s = read(p)
        guids = set(re.findall(r'm_Script: \{fileID: 11500000, guid: ([0-9a-f]{32})', s))
        hit = [script_guid[g] for g in guids if g in script_guid and script_guid[g] in targets]
        if not hit:
            continue
        fields = {}
        for k in ['main:', 'sorting_group:', 'main_child:', '_renderer:', 'skeletonAnimation:', 'sorting_group2:']:
            fields[k] = k in s
        print('%-34s script=%-28s %s' % (f, ','.join(hit), ''.join('+' if v else '-' for v in fields.values())))

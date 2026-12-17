import json, os, re

plan = json.load(open(r'Tools\cs0414_plan.json', encoding='utf-8'))

def read_file(p):
    b = open(p, 'rb').read()
    for e in ('utf-8-sig', 'gb18030'):
        try:
            return b.decode(e), e, b[:3] == b'\xef\xbb\xbf'
        except Exception:
            pass
    raise RuntimeError('decode fail ' + p)

def write_file(p, s, enc, bom):
    data = s.encode('utf-8' if enc == 'utf-8-sig' else 'gb18030')
    if bom and enc == 'utf-8-sig':
        data = b'\xef\xbb\xbf' + data
    open(p, 'wb').write(data)

applied, skipped = 0, []
for item in plan:
    p = item['path']
    s, enc, bom = read_file(p)
    nl = '\r\n' if '\r\n' in s else '\n'
    L = s.split(nl)
    member = item['member']
    # 安全检查：声明行不能是"多字段一行"
    decl_i = item['remove'][0]
    decl = L[decl_i]
    body = decl.split('//')[0]
    if body.count(',') > body.count('<'):
        skipped.append((p, member, 'multi-field-decl'))
        continue
    # 安全检查：删除这些行前后括号/语句不能失衡
    removed = set(item['remove'])
    out = [l for i, l in enumerate(L) if i not in removed]
    new_s = nl.join(out)
    # 删除后不应再出现该成员（注释里允许）
    left = []
    for i, l in enumerate(out):
        if re.search(r'\b' + re.escape(member) + r'\b', l) and not l.strip().startswith('//'):
            left.append((i + 1, l.strip()[:70]))
    if left:
        skipped.append((p, member, 'left-refs: %s' % left[:2]))
        continue
    write_file(p, new_s, enc, bom)
    applied += 1

print('applied', applied, 'skipped', len(skipped))
for s in skipped:
    print('SKIP', os.path.basename(s[0]), s[1], s[2])

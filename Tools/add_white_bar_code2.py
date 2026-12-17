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

FIELDS = ('    [Header("白条追赶")]\n'
          '    public float white_speed = 0.45f;      //白条每秒减少的比例（1 = 满条）\n'
          '    public float white_delay_time = 0.35f; //掉血后白条停顿时间\n'
          '    private float white_delay = 0f;\n'
          '    private float last_progress = 1f;\n'
          '    private SpriteRenderer white_sr;\n')

BAR_CODE = ('                //白条：掉血后停顿一下，再慢慢缩到黄条的位置；回血时直接对齐\n'
            '                if (white_mask != null)\n'
            '                {\n'
            '                    if (now_progress < last_progress)\n'
            '                        white_delay = white_delay_time;\n'
            '                    last_progress = now_progress;\n'
            '\n'
            '                    var ws = white_mask.localScale;\n'
            '                    if (ws.x > now_progress + 0.0001f)\n'
            '                    {\n'
            '                        if (white_delay > 0f)\n'
            '                            white_delay -= Time.deltaTime;\n'
            '                        else\n'
            '                            ws.x = Mathf.MoveTowards(ws.x, now_progress, white_speed * Time.deltaTime);\n'
            '                    }\n'
            '                    else if (ws.x < now_progress)\n'
            '                        ws.x = now_progress;\n'
            '                    white_mask.localScale = new Vector3(ws.x, mask.localScale.y, ws.z);\n'
            '                }\n')

def patch(path, field_anchor):
    s, enc, bom = read(path)
    nl = '\r\n' if '\r\n' in s else '\n'

    # 1) 字段
    assert field_anchor in s, (path, 'anchor')
    s = s.replace(field_anchor, field_anchor + nl + FIELDS.replace('\n', nl).rstrip(nl), 1)

    # 2) 同步白条 alpha（xuetiao_sr.color 的每一处）
    pat = re.compile(r'^( *)(xuetiao_sr\.color = new Color\(1, 1, 1, alpha\);)', re.M)
    def repl(m):
        ind = m.group(1)
        return (ind + m.group(2) + nl +
                ind + 'if (white_sr != null)' + nl +
                ind + '    white_sr.color = new Color(1, 1, 1, alpha);')
    s, n = pat.subn(repl, s)
    print('  alpha sync sites:', n)

    # 3) 第一次出现前找白条渲染器
    m = pat.search(s)
    assert m, (path, 'no xuetiao_sr.color')
    init = ('        var _white_t = transform.Find("main/white_xuetiao");' + nl +
            '        if (_white_t != null)' + nl +
            '            white_sr = _white_t.GetComponent<SpriteRenderer>();' + nl)
    s = s[:m.start()] + init + s[m.start():]

    # 4) 血条逻辑里加白条
    old = '                mask.localScale = new Vector3(now_progress, 2, 1);' + nl
    assert old in s, (path, 'mask line')
    s = s.replace(old, old + BAR_CODE.replace('\n', nl), 1)

    write(path, s, enc, bom)
    print('patched', path, 'braces', s.count('{'), s.count('}'))

patch(r'Assets\Resources\物体\boss\第1期\Event_boss1blood.cs', '    private float appear_time = 2f;')
patch(r'Assets\Resources\物体\boss\第4期\骚灵三姐妹\Event_boss7blood.cs', '    private float bgm_time = 0;')

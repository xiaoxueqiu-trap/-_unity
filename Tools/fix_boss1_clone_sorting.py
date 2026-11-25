import os

NL = '\r\n'

def rd(p):
    b = open(p, 'rb').read()
    enc = 'gb18030'
    try:
        s = b.decode('utf-8-sig'); enc = 'utf-8-sig'
    except Exception:
        s = b.decode('gb18030'); enc = 'gb18030'
    return s, enc

def wr(p, s, enc):
    open(p, 'wb').write((b'\xef\xbb\xbf' if enc == 'utf-8-sig' else b'') + s.encode(enc if enc == 'utf-8-sig' else 'gb18030'))

# ================= bossparent =================
P = r'Assets\Resources\物体\boss\bossparent.cs'
s, enc = rd(P)

# 1) 字段
old = '    [HideInInspector] public int temp_sortingOrder;' + NL
new = (old +
       '    //排序由创建它的boss统一管理（自己不走 zhanwei_set）' + NL +
       '    [HideInInspector] public bool no_zhanwei_set = false;' + NL)
assert s.count(old) == 1, ('field', s.count(old))
s = s.replace(old, new)

# 2) zhanwei_set 里加早退
old = ('    public override void zhanwei_set()' + NL +
       '    {' + NL +
       '        if (is_in_war)' + NL)
new = ('    public override void zhanwei_set()' + NL +
       '    {' + NL +
       '        if (no_zhanwei_set)' + NL +
       '            return;' + NL +
       NL +
       '        if (is_in_war)' + NL)
assert s.count(old) == 1, ('zhanwei', s.count(old))
s = s.replace(old, new)

# 3) 新增 set_sorting（放在 zhanwei_set 之后）
old = ('            sorting_group.sortingLayerName = "layer_boss";' + NL +
       '            sorting_group.sortingOrder = temp_sortingOrder;' + NL +
       '        }' + NL +
       '    }' + NL +
       '    protected virtual bool is_appear()' + NL)
new = ('            sorting_group.sortingLayerName = "layer_boss";' + NL +
       '            sorting_group.sortingOrder = temp_sortingOrder;' + NL +
       '        }' + NL +
       '    }' + NL +
       '    //直接设置排序（给由其它boss创建、排序由创建者统一管理的boss用）' + NL +
       '    public void set_sorting(string layer, int order)' + NL +
       '    {' + NL +
       '        if (sorting_group == null)' + NL +
       '            return;' + NL +
       '' + NL +
       '        sorting_group.sortingLayerName = layer;' + NL +
       '        sorting_group.sortingOrder = order;' + NL +
       '    }' + NL +
       '    protected virtual bool is_appear()' + NL)
assert s.count(old) == 1, ('set_sorting', s.count(old))
s = s.replace(old, new)

wr(P, s, enc)
print('patched bossparent')

# ================= Event_boss1 =================
P = r'Assets\Resources\物体\boss\第1期\Event_boss1.cs'
s, enc = rd(P)

# 1) 创建克隆时标记为"排序由本体管理"
old = '                    other_boss1.other_boss1 = this;' + NL
new = (old +
       '                    other_boss1.no_zhanwei_set = true;' + NL)
assert s.count(old) == 1, ('clone flag', s.count(old))
s = s.replace(old, new)

# 2) 加 LateUpdate，把克隆始终压到本体下面 1 层
old = ('    // Update is called once per frame' + NL +
       '    protected override void Update()' + NL)
new = ('    protected override void LateUpdate()' + NL +
       '    {' + NL +
       '        base.LateUpdate();' + NL +
       '        //召唤出来的另一个boss始终排在本体后面一格' + NL +
       '        if (no_zhanwei_set)' + NL +
       '            return;' + NL +
       '' + NL +
       '        if (other_boss1 != null && other_boss1 != this)' + NL +
       '        {' + NL +
       '            other_boss1.no_zhanwei_set = true;' + NL +
       '            other_boss1.set_sorting(sorting_group.sortingLayerName, sorting_group.sortingOrder - 1);' + NL +
       '        }' + NL +
       '    }' + NL +
       NL +
       '    // Update is called once per frame' + NL +
       '    protected override void Update()' + NL)
assert s.count(old) == 1, ('lateupdate', s.count(old))
s = s.replace(old, new)

wr(P, s, enc)
print('patched Event_boss1')

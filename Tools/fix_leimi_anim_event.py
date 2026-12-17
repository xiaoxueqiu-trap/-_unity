NL = chr(13) + chr(10)
p = r'Assets\Resources\物体\boss\第3期\芙兰\Event_boss10_leimi.cs'
b = open(p, 'rb').read()
s = b.decode('gb18030')

old = ('    public void anim_event(int _event)' + NL +
       '    {' + NL +
       '        switch (_event)' + NL)
new = ('    //动画事件统一走 bossparent 的虚方法 anim_event()（Event_boss_event 转发时只调用无参版本），' + NL +
       '    //事件编号放在 event_num 里；原来的 anim_event(int) 签名不会被调用到，导致标枪从不生成' + NL +
       '    public override void anim_event()' + NL +
       '    {' + NL +
       '        switch (event_num)' + NL)
assert s.count(old) == 1, s.count(old)
s = s.replace(old, new)
open(p, 'wb').write(s.encode('gb18030'))
print('patched Event_boss10_leimi anim_event override')

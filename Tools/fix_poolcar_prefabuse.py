p = r'Assets\Resources\物体\杂项\Event_poolcar.cs'
s = open(p, encoding='utf-8').read()

# 1) 新增 ScriptableObject 引用字段（不依赖 zombie_normal 的 protected 字段）
old = '    [SerializeField] private AudioClip out_water_sound;'
new = ('    [SerializeField] private AudioClip out_water_sound;\n'
       '    //留空时用这个 ScriptableObject 里的 inwater_sound（和僵尸同一个资源）\n'
       '    [SerializeField] private zombie_normal_prefab_use zombie_prefab_use;')
assert s.count(old) == 1
s = s.replace(old, new, 1)

# 2) 兜底逻辑改成用该 ScriptableObject
old2 = '''        var s = clip != null ? clip : zombie_prefab_use.inwater_sound;
        if (s != null)
            GameWorld.Instance.sound_play(s);'''
new2 = '''        var s = clip;
        if (s == null && zombie_prefab_use != null)
            s = zombie_prefab_use.inwater_sound;
        if (s != null)
            GameWorld.Instance.sound_play(s);'''
assert s.count(old2) == 1
s = s.replace(old2, new2, 1)

open(p, 'w', encoding='utf-8', newline='\n').write(s)
print('script fixed; braces', s.count('{'), s.count('}'))

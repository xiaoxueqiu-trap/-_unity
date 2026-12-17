p = r'Assets\Resources\物体\杂项\Event_poolcar.cs'
s = open(p, encoding='utf-8').read()

# 1) 去掉 ScriptableObject 引用字段
old = ('    //留空时用这个 ScriptableObject 里的 inwater_sound（和僵尸同一个资源）\n'
       '    [SerializeField] private zombie_normal_prefab_use zombie_prefab_use;\n')
assert s.count(old) == 1
s = s.replace(old, '', 1)

# 2) 简化播放逻辑：只播自己拖的 clip
old2 = '''    private void play_water_sound(AudioClip clip)
    {
        var s = clip;
        if (s == null && zombie_prefab_use != null)
            s = zombie_prefab_use.inwater_sound;
        if (s != null)
            GameWorld.Instance.sound_play(s);
    }'''
new2 = '''    private void play_water_sound(AudioClip clip)
    {
        if (clip != null)
            GameWorld.Instance.sound_play(clip);
    }'''
assert s.count(old2) == 1
s = s.replace(old2, new2, 1)

open(p, 'w', encoding='utf-8', newline='\n').write(s)
print('script simplified; braces', s.count('{'), s.count('}'))

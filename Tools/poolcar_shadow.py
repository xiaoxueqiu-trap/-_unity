p = r'Assets\Resources\物体\杂项\Event_poolcar.cs'
s = open(p, encoding='utf-8').read()

# 1) 阴影引用
old = '''    private SkeletonAnimation skeletonAnimation;
    public Spine.AnimationState spineAnimationState;'''
new = '''    private SkeletonAnimation skeletonAnimation;
    public Spine.AnimationState spineAnimationState;
    private SpriteRenderer shadow_render;'''
assert s.count(old) == 1
s = s.replace(old, new, 1)

# 2) Awake 里取阴影
old2 = '''        //初始化地块状态（水花/入水音效由父类处理）
        update_water_state();
        play_walk();'''
new2 = '''        //阴影：默认在 main 下
        var shadow = main.Find("obj_shadow");
        if (shadow != null)
            shadow_render = shadow.GetComponent<SpriteRenderer>();

        //初始化地块状态（水花/入水音效由父类处理）
        update_water_state();
        play_walk();
        update_shadow_layer();'''
assert s.count(old2) == 1
s = s.replace(old2, new2, 1)

# 3) 地块切换时刷新阴影层
old3 = '''        int before = water_type;
        update_water_state();
        if (water_type != before)
            play_walk();'''
new3 = '''        int before = water_type;
        update_water_state();
        if (water_type != before)
        {
            play_walk();
            update_shadow_layer();
        }'''
assert s.count(old3) == 1
s = s.replace(old3, new3, 1)

# 4) 新增方法
old4 = '''    private void OnTriggerEnter(Collider collision)'''
new4 = '''    //水上时把影子抬到水面之上（和车体同一层，稍低一点），否则水面会把影子盖住
    private void update_shadow_layer()
    {
        if (shadow_render == null)
            return;

        if (water_type == 2)
        {
            int row = grass_script.scr_grass_reversal(0, transform.position.y).y;
            shadow_render.sortingLayerName = "layer_fight_line_boss_" + row;
            shadow_render.sortingOrder = -1;
        }
        else
        {
            shadow_render.sortingLayerName = "layer_shadow";
            shadow_render.sortingOrder = 0;
        }
    }

    private void OnTriggerEnter(Collider collision)'''
assert s.count(old4) == 1
s = s.replace(old4, new4, 1)

open(p, 'w', encoding='utf-8', newline='\n').write(s)
print('shadow layer logic added; braces', s.count('{'), s.count('}'))

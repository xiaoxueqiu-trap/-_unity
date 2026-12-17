p = r'Assets\Resources\物体\杂项\Event_poolcar.cs'
s = open(p, encoding='utf-8').read()

old = '''    //水上时把影子抬到水面之上（和车体同一层，稍低一点），否则水面会把影子盖住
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
    }'''

new = '''    //水里不显示影子，非水地块才显示
    private void update_shadow_layer()
    {
        if (shadow_render == null)
            return;

        shadow_render.enabled = water_type != 2;
    }'''

assert s.count(old) == 1, s.count(old)
s = s.replace(old, new, 1)
open(p, 'w', encoding='utf-8', newline='\n').write(s)
print('shadow toggled by water; braces', s.count('{'), s.count('}'))

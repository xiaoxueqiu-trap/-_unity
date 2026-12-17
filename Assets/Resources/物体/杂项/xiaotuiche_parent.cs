using UnityEngine;

//小推车公共父类：地块判断、水花、入水/出水音效
//草地/屋顶小推车(默认 can_swim = false)进水 → 水花 + 音效 + 直接销毁
//水路小推车(can_swim = true)在水上正常行驶
public class xiaotuiche_parent : MonoBehaviour
{
    [Header("入水/出水音效（数组里随机播一个）")]
    [SerializeField] protected AudioClip[] water_sound;

    //当前地块：0 陆地/屋顶，2 水
    protected int water_type = -1;

    //能否在水上行驶，只有水路小推车返回 true
    protected virtual bool can_swim => false;

    //每帧检查地块变化
    protected void update_water_state()
    {
        int t = terrain_type();
        if (t == water_type)
            return;

        bool was_water = water_type == 2;
        bool entering_water = t == 2;
        water_type = t;

        //进水和出水都溅水花（水路上岸、开出格子边界时也要有）
        if (was_water || entering_water)
            create_splash();

        play_water_sound();

        //不是水路小推车：进水直接销毁
        if (entering_water && !can_swim)
            Destroy(gameObject);
    }

    //脚下地块：0 陆地/屋顶，2 水
    protected int terrain_type()
    {
        if (global.terrain == null || global.terrain.terrain_infos == null)
            return 0;

        var gp = grass_script.scr_grass_reversal(transform.position.x, transform.position.y, false);
        if (gp.x < 1 || gp.x > 9 || gp.y < 1 || gp.y > global.本关行数)
            return 0;
        if (gp.y - 1 >= global.terrain.terrain_infos.Length)
            return 0;

        var info = global.terrain.terrain_infos[gp.y - 1];
        if (info == null)
            return 0;

        //line_style：2 是水路；同时兼容地形数组里标了"水"的格子
        if (info.line_style == 2)
            return 2;
        if (info.terrain != null && gp.x - 1 < info.terrain.Length &&
            info.terrain[gp.x - 1] == Event_terrain.mood.水)
            return 2;

        return 0;
    }

    //水花
    protected void create_splash()
    {
        var str = "layer_fight_line_bullet_" + grass_script.scr_grass_reversal(0, transform.position.y).y;
        global.instance_create<Event_partical>(global.obj_partical, transform.position, Quaternion.identity, item =>
        {
            item.Play("水花");
            item.transform.localScale = Vector3.one * 0.6f;
        }, o => { global.sorting_set(o, str, 0); });
    }

    //入水/出水音效：从数组里随机取一个
    protected void play_water_sound()
    {
        if (water_sound == null || water_sound.Length == 0)
            return;

        var clip = water_sound[UnityEngine.Random.Range(0, water_sound.Length)];
        if (clip != null)
            GameWorld.sound_play(clip);
    }
}

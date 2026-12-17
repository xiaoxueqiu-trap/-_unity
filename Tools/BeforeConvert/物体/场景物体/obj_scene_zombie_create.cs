using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class obj_scene_zombie_create : UnitScript
{
    [Header("僵尸")]
    public Zombie_data zombie_data;
    [Header("异变")]
    public Heterotactic_data hete_data;
    [Header("草地x坐标")]
    public float dx;
    [Header("草地位置y")]
    public int grass_pos_y;
    [Header("影子")]
    public Sprite shadow;
    [Header("影子大小")]
    public Vector3 shadow_scale = Vector3.one;
    private SpriteRenderer spr;
    private Transform main;
    
    private string layer_id;

    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        transform.position = new Vector3(grass_script.scr_grass(dx,0,false).x,grass_script.scr_grass(0, grass_pos_y).y);
        main = transform.GetChild(0);
        spr = main.GetComponent<SpriteRenderer>();
        var shadow_child = main.GetChild(0);
        shadow_child.GetComponent<SpriteRenderer>().sprite = shadow;
        shadow_child.localScale = shadow_scale;
        var layer_num = grass_script.scr_grass_reversal(0, transform.position.y).y;
        layer_id = "layer_fight_line_zombie_" + layer_num.ToString();
        spr.sortingLayerName = layer_id;
        spr.sortingOrder = 0;
        spr.sprite = zombie_data.僵尸卡图;

        var pos = global.terrian_set(transform.position);
        main.localPosition = pos;
    }

    // Update is called once per frame
    void Update()
    {
        if (global.process != 6)
            return;

        p_and_z_script.scr_zombie_create(zombie_data, hete_data, dx, grass_pos_y);
        Destroy(gameObject);
    }
}

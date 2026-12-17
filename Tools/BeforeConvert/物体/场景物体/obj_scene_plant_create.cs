using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class obj_scene_plant_create : UnitScript
{
    [Header("卡片")]
    public Card_data card_data;
    [Header("草地位置")]
    public Vector2Int grass_pos;
    [Header("影子")]
    public Sprite shadow;
    [Header("影子大小")]
    public Vector3 shadow_scale = Vector3.one;
    private SpriteRenderer spr;
    private SpriteRenderer heye_spr;
    private SpriteRenderer huapen_spr;
    private Transform main;
    private Transform main_child;

    public Card_data heye;
    public Card_data huapen;
    
    private string layer_id;
    [Header("该处是否有花盆或荷叶,0无1荷叶2花盆")]
    public int is_huapen = 0;
    [Header("是否用模仿植物")]
    public bool is_imitate = false;
    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        transform.position = grass_script.scr_grass(grass_pos.x, grass_pos.y);
        main = transform.GetChild(0);
        main_child = main.GetChild(0);
        spr = main_child.GetComponent<SpriteRenderer>();
        var shadow_child = main_child.GetChild(0);
        var shadow_spr = shadow_child.GetComponent<SpriteRenderer>();
        shadow_spr.sprite = shadow;
        shadow_child.localScale = shadow_scale;
        var heye_main = main.GetChild(1);
        heye_spr = heye_main.GetComponent<SpriteRenderer>();
        var huapen_main = main.GetChild(2);
        huapen_spr = huapen_main.GetComponent<SpriteRenderer>();
        var layer_num2 = grass_script.scr_grass_reversal(0, transform.position.y).y;
        layer_id = "layer_fight_line_plant_" + layer_num2.ToString();
        spr.sortingLayerName = layer_id;
        spr.sortingOrder = 1;
        spr.sprite = card_data.图案;
        shadow_spr.sortingLayerName = layer_id;
        shadow_spr.sortingOrder = 0;

        switch (is_huapen)
        {
            case 1:
                huapen_main.gameObject.SetActive(false);
                heye_spr.sortingLayerName = layer_id;
                heye_spr.sortingOrder = -2;
                heye_spr.sprite = heye.图案;
                break;
            case 2:
                heye_main.gameObject.SetActive(false);
                huapen_spr.sortingLayerName = layer_id;
                huapen_spr.sortingOrder = -1;
                huapen_spr.sprite = huapen.图案;

                main_child.localPosition = new Vector3(0, 0.25f) + card_data.放置显示偏移;
                break;
        }

        main.localPosition = global.terrian_set(transform.position);  
    }

    // Update is called once per frame
    void Update()
    {
        if (global.process != 6)
            return;

        switch (is_huapen)
        {
            case 1:
                p_and_z_script.scr_plant_create(heye, transform.position, false);
                break;
            case 2:
                p_and_z_script.scr_plant_create(huapen, transform.position, false);
                break;
        }
        p_and_z_script.scr_plant_create(card_data, transform.position, is_imitate);
        
        Destroy(gameObject);
    }
}

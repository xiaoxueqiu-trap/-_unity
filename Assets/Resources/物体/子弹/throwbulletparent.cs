using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class throwbulletparent : bulletparent
{
    protected bool bchange;
    [HideInInspector] public Vector3 y_position_offset;

    protected LayerMask plant_mask;
    protected LayerMask zombie_mask;

    [Header("默认伤害")]
    public float atk = 20;
    [Header("是否为飞行子弹")]
    public int is_fly = 0;

    [HideInInspector] public gongyuan_parent obj_self;
    [HideInInspector] public bool is_plant = true;
    protected bool is_tankai = false;
    protected SpriteRenderer main_sprite;
    [HideInInspector] public Transform main;
    protected Transform shadow_transform;
    protected float tankai_time;
    [HideInInspector] public float hsp = 0;
    [HideInInspector] public float vsp = 0;
    [Header("重力大小")]
    public float gravity = 12f;

    //必需品
    [HideInInspector] public int layer_num;
    [HideInInspector] public string layer_id;
    [HideInInspector] public Transform self_transform;
    protected SortingGroup sorting_group;
    protected LayerMask layer_mask;
    protected Collider[] _buffer = new Collider[1000]; // 预分配缓冲区
    protected virtual void Start()
    {
        layer_num = grass_script.scr_grass_reversal(0, transform.position.y).y;
        layer_id = "layer_fight_line_bullet_" + layer_num.ToString();
        sorting_group.sortingLayerName = layer_id;

        var terrain = global.terrian_set(transform.position);
        shadow_transform.localPosition = terrain;

        bchange = false;
        tankai_time = 0.3f;

        layer_mask_set();
        if (is_plant)
            layer_mask = zombie_mask;
        else
            layer_mask = plant_mask;
    }
    protected virtual void Update()
    {
        var terrain = global.terrian_set(transform.position);
        shadow_transform.localPosition = terrain;

        if (is_plant)
            layer_mask = zombie_mask;
        else
            layer_mask = plant_mask;
        if (!is_tankai)
        {
            layer_num = grass_script.scr_grass_reversal(0, transform.position.y).y;
            layer_id = "layer_fight_line_bullet_" + layer_num.ToString();
            sorting_group.sortingLayerName = layer_id;
        }
        transform.position += new Vector3(hsp, 0) * Time.deltaTime;
        main.localPosition += new Vector3(0, vsp) * Time.deltaTime;
        vsp -= gravity * Time.deltaTime;

        if (main.position.y < shadow_transform.position.y)
        {
            main.position = new Vector3(main.position.x, shadow_transform.position.y);
            Destroy(gameObject);
        }
    }
    protected virtual void Awake()
    {
        self_transform = transform;
    }

    protected virtual void layer_mask_set()
    {
        plant_mask = LayerMask.GetMask("plant", "baohusan", "huoju");
        zombie_mask = layer_mask = LayerMask.GetMask("zombie", "z_baohusan", "z_huoju");
    }
}

using Spine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

public class gongyuan_parent : UnitScript
{
    [Header("预制体引用")]
    public Collider this_collider;
    public BoxCollider boxcollider;
    [SerializeField] protected SortingGroup sorting_group;
    [SerializeField] protected Transform main;
    // main / sorting_group 改为受保护字段后，给外部脚本只读访问（原来 public 的用法）
    public Transform Main => main;

    [SerializeField] protected gongyuan_prefab_use prefab_use;
    [Header("僵尸啃食音效,没有为默认")]
    public AudioClip[] eat_sound;

    [Header("是否飞行")]
    public int is_fly = 0;

    [Header("啃食换行")]
    public bool eat_change_line = false;

    private bool is_eat_over = false;

    [Header("能否被魅惑")]
    public bool can_meihuo = true;

    [Header("植物对其减伤")]
    public float plant_damage_reduction = 0;

    [Header("僵尸对其减伤")]
    public float zombie_damage_reduction = 0;

    [Header("子弹发射dy")]
    public float bullet_dy = 0.45f;

    [Header("水平子弹打中的特效位置偏移")]
    public Vector3 bullet_get_pos_offset = new Vector3(-0.2f,0.5f);

    [Header("水平子弹能打中的高度")] 
    public float hbullet_height = 0.7f;

    [Header("x偏移和高度,用于计算投掷高度")]
    public Vector2 be_throw_setting = new Vector2(-0.2f, 0.7f);

    [Header("半边绘制时mask离原点下的距离")]
    public float mask_depth = 0.1f;

    [Header("栈位调用序号,0为默认，正数越大越在上面6，负数越小越在下面-6")]
    public int zhanwei_select = 0;

    protected bool is_recycle_zhanwei = true;

    [HideInInspector] public bool unbeatable = false;//是否永久无敌
    [HideInInspector] public bool temp_unbeatable;
    [HideInInspector] public float allhp;
    [Header("血量(除normal_zombie设置)")]
    public float hp = 300;

    [HideInInspector] public bool hit = false;
    [HideInInspector] public float white_alpha = 0;
    [HideInInspector] public Vector3 view_pos;

    protected LayerMask plant_mask;
    protected LayerMask zombie_mask;

    [HideInInspector] public Vector3 real_throw_vec;
    [HideInInspector] public bool is_plant;

    [HideInInspector] public float cool;
    [HideInInspector] public float green;
    [HideInInspector] public float butter;
    //睡觉状态：只有植物会累计 global.plant_sleep_num，醒来时减回去
    [SerializeField] [HideInInspector] private bool _sleep;
    //这株植物因为被禁用/销毁，睡觉计数已经被扣掉（重新启用时要还回去，避免重复计数）
    [HideInInspector] public bool sleep_count_removed = false;
    public bool sleep
    {
        get { return _sleep; }
        set
        {
            //免疫睡眠的植物（荷叶/花盆/咖啡豆/南瓜头等）不会进入睡眠状态，
            //也不算进咖啡豆需求（否则被 boss 催眠后会留下植物数量的 1 不减少）
            if (no_sleep)
                value = false;
            if (_sleep == value)
                return;
            _sleep = value;
            if (this is plantparent)
            {
                if (value)
                {
                    if (!sleep_count_removed)
                        global.plant_sleep_num += 1;
                }
                else if (sleep_count_removed)
                {
                    //之前已经因为禁用扣过了，这里不重复扣
                    sleep_count_removed = false;
                }
                else
                    global.plant_sleep_num -= 1;
            }
        }
    }
    [HideInInspector] public float ice;
    [HideInInspector] public float dizzy;
    [HideInInspector] public float rampage;
    [HideInInspector] public float yinxing;
    [HideInInspector] public bool is_ice;
    [HideInInspector] public bool is_butter;
    [HideInInspector] public int is_meihuo_buff2 = 0;

    [Header("免疫状态")]
    public bool no_cool = false;
    public bool no_green = false;
    public bool no_butter = false;
    public bool no_sleep = false;
    public bool no_ice = false;
    public bool no_dizzy = false;
    public bool no_rampage = false;

    //名存实亡
    [HideInInspector] public bool is_delete_this = false;
    [HideInInspector] public bool is_delete_nospeed = false;
    protected Vector3 delete_main_pos;
    protected bool _isdestroy = false;

    //血量连体
    [HideInInspector] public gongyuan_parent other_gongyuan;
    protected bool is_lianty = false;

    //必需品
    [HideInInspector] public float normal_hsp = 0f;
    [HideInInspector] public int layer_num;
    [HideInInspector] public string layer_id;
    [HideInInspector] public Transform self_transform;
    protected LayerMask layer_mask;
    protected Collider[] _buffer = new Collider[1000]; // 预分配缓冲区
    [HideInInspector] public Vector3 terrain = Vector3.zero;
    [HideInInspector] public bool will_meihuo = false;
    //栈位
    [HideInInspector] public int zhanwei_id;
    [HideInInspector] public bool no_set_zhanwei = false;
    [HideInInspector] public int zhanwei_nowid;
    protected virtual void Awake()
    {
        layer_mask_set();
        if (this_collider == null)
            this_collider = GetComponent<Collider>();
        if (boxcollider == null)
            boxcollider = GetComponent<BoxCollider>();
        collision_script.collision_all[this_collider] = this;
        self_transform = transform;
        
        if (eat_sound.Length == 0)
        {
            eat_sound = prefab_use.eat_sound;
        }
    }

    protected override void On_Start_Init()
    {
        if(!no_set_zhanwei)
            zhanwei_id = global.zhanwei_add(zhanwei_select);
        layer_num = grass_script.scr_grass_reversal(0, transform.position.y).y;
        terrain = global.terrian_set(self_transform.position);
        view_pos = transform.position + terrain;
    }


    protected virtual void OnDestroy()
    {
        disable_set();
    }

    protected void disable_set()
    {
        if (!gameObject.scene.isLoaded || is_delete_this || global.process != 6 || _isdestroy)
            return;

        collision_script.collision_all.Remove(this_collider);
        if (is_recycle_zhanwei)
        {
            global.zhanwei_remove(zhanwei_select, zhanwei_id);
        }

        _isdestroy = true;
    }

    protected virtual void LateUpdate()
    {
        zhanwei_set();
        terrain = global.terrian_set(self_transform.position);
        view_pos = self_transform.position + terrain;
    }

    public void meihuo_set(bool no_part = false)
    {
        if (!no_part)
        {
            GameWorld.sound_play(prefab_use.meihuo_sound[0]);
            GameWorld.sound_play(prefab_use.meihuo_sound[1]);
            global.instance_create<UnitScript>(prefab_use.meihuopart, view_pos + new Vector3(0, 0.75f), Quaternion.identity, null, o => { global.sorting_set(o, "layer_partical", 0); });
        }

        if (this is plantparent p)
        {
            if (is_plant)
            {
                is_plant = false;
                layer_mask = global.plant_layer_mask_use;
                gameObject.layer = zombie_mask;
                p.main_pos[2][1] = new Vector3(-1, 1, 1);
            }
            else
            {
                is_plant = true;
                layer_mask = global.zombie_layer_mask_use;
                gameObject.layer = plant_mask;
                p.main_pos[2][1] = Vector3.one;
            }
        }
        else if (this is zombie_normal z)
        {
            var count = Physics.OverlapBoxNonAlloc(transform.position, new Vector3(0.2f, 0.1f, 0), _buffer, Quaternion.identity, LayerMask.GetMask("portal"));
            for (int i = 0; i < count; i++)
            { 
                if (Event_portal.portal_all.TryGetValue(_buffer[i], out var component))
                {
                    z.change_line_y = component.other_portal.transform.position.y;
                    component.other_portal.lastFrame.Add(this_collider);
                    transform.position = component.other_portal.transform.position;
                    Physics.SyncTransforms();
                    break;
                }
            }

            if (is_plant)
            {
                is_plant = false;
                layer_mask = global.plant_layer_mask_use;
                gameObject.layer = zombie_mask;
                z.main_pos[1][1] = Vector3.one;

            }
            else
            {
                is_plant = true;
                layer_mask = global.zombie_layer_mask_use;
                gameObject.layer = plant_mask;
                z.main_pos[1][1] = new Vector3(-1, 1, 1);
            }
        }
    }

    public virtual void zhanwei_set()
    {
        zhanwei_nowid = global.zhanwei_calculate(zhanwei_select, zhanwei_id);
        sorting_group.sortingLayerName = layer_id;
        sorting_group.sortingOrder = zhanwei_nowid;
    }

    protected virtual void layer_mask_set()
    {
        plant_mask = LayerMask.NameToLayer("plant");
        zombie_mask = LayerMask.NameToLayer("zombie");
    }

    public void zombie_eat_sound(bool eat_over)
    {
        if (eat_over)
        {
            if (is_eat_over)
                return;

            is_eat_over = true;
            GameWorld.sound_play(prefab_use.eat_over_sound);
        }
        else
        {
            var _sound = eat_sound;
            GameWorld.sound_play(_sound[UnityEngine.Random.Range(0, _sound.Length)],2);
        }
    }
}
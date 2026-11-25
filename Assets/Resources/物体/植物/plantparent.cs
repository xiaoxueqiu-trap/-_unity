using Spine;
using Spine.Unity;
using Spine.Unity.Examples;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Entities.UniversalDelegates;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
public class plantparent : gongyuan_parent
{
    [SerializeField] protected plant_prefab_use plant_prefab;
    
    [Header("黄油，冰块，睡觉偏移")]
    public Vector3[] other_stuff_offset = new Vector3[] { new Vector3(0, 0.56f), new Vector3(0, 0f), new Vector3(0.22f, 0.48f) };

    [Header("睡觉是否正常播放动画")]
    public bool is_sleep_animation = false;

    [Header("能否搭梯")]
    public bool ladder_set = false;

    [Header("跳跳位点")]
    public float poge_jump_width = 0.1f;

    [Header("半边绘制时main埋下的深度")]
    public float main_dirt_depth = 1f;

    [Header("不被打等级，0能打能吃，1不能打，2不能打不能吃")]
    public int unhit_rank;

    [Header("是否为高大植物(能够抵挡僵尸跳跃)")]
    public bool is_high = false;

    [Header("是否能扎车")]
    public bool is_zache = false;

    [Header("是否不被砸扁")]
    public bool is_no_squash = false;

    [Header("魅惑变成的植物僵尸")]
    public Heterotactic_data hete;

    public static HashSet<plantparent> plant_all = new HashSet<plantparent>();

    [HideInInspector] public bool kill = false;

    [HideInInspector] public bool tuopan_xuwu = false;
    [HideInInspector] public HashSet<Event_ladder> ladder_list = new HashSet<Event_ladder>();

    [HideInInspector] public float unbeatable_time = 0;
    [HideInInspector] public int cafeidou_rank = 0;

    [HideInInspector] public bool[] is_other_stuff = Enumerable.Repeat(false, 4).ToArray();//梯子，黄油，冰块，睡觉

    [HideInInspector] public bool is_ladder = false;

    protected Color tempcolor;
    [HideInInspector] public bool cafeidou_buff = false;
    private Vector3 cafeidou_scale = Vector3.one;
    private float cafeidou_buff_time = 0;

    protected float boss_speed = 1;
    protected float cool_speed = 1;
    protected float ice_speed = 1;
    protected float speed_up = 1;
    [HideInInspector] public float now_speed = 1;

    [HideInInspector] public Sprite plant_self_card;
    [HideInInspector] public GameObject plant_self_obj;

    [Header("发光/透明用的 SkeletonRenderTexture（Spine 物体上），Awake 里自动查找并默认关闭")]
    public SkeletonRenderTexture skeletonRenderTexture;

    [Header("骨架被 SkeletonRenderSeparator 拆成多个 part 时，每个 part 各一个 RenderTexture，Awake 里自动查找并默认关闭")]
    public SkeletonPartRenderTexture[] partRenderTextures;

    protected Transform butter_hat;
    protected Transform ice_shadow;
    [HideInInspector] public Transform ladder;
    protected Transform sleeping;
    protected Transform shadow;
    protected SpriteRenderer shadow_sprrenderer;

    protected float boss_icespeed;
    [HideInInspector] public float boss_zhenxie_time;
    private bool is_zhenxie = false;

    //移动
    protected Vector3 start_pos;
    [HideInInspector] public bool is_change_pos;
    protected float change_pos_time;
    protected float change_pos_alltime;
    [HideInInspector] public float change_pos_speed = 2;
    [HideInInspector] public Vector3 end_pos;
    [HideInInspector] public bool no_move = false;
    //spine动画位置
    protected Transform main_child;
    //main位置，总大小，main大小,mainchild下移距离,main_child大小
    //main下移距离:0初始，1？，2其他有mask,3其他无mask
    //main大小:0初始，1魅惑
    //mainchild下移距离:0初始，1其他
    //mainchild大小:0初始，1其他
    public Vector3[][] main_org_pos = new Vector3[][] { new Vector3[] { Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero }, Enumerable.Repeat(Vector3.one, 2).ToArray(), Enumerable.Repeat(Vector3.one, 2).ToArray(),Enumerable.Repeat(Vector3.zero, 2).ToArray(), Enumerable.Repeat(Vector3.one, 3).ToArray() };
    public Vector3[][] main_end_pos = new Vector3[][] { new Vector3[] { Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero }, Enumerable.Repeat(Vector3.one, 2).ToArray(), Enumerable.Repeat(Vector3.one, 2).ToArray(), Enumerable.Repeat(Vector3.zero, 2).ToArray(), Enumerable.Repeat(Vector3.one, 3).ToArray() };
    public Vector3[][] main_pos = new Vector3[][] { new Vector3[] { Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero }, Enumerable.Repeat(Vector3.one, 2).ToArray(), Enumerable.Repeat(Vector3.one, 2).ToArray(), Enumerable.Repeat(Vector3.zero, 2).ToArray(), Enumerable.Repeat(Vector3.one, 3).ToArray() };//主要，水，其他位置
    protected int[][] main_reset_rank = new int[][] { Enumerable.Repeat(0, 5).ToArray(), Enumerable.Repeat(0, 2).ToArray(), Enumerable.Repeat(2, 2).ToArray(), Enumerable.Repeat(0, 2).ToArray(), Enumerable.Repeat(0, 3).ToArray() };//0直接动，1平滑动，2不动
    protected Vector3[][] main_change_pos = new Vector3[][] { Enumerable.Repeat(Vector3.zero, 5).ToArray(), Enumerable.Repeat(Vector3.one, 2).ToArray(), Enumerable.Repeat(Vector3.one, 2).ToArray(), Enumerable.Repeat(Vector3.zero, 2).ToArray(), Enumerable.Repeat(Vector3.one, 3).ToArray() };
    public bool[][] is_main_change_pos = new bool[][] { Enumerable.Repeat(false, 5).ToArray(), Enumerable.Repeat(false, 2).ToArray(), Enumerable.Repeat(false, 2).ToArray(), Enumerable.Repeat(false, 2).ToArray(), Enumerable.Repeat(false, 3).ToArray() };
    protected float[][] main_change_pos_speed = new float[][] { Enumerable.Repeat(global.grass_dy, 5).ToArray(), Enumerable.Repeat(global.grass_dy, 2).ToArray(), Enumerable.Repeat(global.grass_dy, 2).ToArray(), Enumerable.Repeat(global.grass_dy, 2).ToArray(), Enumerable.Repeat(global.grass_dy, 3).ToArray() };//>0为速度，<0为时间
    protected float[][] main_change_pos_time = new float[][] { Enumerable.Repeat(0f, 5).ToArray(), Enumerable.Repeat(0f, 2).ToArray(), Enumerable.Repeat(0f, 2).ToArray(), Enumerable.Repeat(0f, 2).ToArray(), Enumerable.Repeat(0f, 3).ToArray() };
    protected float[][] main_change_pos_alltime = new float[][] { Enumerable.Repeat(0f, 5).ToArray(), Enumerable.Repeat(0f, 2).ToArray(), Enumerable.Repeat(0f, 2).ToArray(), Enumerable.Repeat(0f, 2).ToArray(), Enumerable.Repeat(0f, 3).ToArray() };
    protected bool is_mask;
    protected int main_calculate = 0;
    [HideInInspector] public Vector3Int temp_grasspos;
    [HideInInspector] public bool huge_no_move = false;

    //复活和透明
    [HideInInspector] public bool is_fuhuo = true;
    [HideInInspector] public Vector3Int fuhuo_pos;
    [HideInInspector] public bool longqiujun_skill = false;
    [HideInInspector] public bool is_toumin = false;

    //隐形
    [HideInInspector] public float is_noyinxing = 1;

    //模仿
    [HideInInspector] public bool imitate = false;

    //类型
     public Card_data carddata;

    //出界销毁
    protected Vector3 destroy_min_pos;
    protected Vector3 destroy_max_pos;
    // Start is called before the first frame update
    private void OnValidate()
    {
        allhp = hp;
    }
    protected override void Awake()
    {
        base.Awake();

        // SkeletonRenderTexture 默认关闭，需要发光/调透明度时由代码启用
        if (skeletonRenderTexture == null)
            skeletonRenderTexture = GetComponentInChildren<SkeletonRenderTexture>(true);
        if (skeletonRenderTexture != null)
            skeletonRenderTexture.enabled = false;

        // SkeletonRenderSeparator 拆出来的 part 用的 RenderTexture，同样默认关闭
        partRenderTextures = GetComponentsInChildren<SkeletonPartRenderTexture>(true);
        for (int i = 0; i < partRenderTextures.Length; i++)
            if (partRenderTextures[i] != null)
                partRenderTextures[i].enabled = false;

        plant_all.Add(this);
        is_plant = true;
        layer_mask = LayerMask.GetMask("zombie", "z_baohusan", "z_huoju");
        gameObject.layer = plant_mask;

        shadow = transform.Find("obj_shadow");
        if (shadow)
            shadow_sprrenderer = shadow.GetComponent<SpriteRenderer>();
        
        boss_icespeed = 1;

        temp_unbeatable = unbeatable;

        destroy_max_pos = grass_script.scr_grass(9.5f, 5.5f + global.本关行数 * 1f, false);
        destroy_min_pos = grass_script.scr_grass(0.5f, 0.5f, false);
    }

    protected virtual void OnEnable()
    {
        if (carddata != null)
        {
            hp = allhp;
            _isdestroy = false;
            kill = false;
            
            if(!no_set_zhanwei)
                zhanwei_id = global.zhanwei_add(zhanwei_select);
            layer_num = grass_script.scr_grass_reversal(0, transform.position.y).y;
            terrain = global.terrian_set(self_transform.position);
            view_pos = transform.position + terrain;

            if (!is_fuhuo)
            {
                if(skeletonRenderTexture)
                    skeletonRenderTexture.enabled = true;
                if (partRenderTextures != null)
                {
                    for (int i = 0; i < partRenderTextures.Length; i++)
                        if (partRenderTextures[i] != null)
                            partRenderTextures[i].enabled = true;
                }
                longqiujun_skill = true;
            }

            is_delete_this = false;
            is_delete_nospeed = false;
            plant_all.Add(this);
            collision_script.collision_all[this_collider] = this;
            transform.position = end_pos;
            temp_grasspos = grass_script.scr_grass_reversal(end_pos.x, end_pos.y, false);
            if (temp_grasspos.x >= 1 && temp_grasspos.x <= 9 && temp_grasspos.y >= 1 && temp_grasspos.y <= global.本关行数)
            {
                switch (carddata.植物名字)
                {
                    case "睡莲":
                        if (this is Event_heye h)
                            global.terrain.terrain_infos[temp_grasspos.y - 1].heye[temp_grasspos.x - 1].Add(h);
                        break;
                    case "花盆":
                        if (this is Event_huapen h2)
                            global.terrain.terrain_infos[temp_grasspos.y - 1].huapen[temp_grasspos.x - 1].Add(h2);
                        break;
                    default:
                        if (carddata.水上植物 || carddata.瓦片上植物)
                        {
                            global.terrain.terrain_infos[temp_grasspos.y - 1].teshu_plant[temp_grasspos.x - 1].Add(this);
                            break;
                        }
                        else
                        {
                            global.terrain.terrain_infos[temp_grasspos.y - 1].plants[temp_grasspos.x - 1].Add(this);
                        }

                        break;
                }
            }

            main_locationpos_init();
            main_localposition_set();
            layer_id = "layer_fight_line_plant_" + layer_num.ToString();
            zhanwei_set();
        }
    }

    protected override void Start()
    {
        base.Start();
        end_pos = transform.position;
        temp_grasspos = grass_script.scr_grass_reversal(end_pos.x, end_pos.y, false);
        if (temp_grasspos.x >= 1 && temp_grasspos.x <= 9 && temp_grasspos.y >= 1 && temp_grasspos.y <= global.本关行数)
        {
            switch (carddata.植物名字)
            {
                case "睡莲":
                    if (this is Event_heye h)
                        global.terrain.terrain_infos[temp_grasspos.y - 1].heye[temp_grasspos.x - 1].Add(h);
                    break;
                case "花盆":
                    if (this is Event_huapen h2)
                        global.terrain.terrain_infos[temp_grasspos.y - 1].huapen[temp_grasspos.x - 1].Add(h2);
                    break;
                default:
                    if (carddata.水上植物 || carddata.瓦片上植物)
                    {
                        global.terrain.terrain_infos[temp_grasspos.y - 1].teshu_plant[temp_grasspos.x - 1].Add(this);
                        break;
                    }
                    else
                    {
                        global.terrain.terrain_infos[temp_grasspos.y - 1].plants[temp_grasspos.x - 1].Add(this);
                    }

                    break;
            }
        }

        main_locationpos_init();
        main_localposition_set();
        layer_id = "layer_fight_line_plant_" + layer_num.ToString();
        zhanwei_set();
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        ladder_list.RemoveWhere(ladder => ladder == null);

        //连体
        if (other_gongyuan != null)
            hp = other_gongyuan.hp;
        else if (is_lianty)
            hp = 0;

        if (!is_delete_this)
        {
            layer_set();
        }

        if (hp <= 0)
        {
            scr_die(is_fuhuo, is_toumin);
        }

        //受伤发光
        if (hit)
        {
            white_alpha = 1f;
            hit = false;
        }
        else
        {
            if (white_alpha > 0)
                white_alpha -= 3.5f * Time.deltaTime;
            else
                white_alpha = 0;
        }

        //buff影响
        if (cool > 0 && !no_cool)
            cool -= Time.deltaTime;
        else
            cool = 0;

        if (green > 0 && !no_green)
            green -= Time.deltaTime;
        else
            green = 0;

        if (butter > 0 && !no_butter)
            butter -= Time.deltaTime;
        else
            butter = 0;

        if (ice > 0 && !no_ice)
            ice -= Time.deltaTime;
        else
            ice = 0;

        if (dizzy > 0 && !no_dizzy)
            dizzy -= Time.deltaTime;
        else
            dizzy = 0;

        if (rampage > 0 && !no_rampage)
            rampage -= Time.deltaTime;
        else
            rampage = 0;

        if (yinxing > 0)
            yinxing -= Time.deltaTime;
        else
            yinxing = 0;

        if (unbeatable_time > 0)
            unbeatable_time -= Time.deltaTime;
        else
            unbeatable_time = 0;

        //速度计算
        if (cool > 0)
            cool_speed = 0.5f;
        else
            cool_speed = 1;
        if (temp_grasspos.x >= 1 && temp_grasspos.x <= 9 && temp_grasspos.y >= 1 && temp_grasspos.y <= global.本关行数)
        if (ice > 0 || butter > 0 || (sleep && !no_sleep && !is_sleep_animation) || dizzy > 0 || global.terrain.terrain_infos[temp_grasspos.y - 1].boss7_fenyin[temp_grasspos.x - 1] || is_delete_nospeed)
            ice_speed = 0;
        else
            ice_speed = 1;

        if (green > 0)
            hp -= 10 * Time.deltaTime;

        if (rampage > 0)
            speed_up = 2;
        else
            speed_up = 1;

        now_speed = cool_speed * ice_speed * speed_up * boss_speed;

        //控制特效
        if (is_ladder)
        {
            if (!is_other_stuff[0])
            {
                ladder.gameObject.SetActive(true);
                ladder.position = transform.position;
                is_other_stuff[0] = true;
            }
        }
        else if (is_other_stuff[0])
        {
            ladder.gameObject.SetActive(false);
            is_other_stuff[0] = false;
        }

        if (ice > 0)
        {
            if (!is_other_stuff[1])
            {
                ice_shadow.gameObject.SetActive(true);
                ice_shadow.transform.position = main.position + other_stuff_offset[0];
                is_other_stuff[1] = true;
            }
        }
        else if (is_other_stuff[1])
        {
            ice_shadow.gameObject.SetActive(false);
            global.instance_create(plant_prefab.obj_ice_break, main.position + new Vector3(0,0.5f), Quaternion.identity, layer_id, zhanwei_nowid);
            is_other_stuff[1] = false;
        }

        if (butter > 0)
        {
            if (!is_other_stuff[2])
            {
                butter_hat.gameObject.SetActive(true);
                butter_hat.transform.position = main.position + other_stuff_offset[1];
                is_other_stuff[2] = true;
            }
        }
        else if (is_other_stuff[2])
        {
            butter_hat.gameObject.SetActive(false);
            is_other_stuff[2] = false;
        }

        if (sleep && !no_sleep)
        {
            if (!is_other_stuff[3])
            {
                sleeping.gameObject.SetActive(true);
                sleeping.transform.position = main.position + other_stuff_offset[2];
                sleeping.GetComponent<Animator>().Play("zzz");
                is_other_stuff[3] = true;
            }
        }
        else if (is_other_stuff[3])
        {
            sleeping.gameObject.SetActive(false);
            is_other_stuff[3] = false;
        }
        //无敌
        if (unbeatable_time > 0)
            temp_unbeatable = true;
        else
        {
            if (now_speed <= 0)
                temp_unbeatable = false;
            else
                temp_unbeatable = unbeatable;
        }
        //位移
        var now_pos = transform.position;
        if (end_pos != now_pos && !no_move && !is_delete_this)
        {
            if (!is_change_pos)
            {
                is_change_pos = true;
                start_pos = now_pos;
                change_pos_time = 0;
                change_pos_alltime = Vector3.Distance(end_pos, now_pos) / change_pos_speed;
            }
            else
            {
                float t = Mathf.Clamp01(change_pos_time / change_pos_alltime);
                change_pos_time += Time.deltaTime;
                transform.position = Vector3.Lerp(start_pos, end_pos, t);
            }
        }
        else
        {
            is_change_pos = false;
        }

        //咖啡豆
        switch(cafeidou_rank)
        {
            case 1:
                cafeidou_buff_time = 0;
                cafeidou_rank = 2;
                break;
            case 2:
                cafeidou_buff_time += Time.deltaTime * 2;
                cafeidou_scale = new Vector3(1, 1 + global.coffeebean_scale.Evaluate(Mathf.InverseLerp(0, 1, cafeidou_buff_time)) * 0.2f, 1);
                if (cafeidou_buff_time >= 1)
                {
                    cafeidou_rank = 0;
                    sleep = false;
                }
                break;

        }
        //计算位置和大小
        for (int j = 0; j < main_reset_rank.Length; j++)
        {
            for (int i = 0; i < main_reset_rank[j].Length; i++)
            {
                if (main_reset_rank[j][i] != 2)
                {
                    if (main_pos[j][i] != main_end_pos[j][i])
                    {
                        if (!is_main_change_pos[j][i])
                        {
                            is_main_change_pos[j][i] = true;
                            main_change_pos[j][i] = main_pos[j][i];
                            main_change_pos_time[j][i] = 0;
                            if (main_change_pos_speed[j][i] > 0)
                                main_change_pos_alltime[j][i] = Vector3.Distance(main_end_pos[j][i], main_change_pos[j][i]) / main_change_pos_speed[j][i];
                            else
                                main_change_pos_alltime[j][i] = Mathf.Abs(main_change_pos_speed[j][i]);
                        }
                        else
                        {
                            float t = Mathf.Clamp01(main_change_pos_time[j][i] / main_change_pos_alltime[j][i]);
                            float smoothT;
                            if (main_reset_rank[j][i] == 1)
                                smoothT = Mathf.SmoothStep(0f, 1f, main_change_pos_calculate(t, main_calculate));
                            else
                                smoothT = main_change_pos_calculate(t, main_calculate);
                            main_change_pos_time[j][i] += Time.deltaTime;

                            main_pos[j][i] = Vector3.Lerp(main_change_pos[j][i], main_end_pos[j][i], smoothT);
                        }
                    }
                    else
                    {
                        is_main_change_pos[j][i] = false;
                    }
                }
            }
        }
        main_localposition_set();
        //笼球菌效果
        if (longqiujun_skill)
            hp -= allhp / 15 * Time.deltaTime;

        //隐形
        if (yinxing > 0)
        {
            is_noyinxing = 0;
        }
        else
        {
            is_noyinxing = 1;
        }

        //出界斩杀
        if ((now_pos.x >= destroy_max_pos.x || now_pos.x <= destroy_min_pos.x || now_pos.y >= destroy_min_pos.y || now_pos.y <= destroy_max_pos.y) && !no_move && !is_delete_this)
        {
            Destroy(gameObject);
        }

        if (kill )
        {
            scr_die(is_fuhuo,is_toumin);
        }

        //正邪
        if (is_zhenxie)
        {
            if (boss_zhenxie_time > 0)
            {
                if(!is_delete_this)
                {
                    delete_this();
                    is_delete_nospeed = true;
                }
                   
                boss_zhenxie_time -= Time.deltaTime;
                if (main_child.eulerAngles.z < 180)
                {
                    main_child.eulerAngles += new Vector3(0, 0, 360) * Time.deltaTime;
                }
                else
                {
                    main_child.eulerAngles = new Vector3(0, 0, 180);
                }
                if(transform.position.y < 3 - main.localPosition.y)
                {
                    transform.position += new Vector3(0, 10) * Time.deltaTime;
                }
                else
                    transform.position = new Vector3(transform.position.x, 4 - main.localPosition.y);
            }
            else
            {
                if (main_child.eulerAngles.z <= 180 && main_child.eulerAngles.z > 0)
                {
                    main_child.eulerAngles -= new Vector3(0, 0, 360) * Time.deltaTime;
                }
                else
                {
                    main_child.eulerAngles = Vector3.zero;
                }
                if (transform.position.y <= end_pos.y)
                {
                    main_child.eulerAngles = Vector3.zero;
                    is_zhenxie = false;
                    temp_grasspos = grass_script.scr_grass_reversal(end_pos.x, end_pos.y, false);
                    global.main_camera.shake_camera(0.1f, new Vector4(0.04f, -0.05f, 0f, 0.02f));
                    GameWorld.Instance.sound_play(plant_prefab.squash_sound[0]);
                    scr_squash(true);
                    undelete_this();
                }
                else
                    transform.position -= new Vector3(0, 10) * Time.deltaTime;
            }
        }
    }
    protected virtual void OnDisable()
    {
        disable_set();
        delete_this();
    }

    protected override void OnDestroy()
    {
        if(!is_fuhuo)
            global.terrain.dis_fuhuo(this);
    }

    public void layer_set()
    {
        layer_num = grass_script.scr_grass_reversal(0, transform.position.y).y;
        layer_id = "layer_fight_line_plant_" + layer_num.ToString();
    }
    protected void color_calculate()
    {
        tempcolor = new Color(1f, 1f, 1f);
        if (temp_unbeatable && !unbeatable)
            tempcolor = new Color(1.38f, 0.92f, 0.06f);
        else if (cool > 0 || ice > 0)
            tempcolor = new Color(0.5f, 0.5f, 2f);
        else if (green > 0)
            tempcolor = new Color(0f, 1f, 0f);
        else if (rampage > 0)
            tempcolor = new Color(2f, 0.5f, 0.5f);
    }

    protected virtual void draw_event(MaterialPropertyBlock _propBlock)
    {
        // 设置强度值
        _propBlock.SetFloat("Intensity", 1 + white_alpha);

        _propBlock.SetFloat("RedMult", tempcolor.r);
        _propBlock.SetFloat("GreenMult", tempcolor.g);
        _propBlock.SetFloat("BlueMult", tempcolor.b);

        //梦幻
        if (imitate)
        {
            _propBlock.SetFloat("_isGray", 1);
            _propBlock.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));
            _propBlock.SetFloat("_Grayscale", carddata.模仿灰色倍率.x);
            _propBlock.SetFloat("GrayIntensity", carddata.模仿灰色倍率.y);
            _propBlock.SetFloat("_RValue", 0.7f);
            _propBlock.SetFloat("_GValue", 0.7f);
            _propBlock.SetFloat("_BValue", 0.2f);
        }
        else if (longqiujun_skill)
        {
            _propBlock.SetVector("_GrayColor", new Vector4(0.82f, 0.41f, 0.82f, 1));
            _propBlock.SetFloat("_isGray", 1);
            _propBlock.SetFloat("_Grayscale", 1);
            _propBlock.SetFloat("GrayIntensity", 1);
            _propBlock.SetFloat("_RValue", 0.7f);
            _propBlock.SetFloat("_GValue", 0.7f);
            _propBlock.SetFloat("_BValue", 0.2f);
        }
        else
            _propBlock.SetFloat("_isGray", 0);
        //半边绘制
        if (is_mask)
        {
            _propBlock.SetFloat("_EnableClip", 1);
            _propBlock.SetFloat("_ClipBottomY", shadow.position.y - mask_depth);
        }
        else
            _propBlock.SetFloat("_EnableClip", 0);
        _propBlock.SetFloat("_IsEnable", is_noyinxing);
    }
    //speed :0为瞬间换位
    public virtual plantparent place_set(Vector3 new_pos,float speed)
    {
        if (is_delete_this)
            return null;

        if (!huge_no_move)
        {
            huge_no_move = true;
        }
        else
        {
            return null;
        }

        end_pos = new_pos;
        if (speed > 0)
        {
            change_pos_speed = speed;
            is_change_pos = false;
        }
        else
        {
            self_transform.position = new_pos;
            layer_set();
            zhanwei_set();
        }

        var grasspos = grass_script.scr_grass_reversal(end_pos.x, end_pos.y,false);
        if (grasspos != temp_grasspos)
        {
            if (grasspos.x >= 1 && grasspos.x <= 9 && grasspos.y >= 1 && grasspos.y <= global.本关行数)
            {
                switch (carddata.植物名字)
                {
                    case "睡莲":
                        if (this is Event_heye h)
                        {
                            global.terrain.terrain_infos[grasspos.y - 1].heye[grasspos.x - 1].Add(h);
                            if (temp_grasspos.x >= 1 && temp_grasspos.x <= 9 && temp_grasspos.y >= 1 && temp_grasspos.y <= global.本关行数)
                                global.terrain.terrain_infos[temp_grasspos.y - 1].heye[temp_grasspos.x - 1].Remove(h);
                        }
                        break;
                    case "花盆":
                        if (this is Event_huapen h2)
                        {
                            global.terrain.terrain_infos[grasspos.y - 1].huapen[grasspos.x - 1].Add(h2);
                            if (temp_grasspos.x >= 1 && temp_grasspos.x <= 9 && temp_grasspos.y >= 1 && temp_grasspos.y <= global.本关行数)
                                global.terrain.terrain_infos[temp_grasspos.y - 1].huapen[temp_grasspos.x - 1].Remove(h2);
                        }
                        break;
                    default:
                        if (carddata.水上植物 || carddata.瓦片上植物)
                        {
                            global.terrain.terrain_infos[grasspos.y - 1].teshu_plant[grasspos.x - 1].Add(this);
                            if (temp_grasspos.x >= 1 && temp_grasspos.x <= 9 && temp_grasspos.y >= 1 && temp_grasspos.y <= global.本关行数)
                                global.terrain.terrain_infos[temp_grasspos.y - 1].teshu_plant[temp_grasspos.x - 1].Remove(this);
                            break;
                        }
                        else
                        {
                            global.terrain.terrain_infos[grasspos.y - 1].plants[grasspos.x - 1].Add(this);
                            if (temp_grasspos.x >= 1 && temp_grasspos.x <= 9 && temp_grasspos.y >= 1 &&
                                temp_grasspos.y <= global.本关行数)
                                global.terrain.terrain_infos[temp_grasspos.y - 1].plants[temp_grasspos.x - 1]
                                    .Remove(this);
                        }
                        break;
                }
            }
            temp_grasspos = grasspos;
        }
        return this;
    }
    protected virtual float main_change_pos_calculate(float t, int num)
    {
        return t;
    }
    protected void main_locationpos_init()
    {
        for (int j = 0; j < main_reset_rank.Length; j++)
        {
            for (int i = 0; i < main_reset_rank[j].Length; i++)
            {
                main_end_pos[j][i] = main_org_pos[j][i];
                main_pos[j][i] = main_org_pos[j][i];
            }
        }
    }
    protected void main_localposition_set()
    {
        Vector3 main_temp_pos = Vector3.zero;

        if (is_delete_this)
        {
            main.localPosition = delete_main_pos + terrain;
            if (shadow != null)
            {
                shadow_sprrenderer.sortingLayerName = "layer_shadow";
            }
        }
        else
        {
            foreach (Vector3 i in main_pos[0])
                main_temp_pos += i;

            Vector3 main_temp_pos2 = terrain;
            var is_huapen = false;
            if (temp_grasspos.x >= 1 && temp_grasspos.x <= 9 && temp_grasspos.y >= 1 && temp_grasspos.y <= global.本关行数)
            {
                var te = global.terrain.terrain_infos[temp_grasspos.y - 1];
                if (carddata.植物类型 != Card_data.plant_zhonglei.零类)
                {
                    if (te.huapen[temp_grasspos.x - 1].Count > 0)
                    {
                        is_huapen = true;
                        main_temp_pos2 += new Vector3(0, 0.25f);
                    }
                    else if (te.heye[temp_grasspos.x - 1].Count > 0)
                    {
                        is_huapen = true;
                    }
                }

                if (te.terrain[temp_grasspos.x - 1] == Event_terrain.mood.水)
                    main_temp_pos2 += Mathf.Sin(global.terrain._time[temp_grasspos.x - 1, temp_grasspos.y - 1]) * new Vector3(0, 0.05f);
            }
            main.localPosition = main_temp_pos + main_temp_pos2;
            if (shadow != null)
            {
                shadow.localPosition = main_temp_pos2;
                if (is_huapen)
                {
                    shadow_sprrenderer.sortingLayerName = layer_id;
                }
                else
                {
                    shadow_sprrenderer.sortingLayerName = "layer_shadow";
                }
            }
        }
        //main大小计算
        main_temp_pos = Vector3.one;
        foreach (Vector3 i in main_pos[1])
            main_temp_pos = Vector3.Scale(i, main_temp_pos);
        transform.localScale = main_temp_pos;

        main_temp_pos = Vector3.one;
        foreach (Vector3 i in main_pos[2])
            main_temp_pos = Vector3.Scale(i, main_temp_pos);
        main.localScale = main_temp_pos;

        main_temp_pos = Vector3.zero;
        foreach (Vector3 i in main_pos[3])
            main_temp_pos += i;
        main_child.localPosition = main_temp_pos;

        main_temp_pos = Vector3.one;
        foreach (Vector3 i in main_pos[4])
            main_temp_pos = Vector3.Scale(i, main_temp_pos);
        main_child.localScale = Vector3.Scale(main_temp_pos,cafeidou_scale);

        var high = main_pos[0][0] + main_pos[0][2];
        real_throw_vec = high + terrain;
        is_mask = high.y < main_org_pos[0][0].y;

        if (shadow_sprrenderer != null)
            shadow_sprrenderer.enabled = is_noyinxing == 1 && !is_mask;
    }
    public void scr_die(bool _is_fuhuo, bool _is_toumin)
    {
        if (global.process != 6)
            return;
        var grasspos = grass_script.scr_grass_reversal(self_transform.position.x, self_transform.position.y,false);
        self_transform.position = grass_script.scr_grass(grasspos.x, grasspos.y,false);
        end_pos = self_transform.position;
        if (grasspos.x >= 1 && grasspos.x <= 9 && grasspos.y >= 1 && grasspos.y <= global.本关行数)
        {
            if (_is_toumin)
                global.terrain.scr_toumin(grasspos, plant_self_card, plant_self_obj);
            if (_is_fuhuo)
            {
                is_fuhuo = false;
                global.terrain.scr_fuhuo(grasspos, this);
                gameObject.SetActive(false);
                return;
            }
        }
        Destroy(gameObject);
    }

    public void scr_squash(bool not_me = false)
    {
        var sound = false;
        if (temp_grasspos.x >= 1 && temp_grasspos.x <= 9 && temp_grasspos.y >= 1 && temp_grasspos.y <= global.本关行数)
        {
            var te = global.terrain.terrain_infos[temp_grasspos.y - 1];
            var huapen = te.huapen[temp_grasspos.x - 1];
            var heye = te.heye[temp_grasspos.x - 1];
            var plants = te.plants[temp_grasspos.x - 1];
            if (huapen.Count > 0)
            {
                foreach (var obj in huapen.ToArray())
                {
                    if (obj == null)
                        continue;

                    if (obj.gameObject == gameObject && not_me)
                        continue;

                    var a = global.instance_create(plant_prefab.obj_plant_squash, view_pos - new Vector3(0,global.zombie_first_dy), Quaternion.identity, layer_id, 0).GetComponent<Event_plant_squash>();
                    a.sprite = obj.plant_self_card;
                    obj.scr_die(obj.is_fuhuo, obj.is_toumin);
                    sound = true;
                }
            }
            if (heye.Count > 0)
            {
                foreach (var obj in heye.ToArray())
                {
                    if (obj == null)
                        continue;

                    if (obj.gameObject == gameObject && not_me)
                        continue;

                    var a = global.instance_create(plant_prefab.obj_plant_squash, view_pos - new Vector3(0, global.zombie_first_dy), Quaternion.identity, layer_id, 0).GetComponent<Event_plant_squash>();
                    a.sprite = obj.plant_self_card;
                    obj.scr_die(obj.is_fuhuo, obj.is_toumin);
                    sound = true;
                }
            }
            if (plants.Count > 0)
            {
                foreach (var obj in plants.ToArray())
                {
                    if (obj == null)
                        continue;

                    if (obj.gameObject == gameObject && not_me)
                        continue;

                    if (!obj.is_no_squash)
                    {
                        var a = global.instance_create(plant_prefab.obj_plant_squash, view_pos - new Vector3(0, global.zombie_first_dy), Quaternion.identity, layer_id, 0).GetComponent<Event_plant_squash>();
                        a.sprite = obj.plant_self_card;
                        obj.scr_die(obj.is_fuhuo, obj.is_toumin);
                        sound = true;
                    }
                    else
                    {
                        p_and_z_script.scr_hurt_calculate(500, obj,this, 0);
                    }
                }
            }
        }
        if(sound)
        {
            GameWorld.Instance.sound_play(plant_prefab.squash_sound[UnityEngine.Random.Range(1, plant_prefab.squash_sound.Length)]);
        }
    }
    protected void init(bool is_sleep_set = true)
    {
        butter_hat = main.Find("Cornpult_butter_splat");
        ice_shadow = main.Find("icetrap");
        ladder = main.Find("ladder");
        sleeping = main.Find("zzz");

        if (butter_hat)
        {
            butter_hat.transform.position = main.position + other_stuff_offset[1];
            butter_hat.gameObject.SetActive(false);
        }
        if (ice_shadow)
        {
            ice_shadow.transform.position = main.position + other_stuff_offset[0];
            ice_shadow.gameObject.SetActive(false);
        }
        if (ladder)
        {
            ladder.position = transform.position;
            var _ladder = ladder.GetComponent<Event_ladder>();
            _ladder.plant = this;
            ladder.gameObject.SetActive(false);
        }
        if (sleeping)
        {
            sleeping.transform.position = main.position + other_stuff_offset[2];
            if(is_sleep_set)
                sleeping.gameObject.SetActive(false);
        }
    }
    //设置睡眠状态，并同步 zzz 的显示与 is_other_stuff[3]
    public void set_sleep(bool value)
    {
        sleep = value;
        if (sleeping == null)
            return;

        bool show = sleep && !no_sleep;
        sleeping.gameObject.SetActive(show);
        is_other_stuff[3] = show;
        if (show)
        {
            if (main != null)
                sleeping.transform.position = main.position + other_stuff_offset[2];
            var anim = sleeping.GetComponent<Animator>();
            if (anim != null)
                anim.Play("zzz");
        }
    }
    public void delete_this()
    {
        if (!is_delete_this)
        {
            is_delete_this = true;
            is_ladder = false;
            delete_main_pos = main.localPosition - terrain;
            plant_all.Remove(this);
            collision_script.collision_all.Remove(this_collider);
            var grasspos = grass_script.scr_grass_reversal(end_pos.x, end_pos.y, false);
            if (grasspos.x >= 1 && grasspos.x <= 9 && grasspos.y >= 1 && grasspos.y <= global.本关行数)
            {
                switch (carddata.植物名字)
                {
                    case "睡莲":
                        if (this is Event_heye h)
                        {
                            global.terrain.terrain_infos[grasspos.y - 1].heye[grasspos.x - 1].Remove(h);
                            if (grasspos != temp_grasspos)
                                if (temp_grasspos.x >= 1 && temp_grasspos.x <= 9 && temp_grasspos.y >= 1 && temp_grasspos.y <= global.本关行数)
                                    global.terrain.terrain_infos[temp_grasspos.y - 1].heye[temp_grasspos.x - 1].Remove(h);
                        }
                        break;
                    case "花盆":
                        if (this is Event_huapen h2)
                        {
                            global.terrain.terrain_infos[grasspos.y - 1].huapen[grasspos.x - 1].Remove(h2);
                            if (grasspos != temp_grasspos)
                                if (temp_grasspos.x >= 1 && temp_grasspos.x <= 9 && temp_grasspos.y >= 1 && temp_grasspos.y <= global.本关行数)
                                    global.terrain.terrain_infos[temp_grasspos.y - 1].huapen[temp_grasspos.x - 1].Remove(h2);
                        }
                        break;
                    default:
                        if (carddata.水上植物 || carddata.瓦片上植物)
                        {
                            global.terrain.terrain_infos[grasspos.y - 1].teshu_plant[grasspos.x - 1].Remove(this);
                            if (grasspos != temp_grasspos)
                                if (temp_grasspos.x >= 1 && temp_grasspos.x <= 9 && temp_grasspos.y >= 1 &&
                                    temp_grasspos.y <= global.本关行数)
                                    global.terrain.terrain_infos[temp_grasspos.y - 1].teshu_plant[temp_grasspos.x - 1]
                                        .Remove(this);
                            break;
                        }
                        else
                        {
                            global.terrain.terrain_infos[grasspos.y - 1].plants[grasspos.x - 1].Remove(this);
                            if (grasspos != temp_grasspos)
                                if (temp_grasspos.x >= 1 && temp_grasspos.x <= 9 && temp_grasspos.y >= 1 &&
                                    temp_grasspos.y <= global.本关行数)
                                    global.terrain.terrain_infos[temp_grasspos.y - 1].plants[temp_grasspos.x - 1]
                                        .Remove(this);
                        }

                        break;
                }
            }
        }
    }
    protected void undelete_this()
    {
        if (is_delete_this)
        {
            is_delete_this = false;
            is_delete_nospeed = false;
            plant_all.Add(this);
            collision_script.collision_all[this_collider] = this;
            transform.position = end_pos;
            temp_grasspos = grass_script.scr_grass_reversal(end_pos.x, end_pos.y, false);
            if (temp_grasspos.x >= 1 && temp_grasspos.x <= 9 && temp_grasspos.y >= 1 && temp_grasspos.y <= global.本关行数)
            {
                switch (carddata.植物名字)
                {
                    case "睡莲":
                        if (this is Event_heye h)
                            global.terrain.terrain_infos[temp_grasspos.y - 1].heye[temp_grasspos.x - 1].Add(h);
                        break;
                    case "花盆":
                        if (this is Event_huapen h2)
                            global.terrain.terrain_infos[temp_grasspos.y - 1].huapen[temp_grasspos.x - 1].Add(h2);
                        break;
                    default:
                        if (carddata.水上植物 || carddata.瓦片上植物)
                        {
                            global.terrain.terrain_infos[temp_grasspos.y - 1].teshu_plant[temp_grasspos.x - 1].Add(this);
                            break;
                        }
                        else
                        {
                            global.terrain.terrain_infos[temp_grasspos.y - 1].plants[temp_grasspos.x - 1].Add(this);
                        }

                        break;
                }
            }
        }
    }
    public void boss_zhenxie(float time)
    {
        boss_zhenxie_time = time;
        is_zhenxie = true;
    }
}

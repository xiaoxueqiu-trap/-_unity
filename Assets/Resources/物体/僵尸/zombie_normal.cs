using Spine;
using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Unity.Entities.UniversalDelegates;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class zombie_normal : zombieparent
{
    [SerializeField] protected zombie_normal_prefab_use zombie_prefab_use;

    [Header("子弹受击音效")]
    [SerializeField] protected AudioClip[] defence_onhit;
    [SerializeField] protected AudioClip[] hat_onhit;
    [SerializeField] protected AudioClip[] none_onhit;

    [System.Serializable]
    public class ciligu_fangju_set
    {
        public Sprite fangju_sprite;
        public string bone_name;
        public Vector3 fangju_offset = Vector3.zero;
        public int is_null = 0; // 0可吸，1已没，2有但不可吸
    }
    public static HashSet<zombie_normal> zombie_all = new HashSet<zombie_normal>();
    [Header("黄油偏移")]
    public Vector3 butter_offset;
    [Header("磁力菇吸精灵")]
    public Sprite[] ciligu_sprite;
    [Header("啃植物时自身坐标向后偏移及与植物距离")]
    public Vector2 eat_data = new Vector2(0f, 0.3f);
    [Header("死亡精灵")]
    public Sprite[] die_sprite;
    protected int die_sprite_rank = 0;
    [Header("死亡时间")]
    public float die_time = 1f;
    [Header("x坐标后判输")]
    public float gameover_dx = 2f;
    [Header("进家后的初始坐标")]
    public Vector2 gameover_pos = new Vector2(2.31f,-3.7f);
    [Header("是否为大型单位(kill=2保留动画)")]
    public bool is_big_unit;
    [Header("上梯子高度")]
    public float ladder_height = 1f;
    [Header("水深度")]
    public float water_depth = 0.3f;
    [Header("是否有水动画")]
    public bool is_water_animation = false;
    [Header("半边绘制时main埋下的深度")]
    public float main_dirt_depth = 1f;
    [Header("发射子弹高度")]
    public float shoot_height;
    [Header("是否使用梯子")]
    public bool is_use_ladder = true;
    [Header("各个血量")]
    public float fly_hp = 0;
    public float defence_hp = 1100;
    public float hat_hp = 1100;
    public float phy_hp = 270;

    [HideInInspector] public float fly_allhp = 0;
    [HideInInspector] public float defence_allhp;
    protected float defence_hp1;
    protected float defence_hp2;
    [HideInInspector] public int defence_rank;

    [HideInInspector] public bool defence_hit;
    protected float defence_white_alpha;

    [HideInInspector] public float hat_allhp;
    protected float hat_hp1;
    protected float hat_hp2;
    [HideInInspector] public int hat_rank;

    [HideInInspector] public float phy_allhp;
    protected float head_throw_hp;
    [HideInInspector] public bool head_is_throw;
    protected float hand_throw_hp;
    protected bool hand_is_throw;

    [HideInInspector] public bool is_die = false;
    protected bool plant_is_hit = false;

    [HideInInspector] public float change_line_y;
    [HideInInspector] public bool change_line;
    protected float change_line_speed;
    protected float change_line_time;

    [HideInInspector] public Zombie_data zombiedata;

    protected float boss_speed;
    protected float cool_speed;
    protected float ice_speed;
    [HideInInspector] public float now_speed;
    protected float speed_up;

    protected Transform butter_hat;
    protected Transform ice_shadow;
    
    [HideInInspector] public ciligu_fangju_set[] ciligu_fangju;
    
    protected bool is_die_stop;
    [HideInInspector] public bool is_car_death;

    [HideInInspector] public Color tempcolor;

    //换行
    protected int change_anim = 0;
    protected gongyuan_parent eat_plant;
    [HideInInspector] public List<gongyuan_parent> eat_plant_all = new List<gongyuan_parent>();

    //隐形
    protected float is_noyinxing = 0;

    //变大
    protected bool is_big;

    //模仿
    [HideInInspector] public bool imitate = false;
    [HideInInspector] public Vector2 模仿灰色倍率;

    //复活
    [HideInInspector] public bool is_fuhuo = false;

    protected SpriteRenderer shadow_sprrenderer;
    protected string layer_set_id = "zombie";

    //spine动画位置
    protected Transform main_child;
    protected Transform shadow;
    //main位置，总大小，main大小
    //main下移距离:0初始，1水，2上梯子，3其他有mask,4其他无mask
    //总大小:0初始，1boss技能
    //main大小:0初始,1魅惑
    public Vector3[][] main_org_pos = new Vector3[][] { new Vector3[] { new Vector3(0, -0.1f, 0), Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero } , Enumerable.Repeat(Vector3.one, 2).ToArray(), Enumerable.Repeat(Vector3.one, 2).ToArray()};
    public Vector3[][] main_end_pos = new Vector3[][] { new Vector3[] { new Vector3(0, -0.1f, 0), Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero }, Enumerable.Repeat(Vector3.one, 2).ToArray(), Enumerable.Repeat(Vector3.one, 2).ToArray() };
    public Vector3[][] main_pos = new Vector3[][] { new Vector3[] { new Vector3(0, -0.05f, 0), Vector3.zero, Vector3.zero , Vector3.zero, Vector3.zero }, Enumerable.Repeat(Vector3.one, 2).ToArray(), Enumerable.Repeat(Vector3.one, 2).ToArray() };//主要，水，其他位置
    protected int[][] main_reset_rank = new int[][] { Enumerable.Repeat(0, 5).ToArray(), Enumerable.Repeat(0, 2).ToArray(), Enumerable.Repeat(2, 2).ToArray() };//0直接动，1平滑动，2不动
    protected Vector3[][] main_change_pos = new Vector3[][] { Enumerable.Repeat(Vector3.zero, 5).ToArray(), Enumerable.Repeat(Vector3.one, 2).ToArray(), Enumerable.Repeat(Vector3.one, 2).ToArray() };
    public bool[][] is_main_change_pos = new bool[][] { Enumerable.Repeat(false, 5).ToArray(), Enumerable.Repeat(false, 2).ToArray(), Enumerable.Repeat(false, 2).ToArray() };
    protected float[][] main_change_pos_speed = new float[][] { Enumerable.Repeat(global.grass_dy, 5).ToArray(), Enumerable.Repeat(global.grass_dy, 2).ToArray(), Enumerable.Repeat(global.grass_dy,2).ToArray() };//>0为速度，<0为时间
    protected float[][] main_change_pos_time = new float[][] { Enumerable.Repeat(0f, 5).ToArray(), Enumerable.Repeat(0f, 2).ToArray(), Enumerable.Repeat(0f, 2).ToArray() };
    protected float[][] main_change_pos_alltime = new float[][] { Enumerable.Repeat(0f, 5).ToArray(), Enumerable.Repeat(0f, 2).ToArray(), Enumerable.Repeat(0f, 2).ToArray() };
    [HideInInspector] public bool is_mask;
    protected bool is_noshadow = false;//是否无影
    protected int main_calculate = 0;
    protected Vector3Int temp_grasspos;
    //是否在水里
    protected bool is_water = false;

    //是否受异变影响
    [HideInInspector] public Heterotactic_data hete_data;
    [HideInInspector] public heterotacticparent hete_parent;
    protected TrackEntry hete_Entry;

    [HideInInspector] public SkeletonAnimation skeletonAnimation;

    private void OnValidate()
    {
        allhp = defence_hp + hat_hp + phy_hp;
        hp = allhp;
        temp_phyhp = phy_hp;
        fly_allhp = fly_hp;
        is_fly = fly_hp > 0 ? 1 : 0;
    }
    protected override void Awake()
    {
        base.Awake();
        zombie_all.Add(this);
        shadow = transform.Find("obj_shadow");
        if (shadow)
            shadow_sprrenderer = shadow.GetComponent<SpriteRenderer>();
    }

    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        view_pos -= new Vector3(0, global.zombie_first_dy);
        temp_grasspos = grass_script.scr_grass_reversal(self_transform.position.x, self_transform.position.y,false);
        if (temp_grasspos.x >= 1 && temp_grasspos.x <= 9 && temp_grasspos.y >= 1 && temp_grasspos.y <= global.本关行数)
        {
            if (global.terrain.terrain_infos[temp_grasspos.y - 1].terrain[temp_grasspos.x - 1] == Event_terrain.mood.水)
            {
                is_water = true;
                var str = "layer_fight_line_bullet_" + layer_num.ToString();
                var part = global.instance_create(global.obj_partical, view_pos, Quaternion.identity, str, 0).GetComponent<Event_partical>();
                part.anim_name = "水花";
                part.transform.localScale = Vector3.one * 0.6f;
            }
            else
            {
                is_water = false;
            }
        }
        else
        {
            is_water = false;
        }
        main_org_pos[0][0] = new Vector3(0,-global.zombie_first_dy, 0);
        main_locationpos_init();
        main_org_pos[0][1] = new Vector3(0, -water_depth, 0);
        main_localposition_set();
        layer_id = "layer_fight_line_" + layer_set_id + "_" + layer_num.ToString();
        zhanwei_set();

        //死亡
        is_die_stop = false;

        //受击
        defence_hit = false;
        defence_white_alpha = 0;
        //血量
        defence_allhp = defence_hp;
        defence_hp1 = defence_hp * 2 / 3;
        defence_hp2 = defence_hp / 3;
        defence_rank = -1;
        hat_allhp = hat_hp;
        hat_hp1 = hat_hp * 2 / 3;
        hat_hp2 = hat_hp / 3;
        hat_rank = -1;
        phy_allhp = phy_hp;
        head_throw_hp = 80;
        head_is_throw = false;
        temp_phyhp = phy_hp;
        hand_throw_hp = (temp_phyhp - head_throw_hp) / 2 + head_throw_hp;
        hand_is_throw = false;
        temp_unbeatable = unbeatable;
        temp_hathp = hat_hp;
        temp_defencehp = defence_hp;

        //buff
        cool = 0;
        green = 0;
        butter = 0;
        ice = 0;
        dizzy = 0;
        rampage = 0;
        is_ice = false;

        cool_speed = 1;
        ice_speed = 1;
        now_speed = 1;
        speed_up = 1;

        //换行属性
        change_line_y = transform.position.y;
        change_line = false;
        change_line_speed = global.grass_dy;
        change_line_time = 0;

        is_big = true;

        if(will_meihuo)
        {
            will_meihuo = false;
            meihuo_set(true);
        }
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        layer_num = grass_script.scr_grass_reversal(0, transform.position.y).y;
        layer_id = "layer_fight_line_" + layer_set_id + "_" + layer_num.ToString();

        switch (kill)
        {
            case 1:
                phy_hp = 0;
                hat_hp = 0;
                defence_hp = 0;
                break;
            case 2:
                if(is_big_unit)
                {
                    phy_hp = 0;
                    hat_hp = 0;
                    defence_hp = 0;
                }
                else
                    Destroy(gameObject);
                break;
            case 3:
                Destroy(gameObject);
                break;
            default:
                if (temp_unbeatable)
                {
                    phy_hp = temp_phyhp;
                    hat_hp = temp_hathp;
                    defence_hp = temp_defencehp;
                }
                else
                {
                    temp_phyhp = phy_hp;
                    temp_hathp = hat_hp;
                    temp_defencehp = defence_hp;
                }
                break;
        }

        if (is_die)
            hp = 0;
        else
            hp = phy_hp + hat_hp + defence_hp;

        is_fly = fly_hp > 0 ? 1 : 0;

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
                white_alpha = 0f;
        }

        if (defence_hit)
        {
            defence_white_alpha = 1f;
            defence_hit = false;
        }
        else
        {
            if (defence_white_alpha > 0)
                defence_white_alpha -= 3.5f * Time.deltaTime;
            else
                defence_white_alpha = 0;
        }

        if (global.process == 6)
        {
            terrain_justify();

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
                                    smoothT = Mathf.SmoothStep(0f, 1f, main_change_pos_calculate(t, main_calculate, j, i));
                                else
                                    smoothT = main_change_pos_calculate(t, main_calculate, j, i);
                                main_change_pos_time[j][i] += Time.deltaTime;
                                main_pos[j][i] = Vector3.Lerp(main_change_pos[j][i], main_end_pos[j][i], smoothT);
                            }
                        }
                        else
                        {
                            if (i == 2 && main_end_pos[0][2] != Vector3.zero)
                            {
                                main_end_pos[0][2] = Vector3.zero;
                            }
                            is_main_change_pos[j][i] = false;
                        }
                    }
                }
            }
            main_localposition_set();
        }

        if (!is_die)
        {
            //进家
            switch (global.process)
            {
                case 6:
                    if (transform.position.x <= gameover_dx)
                    {
                        if(is_plant)
                        {
                            Destroy(gameObject);
                            return;
                        }

                        if (head_is_throw)
                        {
                            phy_hp = 0;
                        }
                        else
                        {
                            cool = 0;
                            green = 0;
                            butter = 0;
                            ice = 0;
                            dizzy = 0;
                            is_ice = false;
                            main.localPosition = Vector3.zero;
                            if(shadow)
                                shadow.localPosition = Vector3.zero;
                            gameover_pos = new Vector2(Mathf.Min(1.92f + normal_hsp * 4 * Time.deltaTime, gameover_pos.x), gameover_pos.y);
                            transform.position = new Vector2(-100, -100);
                            var a = Instantiate(zombie_prefab_use.gameover_screen, new Vector3(0, 0, 0), Quaternion.identity).GetComponent<Event_gameover_screen>();
                            a.gameover_zombie = gameObject;
                            global.卡牌信息 = null;
                            global.process = 7;
                        }
                    }
                    break;
                case 8:
                    transform.position = gameover_pos;
                    global.process = 9;
                    break;
            }

            if (global.process == 6)
            {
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

                //速度计算
                if (cool > 0)
                    cool_speed = 0.5f;
                else
                    cool_speed = 1;

                if (ice > 0 || butter > 0 || dizzy > 0)
                    ice_speed = 0;
                else
                    ice_speed = 1;

                if (green > 0)
                    phy_hp -= 10 * Time.deltaTime;

                if (rampage > 0)
                    speed_up = 2;
                else
                    speed_up = 1;

                if (change_anim != 0)
                    now_speed = 0;
                else
                    now_speed = cool_speed * ice_speed * speed_up * boss_speed;

                //换行
                if (change_line_y != transform.position.y)
                {
                    if (!change_line)
                    {
                        change_line = true;
                        change_line_time = Mathf.Abs((change_line_y - transform.position.y) / change_line_speed);
                    }
                    else
                    {
                        change_line_time -= Time.deltaTime;
                        if (change_line_time > 0)
                            transform.position += new Vector3(0, change_line_speed * Mathf.Sign(change_line_y - transform.position.y)) * Time.deltaTime;
                        else
                        {
                            transform.position = new Vector3(transform.position.x, change_line_y, transform.position.z);
                            change_line = false;
                        }
                    }
                }
                else
                    change_line = false;
                //小推车碾压
                if(is_car_death && kill == 0)
                {
                    if (is_big_unit)
                    {
                        phy_hp = 0;
                        hat_hp = 0;
                        defence_hp = 0;
                    }
                    else
                    {
                        main_child.Rotate(-180f * Time.deltaTime, -180f * Time.deltaTime, 0);
                        if (main_child.eulerAngles.y < 270f)
                        {
                            car_kill();
                        }
                    }
                }

                //加速
                if (global.boss_speedup > 0)
                {
                    boss_speed = 2;
                }
                else
                    boss_speed = 1;
                //巨大
                if (global.boss_healthup > 0)
                {
                    if (is_big)
                    {
                        is_big = false;
                        main_end_pos[1][1] = Vector3.one * 2;
                        main_change_pos_speed[1][1] = -0.5f;
                        change_hp(2);
                    }
                }
                else
                {
                    if (!is_big)
                    {
                        is_big = true;
                        main_end_pos[1][1] = main_org_pos[1][1];
                        main_change_pos_speed[1][1] = -0.5f;
                        change_hp(0.5f);
                    }
                }
                
                //隐形
                if (yinxing > 0)
                {
                    is_noyinxing = 0;
                }
                else
                {
                    is_noyinxing = 1;
                }

                //无敌
                if (global.boss_unbeatable > 0 || unbeatable)
                {
                    temp_unbeatable = true;
                }
                else
                    temp_unbeatable = false;
            }
        }
        else
        {
            if (shadow != null)
                Destroy(shadow.gameObject);
        }
    }
    protected override void OnDestroy()
    {
        base.OnDestroy();
        zombie_all.Remove(this);
    }
    protected virtual void terrain_justify()
    {
        var grasspos = grass_script.scr_grass_reversal(self_transform.position.x, self_transform.position.y,false);
        if (grasspos != temp_grasspos)
        {
            if (grasspos.x >= 1 && grasspos.x <= 9 && grasspos.y >= 1 && grasspos.y <= global.本关行数)
            {
                if (global.terrain.terrain_infos[grasspos.y - 1].terrain[grasspos.x - 1] == Event_terrain.mood.水)
                {
                    if (!is_water)
                    {
                        is_water = true;
                        main_end_pos[0][1] = main_org_pos[0][1];
                        var str = "layer_fight_line_bullet_" + layer_num.ToString();
                        var part = global.instance_create(global.obj_partical, view_pos, Quaternion.identity, str, 0).GetComponent<Event_partical>();
                        part.anim_name = "水花";
                        part.transform.localScale = Vector3.one * 0.6f;
                        GameWorld.Instance.sound_play(zombie_prefab_use.inwater_sound);
                    }
                }
                else
                {
                    if (is_water)
                    {
                        is_water = false;
                        main_end_pos[0][1] = Vector3.zero;
                        var str = "layer_fight_line_bullet_" + layer_num.ToString();
                        var part = global.instance_create(global.obj_partical, view_pos, Quaternion.identity, str, 0).GetComponent<Event_partical>();
                        part.anim_name = "水花";
                        part.transform.localScale = Vector3.one * 0.6f;
                        GameWorld.Instance.sound_play(zombie_prefab_use.inwater_sound);
                    }
                }
            }
            else
            {
                if (is_water)
                {
                    var str = "layer_fight_line_bullet_" + layer_num.ToString();
                    var part = global.instance_create(global.obj_partical, view_pos, Quaternion.identity, str, 0).GetComponent<Event_partical>();
                    part.anim_name = "水花";
                    part.transform.localScale = Vector3.one * 0.6f;
                    is_water = false;
                    main_end_pos[0][1] = Vector3.zero;
                    GameWorld.Instance.sound_play(zombie_prefab_use.inwater_sound);
                }
            }
        }
        temp_grasspos = grasspos;
    }
    public void change_line_set()
    {
        if (layer_num == 1)
        {
            change_line_y = transform.position.y - global.grass_dy;
        }
        else
        {
            if (layer_num == global.本关行数)
                change_line_y = transform.position.y + global.grass_dy;
            else
            {
                float[] _d = { transform.position.y + global.grass_dy, transform.position.y - global.grass_dy };
                change_line_y = _d[UnityEngine.Random.Range(0, _d.Length)];
            }
        }
    }
    public virtual void change_pos(float posy)
    {
        change_line_y = posy;
    }
    protected virtual float main_change_pos_calculate(float t,int num,int j,int i)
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
        Vector3 main_temp_pos = terrain;
        foreach (Vector3 i in main_pos[0])
            main_temp_pos += i;
        main.localPosition = main_temp_pos;
        if (shadow != null)
            shadow.localPosition = terrain - new Vector3(0,global.zombie_first_dy);

        //总大小计算
        main_temp_pos = Vector3.one;
        foreach (Vector3 i in main_pos[1])
            main_temp_pos = Vector3.Scale(i,main_temp_pos);
        transform.localScale = main_temp_pos;

        //main大小计算
        main_temp_pos = Vector3.one;
        foreach (Vector3 i in main_pos[2])
            main_temp_pos = Vector3.Scale(i, main_temp_pos);
        main.localScale = main_temp_pos;

        var high = main_pos[0][0] + main_pos[0][1] + main_pos[0][3];
        real_throw_vec = high + terrain;
        is_mask = high.y < main_org_pos[0][0].y;
        if (shadow_sprrenderer != null)
            shadow_sprrenderer.enabled = is_noyinxing == 1 && !is_noshadow && !is_mask;

        if(main.localScale.x < 0 && self_transform.position.x > global.main_camera_pos.x + 6f)
        {
            Destroy(gameObject);
        }
    }
    protected gongyuan_parent scr_justify_zombie_eat(Vector3 pos,Vector2 eat_data,int plant_unhit_rank = 1, int zombie_unhit_hank = 0,bool is_car = false)
    {
        if (global.boss_ignore_plant > 0 || change_line_y != transform.position.y)
            return null;

        Func<plantparent, bool> funcp;
        Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.is_fly <= is_fly && c.unhit_rank <= zombie_unhit_hank);

        if (!is_use_ladder)
            funcp = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= plant_unhit_rank && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
        else
            funcp = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= plant_unhit_rank && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu && c.ladder_list.Count == 0);
        return collision_script.scr_collision_line_justify(pos + new Vector3(eat_data.x, 0) * transform.localScale.x * Mathf.Sign(main.localScale.x), pos - new Vector3(eat_data.y, 0) * transform.localScale.x * Mathf.Sign(main.localScale.x), false, _buffer, layer_mask, funcp, funcz, 0, gameObject, null, c => { if (is_car) p_and_z_script.scr_hurt_calculate_zombie_atk(500 * Time.deltaTime * now_speed, c, this); } , null, null, false) [0];
    }
    protected void color_calculate()
    {
        tempcolor = new Color(1f, 1f, 1f);

        if (!byboom)
        {
            if (temp_unbeatable)
                tempcolor = new Color(1.38f, 0.92f, 0.06f);
            else if (cool > 0 || ice > 0)
                tempcolor = new Color(0.5f, 0.5f, 2f);
            else if (green > 0)
                tempcolor = new Color(0f, 1f, 0f);
            else if (rampage > 1)
                tempcolor = new Color(1.2f, 0.2f, 0.2f);
            else if (is_plant && !imitate)
                tempcolor = new Color(1f, 0f, 1f);
        }
    }
    protected virtual void draw_event(MaterialPropertyBlock _propBlock)
    {
        if(defence_rank != 3) 
            _propBlock.SetFloat("Intensity3", 1 + defence_white_alpha);

        if (imitate)
        {
            _propBlock.SetFloat("_isGray", 1);
            _propBlock.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));
            _propBlock.SetFloat("_Grayscale", 模仿灰色倍率.x);
            _propBlock.SetFloat("GrayIntensity", 模仿灰色倍率.y);
            _propBlock.SetFloat("_RValue", 0.7f);
            _propBlock.SetFloat("_GValue", 0.7f);
            _propBlock.SetFloat("_BValue", 0.2f);
        }
        else 
            _propBlock.SetFloat("_isGray", 0);
        _propBlock.SetFloat("Intensity", 1 + white_alpha);
        _propBlock.SetFloat("RedMult", tempcolor.r);
        _propBlock.SetFloat("GreenMult", tempcolor.g);
        _propBlock.SetFloat("BlueMult", tempcolor.b);

        if(hat_rank != 3)
        {
            if (imitate)
            {
                _propBlock.SetFloat("_isGray2", 1);
                _propBlock.SetVector("_GrayColor2", new Vector4(1f, 1f, 1f, 1));
                _propBlock.SetFloat("_Grayscale2", 模仿灰色倍率.x);
                _propBlock.SetFloat("GrayIntensity2", 模仿灰色倍率.y);
                _propBlock.SetFloat("_RValue2", 0.7f);
                _propBlock.SetFloat("_GValue2", 0.7f);
                _propBlock.SetFloat("_BValue2", 0.2f);
            }
            else
                _propBlock.SetFloat("_isGray2", 0);

            _propBlock.SetFloat("Intensity2", 1 + white_alpha);
            _propBlock.SetFloat("RedMult2", tempcolor.r);
            _propBlock.SetFloat("GreenMult2", tempcolor.g);
            _propBlock.SetFloat("BlueMult2", tempcolor.b);
        }
        if (defence_rank != 3)
        {
            if (imitate)
            {
                _propBlock.SetFloat("_isGray3", 1);
                _propBlock.SetVector("_GrayColor3", new Vector4(1f, 1f, 1f, 1));
                _propBlock.SetFloat("_Grayscale3", 模仿灰色倍率.x);
                _propBlock.SetFloat("GrayIntensity3", 模仿灰色倍率.y);
                _propBlock.SetFloat("_RValue3", 0.7f);
                _propBlock.SetFloat("_GValue3", 0.7f);
                _propBlock.SetFloat("_BValue3", 0.2f);
            }
            else
                _propBlock.SetFloat("_isGray", 0);
        }
        //半边绘制
        if (is_mask)
        {
            _propBlock.SetFloat("_EnableClip", 1);
            _propBlock.SetFloat("_ClipBottomY",view_pos.y - mask_depth);
        }
        else
            _propBlock.SetFloat("_EnableClip", 0);
        _propBlock.SetFloat("_IsEnable", is_noyinxing);
    }
    protected void scr_stuff_throw(zombie_normal obj, Vector3 position, Quaternion rotation, string layer, int depth, Sprite spr, Vector3 _scale, int style, bool is_color = true, float under_depth = 0)
    {
        var a = global.instance_create(zombie_prefab_use.obj_stuff_throw, position, rotation, layer, depth).GetComponent<Event_stuff_throw>();
        a.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = spr;
        a.transform.localScale = _scale;
        a.spr_height_now = Mathf.Min(obj.main.position.y, obj.view_pos.y);
        a.style = style;
        a.main = obj;
        a.is_color = is_color;
    }
    //声音
    public bool hit_sound_play(string hit_kind)
    {
        //受伤发出声音
        switch (hit_kind)
        {
            case "hat":
                if(hat_onhit.Length == 0)
                    return true;
                GameWorld.Instance.sound_play(hat_onhit[UnityEngine.Random.Range(0, hat_onhit.Length)]);
                break;
            case "defence":
                if (defence_onhit.Length == 0)
                    return true;
                GameWorld.Instance.sound_play(defence_onhit[UnityEngine.Random.Range(0, defence_onhit.Length)]);
                break;
            case "none":
                if (none_onhit.Length == 0)
                    return true;
                GameWorld.Instance.sound_play(none_onhit[UnityEngine.Random.Range(0, none_onhit.Length)]);
                break;
            default:
                return true;
        }
        return false;
    }
    // 递归收集所有子骨骼
    protected void CollectBoneHierarchy(Spine.Bone bone, List<Spine.Bone> collection)
    {
        // 添加当前骨骼
        collection.Add(bone);

        // 递归添加所有子骨骼
        if (bone.Children != null)
        {
            foreach (Spine.Bone child in bone.Children)
            {
                CollectBoneHierarchy(child, collection);
            }
        }
    }

    // 隐藏指定骨骼列表下的所有插槽
    protected void HideSlotsUnderBones(Skeleton skeleton, List<Spine.Bone> bones)
    {
        foreach (Slot slot in skeleton.Slots)
        {
            if (bones.Contains(slot.Bone))
            {
                slot.A = 0;
            }
        }
    }
    protected virtual void car_kill()
    {
        kill = 2;
    }
    protected void change_hp(float dubble)
    {
        defence_allhp *= dubble;
        defence_hp1 *= dubble;
        defence_hp2 *= dubble;

        hat_allhp *= dubble;
        hat_hp1 *= dubble;
        hat_hp2 *= dubble;

        head_throw_hp *= dubble;

        hand_throw_hp *= dubble;

        defence_hp *= dubble;
        hat_hp *= dubble;
        phy_hp *= dubble;
        allhp *= dubble;
    }
}

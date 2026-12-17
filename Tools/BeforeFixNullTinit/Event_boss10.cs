using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Entities.UniversalDelegates;
using UnityEngine;
using Random = UnityEngine.Random;

public class Event_boss10 : bossparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_boss_font;
    [SerializeField] private GameObject obj_boss3star;
    [SerializeField] private GameObject obj_bos10paqiuli;
    [SerializeField] private GameObject obj_boss10_buyechen;
    [SerializeField] private GameObject obj_boss10_fenshen;
    [SerializeField] private GameObject obj_boss10_heidong;
    [SerializeField] private GameObject obj_boss10_laiwanting;
    [SerializeField] private GameObject obj_boss10_leimi;
    [SerializeField] private GameObject obj_boss10_qiang;
    [SerializeField] private GameObject obj_boss10_relang;
    [SerializeField] private GameObject obj_boss10_zhongbiao;
    [SerializeField] private GameObject obj_boss10hongmeiling;
    [SerializeField] private GameObject obj_boss10guang;
    [SerializeField] private AudioClip bui;
    [SerializeField] private AudioClip diaoluo;
    [SerializeField] private AudioClip kan;
    [SerializeField] private AudioClip lazha;
    [SerializeField] private AudioClip jian;
    [SerializeField] private AudioClip shao;
    [SerializeField] private AudioClip zhuanqiang;
    [SerializeField] private AudioClip heidong;
    
    [SerializeField] private Sprite spr_蕾咪应战;
    [SerializeField] private AnimationClip clip_火爆炸;
    public Event_boss10blood blood;

    private float temp_time = 0;
    private int picture = 0;
    private bool is_move = false;
    private float move_time = 0;
    private int dazhao_skill = 5;
    private int current_skill_num = 0;
    private bool is_kaiqiang_move = false;

    [Header("换歌")] public bool is_change_music = true;
    [Header("移动间隔随机")]
    public Vector2 move_alltime = new Vector2(7f,9f);
    [Header("首次移动所需时间")]
    public float move_firsttime = 20f;
    private bool is_extra_picture = true;

    [Header("阶段转接时间")]
    public float[] stage_change_time = new float[] { 5f, 3f };

    [Header("黑洞时间")]
    public float heidong_time = 5f;
    private bool is_heidong_over = false;

    [Header("分身移动速度")]
    public float fenshen_speed = 3f;
    [Header("分身收回时间")]
    public float fenshen_time = 0.5f;

    [Header("流星")]
    public float meteor_angle = 30f;          //流星下落方向与竖直方向的夹角（度）
    public float meteor_spawn_height = 3.5f;  //发射点在相机上方多高（main_camera_pos.y + 该值）

    private Event_boss10_leimi leimi_obj;
    private bool is_leimi_appear = false;
    [Header("召唤蕾咪的时间")]
    public float leimi_time = 5f;

    [Header("死亡后多久进入最后阶段")]
    public float death_alltime = 3f;
    private int death_rank = 0;

    private List<Event_boss10_fenshen> fenshen = new List<Event_boss10_fenshen>();
    //上一帧是否在放技能：用来在技能刚结束时补一个最短 CD，避免连续放两次
    private bool was_make_skill = false;

    protected override void Awake()
    {
        base.Awake();
        spriteRenderer.color = new Color(1, 1, 1, 0);
        move_time = move_firsttime;
        if (boxcollider != null)
            boxcollider.enabled = true;
    }

    protected override void On_Start_Init()
    {
        base.On_Start_Init();
        if (is_change_music)
        {
            if (obj_scene_mus.Length>0)
                obj_scene_mus[0].SetActive(true);
        }
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        if (boss_now_rank != 1)
            return;

        //技能刚结束：至少隔 1 秒再选下一个技能，避免连续放两次
        if (was_make_skill && !is_make_skill)
            skill_time = Mathf.Max(skill_time, 1f);
        was_make_skill = is_make_skill;

        //召唤leimi
        if (is_leimi_appear && leimi_obj == null)
        {
            leimi_time -= Time.deltaTime;
            if (leimi_time <= 0)
            {
                leimi_obj = global.instance_create<Event_boss10_leimi>(obj_boss10_leimi, new Vector3(global.main_camera_pos.x - 5 + 0.7f, grass_script.scr_grass(0, 3).y), Quaternion.identity, item =>
                {
                    item.hp = hp;
                    item.allhp = allhp;
                    item.flag_persistent = -1;
                    item.time_persistent = -1;
                    item.other_gongyuan = this;
                }, o => { global.sorting_set(o, "layer_boss", 0); }).return_t;
                global.instance_create<Event_boss_font>(obj_boss_font, global.main_camera_pos + new Vector3(0, 0, 10), Quaternion.identity, item =>
                {
                    item.spriteRenderer.sprite = spr_蕾咪应战;
                }, o => { global.sorting_set(o, "layer_ui", 0); });
            }
        }

        if (!is_make_skill && !is_move)
        {
            //转阶段
            if (temp_stage != now_stage && temp_stage >= 0)
            {
                if (boxcollider != null)
                {
                    if (boxcollider.enabled)
                    {
                        boxcollider.enabled = false;
                        if (now_stage == 2)
                        {
                            if (is_change_music)
                            {
                                if (obj_scene_mus.Length>2)
                                    obj_scene_mus[2].SetActive(true);
                            }
                            is_leimi_appear = true;
                        }
                        else
                        {
                            if (is_change_music)
                            {
                                if (obj_scene_mus.Length>1)
                                    obj_scene_mus[1].SetActive(true);
                            }
                        }
                        temp_time = stage_change_time[temp_stage];
                    }
                }

                temp_time -= Time.deltaTime;
                if (temp_time <= 0)
                {
                    switch (now_stage)
                    {
                        case 1: 
                            skill = 3;
                            global.instance_create<UnitScript>(obj_boss10guang, global.main_camera_pos + new Vector3(5.5f, 0, 10), Quaternion.identity, null, o =>
                            {
                                if (obj_scene_bac.Length > 0)
                                    o.GetComponent<Event_boss10guang>().dis_scene = obj_scene_bac[0];
                            });
                            break;
                        case 2: skill = 11; break;
                        default: skill = 3; break;
                    }

                    temp_stage = -1;
                    skill_time = 0;
                }
                return;
            }
        }
        else if (is_make_skill)
        {
            switch (skill)
            {
                //掉星星
                case 0:
                    switch (skill_rank)
                    {
                        case 0:
                            animator.Play("召唤1");
                            skill_rank = 1;
                            temp_time = 1f;
                            spark_create("禁弹「星弧破碎」", 1, 1);//"「」"
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("召唤2");
                                skill_rank = 2;
                                GameWorld.Instance.sound_play(diaoluo);
                                List<Vector3> pos = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.本关行数), 2);

                                for (int i = 0; i < pos.Count; i++)
                                {
                                    //落点
                                    var goal = pos[i] + global.terrian_set(pos[i]);
                                    //发射点：y 在相机屏幕上方外面，x 由“与竖直方向的夹角”反推
                                    float spawn_y = global.main_camera_pos.y + meteor_spawn_height;
                                    float spawn_dx = Mathf.Tan(meteor_angle * Mathf.Deg2Rad) * Mathf.Abs(spawn_y - goal.y);
                                    var spawn_pos = new Vector3(goal.x + spawn_dx, spawn_y, 0);

                                    var (a, _) = global.instance_create<Event_boss10star>(obj_boss3star, spawn_pos, Quaternion.identity, item =>
                                    {
                                        item.goal_pos = goal;
                                        item.real_pos = pos[i];
                                        item.change_pos_speed = 5f;
                                        item.style = 0;
                                        item.is_zhaohuan = true;
                                    }, o => { global.sorting_set(o, "layer_boss", 0); });
                                    if (a == null)
                                        continue;
                                }
                            }
                            break;
                        case 2:
                            temp_time -= Time.deltaTime;
                            if (temp_time <= 0)
                            {
                                animator.Play("召唤3");
                                skill_rank = 3;
                            }
                            break;
                        case 3:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //帕秋莉
                case 1:
                    switch (skill_rank)
                    {
                        case 0:
                            if (is_extra_picture)
                            {
                                is_extra_picture = false;
                                scr_boss_picture_create_no_bool(picture,true,false);
                            }
                            if (scr_boss_picture_create(3, 1,false))
                            {
                                spark_create("召唤-元符「贤者之石」", 1, 1);//"「」"
                                var pos = new Vector3(global.main_camera_pos.x - 5 + 0.7f,
                                    grass_script.scr_grass(0, 3).y);
                                global.instance_create<UnitScript>(obj_bos10paqiuli, pos+ global.terrian_set(pos), Quaternion.identity, null, o => { global.sorting_set(o, "layer_boss", 0); });
                                is_extra_picture = true;
                                animator.Play("召唤1");
                                skill_rank = 1;
                                temp_time = 2f;
                            }
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("召唤2");
                                skill_rank = 2;
                            }
                            break;
                        case 2:
                            temp_time -= Time.deltaTime;
                            if (temp_time <= 0)
                            {
                                animator.Play("召唤3");
                                skill_rank = 3;
                            }
                            break;
                        case 3:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //红美玲
                case 2:
                    switch (skill_rank)
                    {
                        case 0:
                            if (is_extra_picture)
                            {
                                is_extra_picture = false;
                                scr_boss_picture_create_no_bool(picture,true,false);
                            }
                            if (scr_boss_picture_create(4, 1,false))
                            {
                                var num = UnityEngine.Random.Range(0, 3);
                                List<Vector3> pos;
                                Event_boss10hongmeiling a;
                                switch (num)
                                {
                                    case 0:
                                        spark_create("召唤-气符「猛虎内刭」", 1, 1);//"「」"
                                        pos = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(8, global.本关行数), 1);
                                        a = global.instance_create<Event_boss10hongmeiling>(obj_boss10hongmeiling, pos[0], Quaternion.identity, item =>
                                        {
                                            item._animation = "普攻";
                                        }, o => { global.sorting_set(o, "layer_boss", 0); }).return_t;
                                        temp_time = 4f;
                                        break;
                                    case 1:
                                        spark_create("召唤-气符「虹色太极拳」", 1, 1);//"「」"
                                        pos = boss_script.boss_grass_get(new Vector2Int(2, 2), new Vector2Int(8, global.本关行数 - 1), 1);
                                        a = global.instance_create<Event_boss10hongmeiling>(obj_boss10hongmeiling, pos[0], Quaternion.identity, item =>
                                        {
                                            item._animation = "气功";
                                        }, o => { global.sorting_set(o, "layer_boss", 0); }).return_t;
                                        temp_time = 2f;
                                        break;
                                    case 2:
                                        spark_create("召唤-气符「地龙天龙脚」", 1, 1);//"「」"
                                        pos = boss_script.boss_grass_get(new Vector2Int(2, 2), new Vector2Int(8, global.本关行数 - 1), 1);
                                        a = global.instance_create<Event_boss10hongmeiling>(obj_boss10hongmeiling, pos[0], Quaternion.identity, item =>
                                        {
                                            item._animation = "踩";
                                        }, o => { global.sorting_set(o, "layer_boss", 0); }).return_t;
                                        temp_time = 2f;
                                        break;
                                }
                                is_extra_picture = true;
                                animator.Play("召唤1");
                                skill_rank = 1;
                            }
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("召唤2");
                                skill_rank = 2;
                            }
                            break;
                        case 2:
                            temp_time -= Time.deltaTime;
                            if (temp_time <= 0)
                            {
                                animator.Play("召唤3");
                                skill_rank = 3;
                            }
                            break;
                        case 3:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //转阶段1
                case 3:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(1))
                            {
                                spark_create("魔剑「莱瓦汀之宣告」", 1, 1);//"「」"
                                animator.Play("转阶段");
                                skill_rank = 1;
                            }
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle2");
                                temp_stage = now_stage;
                                boxcollider.enabled = true;
                                picture = 1;
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //挥刀
                case 4:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(picture))
                            {
                                spark_create("魔剑「莱瓦汀之宣告」", 1, 1);//"「」"
                                animator.Play("挥刀");
                                skill_rank = 1;
                            }
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle2");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //插剑
                case 5:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(picture))
                            {
                                spark_create("魔剑「莱瓦汀之燃灼」", 1, 1);//"「」"
                                animator.Play("插剑");
                                skill_rank = 1;
                            }
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("拔剑");
                                skill_rank = 2;
                            }
                            break;
                        case 2:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle2");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //火波浪
                case 6:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(picture))
                            {
                                spark_create("魔剑「莱瓦汀之亡怒」", 1, 1);//"「」"
                                Func<plantparent, bool> funcp = c => (c.is_plant && !c.is_delete_this && !c.tuopan_xuwu);
                                Func<zombieparent, bool> funcz = _ => false;
                                var temp_object = collision_script.scr_collision_line_justify(transform.position, new Vector3(0, transform.position.y), false, _buffer, global.plant_layer_mask_use, funcp, funcz, 1, gameObject);
                                if (temp_object[0] == null)
                                {
                                    animator.Play("亡怒");
                                    skill_rank = 1;
                                }
                                else
                                {
                                    var _pos = temp_object[0].transform.position;
                                    if (grass_script.scr_grass_reversal(_pos.x, 0).x < 6)
                                    {
                                        temp_pos = _pos + new Vector3(global.grass_dx * 3.5f,0);
                                        skill_rank = 2;
                                        is_kaiqiang_move = true;
                                    }
                                    else
                                    {
                                        animator.Play("亡怒");
                                        skill_rank = 1;
                                    }
                                }
                            }
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle2");
                                if(!is_kaiqiang_move)
                                    is_make_skill = false;
                                else
                                {
                                    skill_rank = 3;
                                }
                            }
                            break;
                        case 2:
                            if (scr_change_pos(10f, temp_pos))
                            {
                                animator.Play("亡怒");
                                skill_rank = 1;
                            }
                            break;
                        case 3:
                            if (scr_change_pos(10f, main_pos))
                            {
                                is_kaiqiang_move = false;
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //随机5个
                case 7:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(picture))
                            {
                                spark_create("魔剑「莱瓦汀之挥舞」", 1, 1);//"「」"
                                animator.Play("砍");
                                skill_rank = 1;
                            }
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle2");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //开枪
                case 8:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(picture))
                            {
                                spark_create("魔弹「穷途末路」", 1, 1); //"「」"
                                Func<plantparent, bool> funcp = c => (c.is_plant && !c.is_delete_this && !c.tuopan_xuwu);
                                Func<zombieparent, bool> funcz = _ => false;
                                var temp_object = collision_script.scr_collision_line_justify(transform.position, new Vector3(0, transform.position.y), false, _buffer, global.plant_layer_mask_use, funcp, funcz, 1, gameObject);
                                if (temp_object[0] == null)
                                {
                                    animator.Play("剑消失");
                                    skill_rank = 1;
                                }
                                else
                                {
                                    var _pos = temp_object[0].transform.position;
                                    if (grass_script.scr_grass_reversal(_pos.x, 0).x < 6)
                                    {
                                        temp_pos = _pos + new Vector3(global.grass_dx * 3.5f,0);
                                        skill_rank = 3;
                                        is_kaiqiang_move = true;
                                    }
                                    else
                                    {
                                        animator.Play("剑消失");
                                        skill_rank = 1;
                                    }
                                }
                            }
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("开枪");
                                skill_rank = 2;
                            }
                            break;
                        case 2:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle2");
                                if(!is_kaiqiang_move)
                                    is_make_skill = false;
                            }
                            break;
                        case 3:
                            if (scr_change_pos(10f, temp_pos))
                            {
                                animator.Play("剑消失");
                                skill_rank = 1;
                            }
                            break;
                        case 4:
                            if (scr_change_pos(10f, main_pos))
                            {
                                is_kaiqiang_move = false;
                                skill_rank = 2;
                            }
                            break;
                    }
                    break;
                //黑洞
                case 9:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(picture))
                            {
                                spark_create("「掌中的破坏者」", 1, 1);//"「」"
                                animator.Play("剑消失");
                                skill_rank = 1;
                            }
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("召唤黑洞");
                                skill_rank = 2;
                                temp_time = heidong_time;
                            }
                            break;
                        case 2:
                            
                            temp_time -= Time.deltaTime;
                            if (temp_time <= 0)
                            {
                                is_heidong_over = true;
                            }
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle2");
                                is_make_skill = false;
                                is_heidong_over = false;
                            }
                            break;
                    }
                    break;
                //四重存在
                case 10:
                    bool is_ok = true;
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(picture))
                            {
                                spark_create("禁忌「四重存在」", 1, 1);//"「」"
                                Func<plantparent, bool> funcp = c => (c.is_plant && !c.is_delete_this && !c.tuopan_xuwu);
                                Func<zombieparent, bool> funcz = _ => false;
                                var temp_object = collision_script.scr_collision_line_justify(transform.position, new Vector3(0, transform.position.y), false, _buffer, global.plant_layer_mask_use, funcp, funcz, 1, gameObject);
                                if (temp_object[0] == null)
                                {
                                    fenshen_create();
                                    skill_rank = 1;
                                }
                                else
                                {
                                    var _pos = temp_object[0].transform.position;
                                    if (grass_script.scr_grass_reversal(_pos.x, 0).x < 6)
                                    {
                                        temp_pos = _pos + new Vector3(global.grass_dx * 3.4f,0);
                                        skill_rank = 8;
                                        is_kaiqiang_move = true;
                                    }
                                    else
                                    {
                                        fenshen_create();
                                        skill_rank = 1;
                                    }
                                }
                            }
                            break;
                        case 1:
                            for (int i = 0; i < fenshen.Count; i++)
                            {
                                if(fenshen[i] != null )
                                    if (fenshen[i].is_move_over != 1)
                                        is_ok = false;
                            }
                            if(is_ok)
                            {
                                var num = new int[] { 2, 4 };
                                skill_rank = num[UnityEngine.Random.Range(0, num.Length)];
                            }
                            break;
                        //开枪
                        case 2:
                            for (int i = 0; i < fenshen.Count; i++)
                            {
                                if (fenshen[i] != null)
                                    fenshen[i].animator.Play("剑消失");
                            }
                            animator.Play("剑消失");
                            skill_rank = 3;
                            break;
                        case 3:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                for (int i = 0; i < fenshen.Count; i++)
                                {
                                    if (fenshen[i] != null)
                                        fenshen[i].animator.Play("开枪");
                                }
                                animator.Play("开枪");
                                skill_rank = 5;
                            }
                            break;
                        //火波浪
                        case 4:
                            for (int i = 0; i < fenshen.Count; i++)
                            {
                                if (fenshen[i] != null)
                                    fenshen[i].animator.Play("亡怒");
                            }
                            animator.Play("亡怒");
                            skill_rank = 5;
                            break;
                        //idle2
                        case 5:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                for (int i = 0; i < fenshen.Count; i++)
                                {
                                    if (fenshen[i] != null)
                                        fenshen[i].animator.Play("idle2");
                                }
                                animator.Play("idle2");
                                temp_time = fenshen_time;
                                skill_rank = 6;
                            }
                            break;
                        case 6:
                            temp_time -= Time.deltaTime;
                            if (temp_time <= 0)
                            {
                                for (int i = 0; i < fenshen.Count; i++)
                                {
                                    if (fenshen[i] != null)
                                        fenshen[i].end_pos = self_transform.position + global.terrian_set(self_transform.position);
                                }
                                skill_rank = 7;
                            }
                            break;
                        case 7:
                            for (int i = 0; i < fenshen.Count; i++)
                            {
                                if (fenshen[i] != null)
                                    if (fenshen[i].is_move_over != 2)
                                        is_ok = false;
                            }
                            if(is_ok)
                            {
                                foreach (var _fenshen in fenshen)
                                    if (_fenshen != null)
                                        Destroy(_fenshen.gameObject);
                                fenshen.Clear();
                                if (is_kaiqiang_move)
                                {
                                    skill_rank = 9;
                                }
                                else
                                    is_make_skill = false;
                            }
                            break;
                        case 8:
                            if (scr_change_pos(10f, temp_pos))
                            {
                                fenshen_create();
                                skill_rank = 1;
                            }
                            break;
                        case 9:
                            if (scr_change_pos(10f, main_pos))
                            {
                                is_kaiqiang_move = false;
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //钟表法术(转阶段2)
                case 11:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(2))
                            {
                                spark_create("禁弹「刻着过去的钟表」", 1, 1);//"「」"
                                animator.Play("剑消失");
                                skill_rank = 1;
                            }
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("召唤钟表");
                                skill_rank = 2;
                                temp_time = heidong_time;
                            }
                            break;
                        case 2:

                            temp_time -= Time.deltaTime;
                            if (temp_time <= 0)
                            {
                                is_heidong_over = true;
                            }
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle2");
                                is_make_skill = false;
                                is_heidong_over = false;
                                picture = 2;
                                temp_stage = now_stage;
                                boxcollider.enabled = true;
                            }
                            break;
                    }
                    break;
            }
        }

        if (!is_make_skill)
        {
            //移动
            if (is_move)
            {
                if (scr_change_pos(1.2f, main_pos, true))
                {
                    is_move = false;
                    move_time = Random.Range(move_alltime.x, move_alltime.y);
                }
            }
            else if (move_time > 0)
            {
                move_time -= Time.deltaTime;
            }
            else
            {
                //到点开始移动（本帧只发起移动，不判定技能）
                is_move = true;
                var not_row = grass_script.scr_grass_reversal(0, transform.position.y).y;
                List<int> _row = new List<int>();
                for (int i = 1; i <= global.本关行数; i++)
                {
                    if (i != not_row)
                        _row.Add(i);
                }

                float choose_row = boss_script.boss_grassrow_get(_row.ToArray(), new Vector2Int(1, 9), 1, 2)[0];
                main_pos = new Vector3(self_transform.position.x, choose_row);
            }

            //技能倒计时：移动中也照常扣；到时间后要等移动结束才放技能
            if (skill_time > 0)
                skill_time -= Time.deltaTime;
            else if (!is_move)
            {
                is_set_skill = 1;
                idle_anim_set();
            }
        }
    }
    public override void anim_event()
    {
        switch (event_num)
        {
            case 0:
                animator.Play("挥刀", 0, animation_script.scr_frame_to_time(8, animator.GetCurrentAnimatorClipInfo(0)[0].clip));
                break;
            case 1:
                Vector3 pos;
                GameWorld.Instance.sound_play(kan);
                GameWorld.Instance.sound_play(bui);
                for (int i = 0; i < 5; i++)
                {
                    switch (i)
                    {
                        case 3:
                            for (int j = 1; j < global.本关行数 - 1; j++)
                            {
                                pos = grass_script.scr_grass(9 - i, 1 + j);
                                global.instance_create<Event_partical>(global.obj_partical, pos + global.terrian_set(pos), Quaternion.identity, item =>
                                {
                                    item.Play("火爆炸", 11, clip_火爆炸);
                                    item.transform.localScale = Vector3.one * 0.5f;
                                }, o => { global.sorting_set(o, global.scr_layer_change_update(pos, "boss"), 0); });
                                boss_script.plant_kill(pos, pos);
                            }
                            break;
                        case 4:
                            for (int j = 2; j < global.本关行数 - 2; j++)
                            {
                                pos = grass_script.scr_grass(9 - i, 1 + j);
                                global.instance_create<Event_partical>(global.obj_partical, pos+ global.terrian_set(pos), Quaternion.identity, item =>
                                {
                                    item.Play("火爆炸", 11, clip_火爆炸);
                                    item.transform.localScale = Vector3.one * 0.5f;
                                }, o => { global.sorting_set(o, global.scr_layer_change_update(pos, "boss"), 0); });
                                boss_script.plant_kill(pos, pos);
                            }
                            break;
                        default:
                            for (int j = 0; j < global.本关行数; j++)
                            {
                                pos = grass_script.scr_grass(9 - i, 1 + j);
                                global.instance_create<Event_partical>(global.obj_partical, pos+ global.terrian_set(pos), Quaternion.identity, item =>
                                {
                                    item.Play("火爆炸", 11, clip_火爆炸);
                                    item.transform.localScale = Vector3.one * 0.5f;
                                }, o => { global.sorting_set(o, global.scr_layer_change_update(pos, "boss"), 0); });
                                boss_script.plant_kill(pos, pos);
                            }
                            break;
                    }

                }
                break;
            case 2:
                var pos2 = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.本关行数), 1);
                global.instance_create<UnitScript>(obj_boss10_laiwanting, pos2[0], Quaternion.identity, null, o => { global.sorting_set(o, global.scr_layer_change_update(pos2[0], "boss"), 0); });
                break;
            case 3:
                GameWorld.Instance.sound_play(kan);
                GameWorld.Instance.sound_play(bui);
                Vector3 pos3;
                pos3 = grass_script.scr_grass_setup(transform.position.x, transform.position.y);
                boss_script.plant_kill(pos3 - new Vector3(global.grass_dx * 4, 0), pos3 );
                global.instance_create<UnitScript>(obj_boss10_relang, pos3, Quaternion.identity, null, o => { global.sorting_set(o, global.scr_layer_change_update(pos3, "boss"), 0); });
                global.instance_create<Event_partical>(global.obj_partical, pos3, Quaternion.identity, item =>
                {
                    item.Play("裂痕");
                }, o => { global.sorting_set(o, "layer_shadow", 0); });
                break;
            case 4:
                GameWorld.Instance.sound_play(kan);
                GameWorld.Instance.sound_play(bui);
                var pos4 = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.本关行数), 5);
                foreach (var temp_pos in pos4)
                {
                    global.instance_create<Event_partical>(global.obj_partical, temp_pos+ global.terrian_set(temp_pos), Quaternion.identity, item =>
                    {
                        item.Play("火爆炸", 11, clip_火爆炸);
                        item.transform.localScale = Vector3.one * 0.5f;
                    }, o => { global.sorting_set(o, global.scr_layer_change_update(temp_pos, "boss"), 0); });
                    boss_script.plant_kill(temp_pos, temp_pos);
                }
                break;
            case 5:
                GameWorld.Instance.sound_play(bui);
                GameWorld.Instance.sound_play(kan);
                Vector3 pos5;
                pos5 = grass_script.scr_grass_setup(transform.position.x, transform.position.y);
                global.instance_create<UnitScript>(obj_boss10_qiang, pos5, Quaternion.identity, null, o => { global.sorting_set(o, global.scr_layer_change_update(pos5, "boss"), 0); });
                break;
            case 6:
                var pos6 = boss_script.boss_grass_get(new Vector2Int(2, 2), new Vector2Int(8, global.本关行数 - 1), 1);
                global.instance_create<Event_boss10_heidong_obs>(obj_boss10_heidong, pos6[0], Quaternion.identity, null, o => { global.sorting_set(o, "layer_shadow", 0); });
                break;
            case 7:
                if (!is_heidong_over)
                    animator.Play("召唤黑洞", 0, animation_script.scr_frame_to_time(9, animator.GetCurrentAnimatorClipInfo(0)[0].clip));
                break;
            case 8:
                var pos7 = grass_script.scr_grass(5, (global.本关行数 + 1) / 2);
                global.instance_create<Event_boss10_heidong_obs>(obj_boss10_zhongbiao, pos7, Quaternion.identity, null, o => { global.sorting_set(o, "layer_shadow", 0); });
                break;
            case 9:
                GameWorld.Instance.sound_play(bui);
                GameWorld.Instance.sound_play(shao);
                GameWorld.Instance.sound_play(heidong);
                global.instance_create<UnitScript>(obj_boss10_buyechen, global.main_camera_pos + new Vector3(0,0,10), Quaternion.identity);
                break;
            case 10:
                GameWorld.Instance.sound_play(jian);
                break;
            case 11:
                GameWorld.Instance.sound_play(zhuanqiang);
                break;
            case 12:
                GameWorld.Instance.sound_play(lazha);
                break;
            case 13:
                if (is_kaiqiang_move && skill == 8)
                {
                    skill_rank = 4;
                }
                break;
        }
    }
    protected override void is_disaappear()
    {
        if (leimi_obj != null)
        {
            if (!leimi_obj.is_make_skill)
            {
                switch (death_rank)
                {
                    case 0:
                        if (boxcollider != null)
                            boxcollider.enabled = false;
                        leimi_obj.boss_now_rank = 2;
                        temp_time = death_alltime;
                        death_rank = 1;
                        break;
                    case 1:
                        temp_time -= Time.deltaTime;
                        if (temp_time <= 0)
                        {
                            if (is_extra_picture)
                            {
                                is_extra_picture = false;
                                scr_boss_picture_create_no_bool(picture);
                            }

                            if (scr_boss_picture_create(5, 1, false))
                            {
                                spark_create("「红色的幻想乡    QED   495年的波纹」", 1, 1);//"「」"
                                death_rank = 2;
                            }
                        }
                        break;
                    case 2:
                        if (spriteRenderer.color.a > 0)
                        {
                            spriteRenderer.color -= new Color(0, 0, 0, 2 * Time.deltaTime);
                            leimi_obj.spriteRenderer.color -= new Color(0, 0, 0, 2 * Time.deltaTime);
                        }
                        else
                        {
                            var pos = global.main_camera_pos + new Vector3(0, 0, 10);
                            spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 0);
                            leimi_obj.spriteRenderer.color = new Color(leimi_obj.spriteRenderer.color.r, leimi_obj.spriteRenderer.color.g, leimi_obj.spriteRenderer.color.b, 0);
                            transform.position = pos + new Vector3(2.54f, -0.74f);
                            transform.localScale = Vector3.one * 1.2f;
                            main_pos = transform.position;
                            leimi_obj.transform.position = pos + new Vector3(0f, -0.74f); ;
                            leimi_obj.main_pos = leimi_obj.transform.position;
                            leimi_obj.transform.localScale = Vector3.one * 1.2f;
                            death_rank = 3;
                        }
                        break;
                    case 3:
                        if (spriteRenderer.color.a < 1)
                        {
                            spriteRenderer.color += new Color(0, 0, 0, 2 * Time.deltaTime);
                            leimi_obj.spriteRenderer.color += new Color(0, 0, 0, 2 * Time.deltaTime);
                        }
                        else
                        {
                            var pos = global.main_camera_pos;
                            spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 1);
                            leimi_obj.spriteRenderer.color = new Color(leimi_obj.spriteRenderer.color.r, leimi_obj.spriteRenderer.color.g, leimi_obj.spriteRenderer.color.b, 1);
                            animator.Play("剑消失");
                            leimi_obj.kaida = 1;
                            death_rank = 4;
                            if (blood != null)
                                blood.is_buyechen = 1;
                        }
                        break;
                    case 4:
                        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                        {
                            animator.Play("召唤不夜城");
                            skill_rank = 5;
                            if (blood != null)
                                blood.is_buyechen = 2;
                        }
                        break;
                }
            }
        }
    }
    //释放技能或死亡
    public override void idle_anim_set()
    {
        if (is_set_skill == 0)
            return;

        //技能选取
        is_make_skill = true;
        
        switch (temp_stage)
        {
            case 0:
                if (skill_pool_num <= 0)
                {
                    skill_pool_num = 1;
                    var _skill_pool = new List<int> { 0, 1,2 }; //初始顺序
                    skill_pool = _skill_pool
                        .OrderBy(x => UnityEngine.Random.value)
                        .ToList();

                    currentIndex = 0;
                    main_skill_pool = new List<int> { 0, 1,2 }; //默认顺序
                }

                if (currentIndex >= skill_pool.Count)
                {
                    skill = skill_set();
                    last_skill = skill;
                }
                else
                {
                    skill = skill_pool[currentIndex++];
                    last_skill = skill;
                }

                break;
            case 1:
            case 2:
                if (skill_pool_num <= 1)
                {
                    skill_pool_num = 2;
                    var _skill_pool = new List<int> { 4 ,5,6,7,8,9};//初始顺序
                    skill_pool = _skill_pool
                        .OrderBy(x => UnityEngine.Random.value)
                        .ToList();

                    currentIndex = 0;
                    temp_currentIndex = 0;
                    main_skill_pool = new List<int> { 4 ,5,6,7,8,9};//默认顺序
                }

                if (current_skill_num >= dazhao_skill)
                {
                    skill = 10;
                    current_skill_num = 0;
                }
                else
                {
                    current_skill_num += 1;
                    if (currentIndex >= skill_pool.Count)
                    {
                        skill = skill_set();
                        last_skill = skill;
                    }
                    else
                    {
                        skill = skill_pool[currentIndex++];
                        last_skill = skill;
                    }
                }

                break;
        }

        skill_rank = 0;
        switch (skill)
        {
            case 0: skill_time = Random.Range(8f,11f); break;
            case 1: skill_time = Random.Range(8f,11f); break;
            case 2:skill_time = Random.Range(8f,11f); break;
            case 3: skill_time = Random.Range(10f,12f); break;
            case 4: skill_time = Random.Range(10f,12f); break;
            case 5: skill_time = Random.Range(10f,12f); break;
            case 6: skill_time = Random.Range(10f,12f); break;
            case 7: skill_time = Random.Range(10f,12f); break;
            case 8: skill_time = Random.Range(10f,12f); break;
            case 9: skill_time = Random.Range(10f,12f); break;
            case 10: skill_time = Random.Range(10f,12f); break;
            case 11: skill_time = Random.Range(10f,12f); break;
            default: skill_time = Random.Range(10f,12f); break;
        }

        is_set_skill = 0;
    }
    protected override int skill_set()
    {
        return main_skill_pool
            .Where(item => item != last_skill)
            .OrderBy(x => UnityEngine.Random.value)  // 随机排序
            .First();
    }

    void fenshen_create()
    {
        //四重存在：3 个分身优先占"有植物的行"，不足再从其余行随机补齐；
        //行是否重复、是否越界由 boss_grassrow_get 内部过滤，这里只负责把 boss 自己那一行排除掉
        var not_row = grass_script.scr_grass_reversal(0, transform.position.y).y;
        List<int> _row = new List<int>();
        for (int i = 1; i <= global.本关行数; i++)
        {
            if (i != not_row)
                _row.Add(i);
        }
        List<float> choose_row = boss_script.boss_grassrow_get(_row.ToArray(), new Vector2Int(1, 9), 3);
        for (int ii = 0; ii < choose_row.Count; ii++)
        {
            int choose_row_now = grass_script.scr_grass_reversal(0, choose_row[ii]).y;
            Event_boss10_fenshen _fenshen = global.instance_create<Event_boss10_fenshen>(obj_boss10_fenshen, self_transform.position + global.terrian_set(self_transform.position), Quaternion.identity, item =>
            {
                item.animator.Play("idle2", 0, animator.GetCurrentAnimatorStateInfo(0).normalizedTime);
                item.end_pos = new Vector3(transform.position.x, choose_row[ii]) + global.terrian_set(new Vector3(transform.position.x, 0));
                item.change_pos_speed = fenshen_speed;
            }, o => { global.sorting_set(o, "layer_boss", choose_row_now - not_row); }).return_t;
            fenshen.Add(_fenshen);
        }
    }
}

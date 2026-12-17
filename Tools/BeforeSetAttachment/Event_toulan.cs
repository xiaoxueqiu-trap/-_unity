using Spine;
using Spine.Unity;
using Spine.Unity.Examples;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using UnityEngine.XR;

public class Event_toulan : zombie_normal
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_basketball;
    [SerializeField] private GameObject obj_catapult_boom;
    [SerializeField] private AudioClip zha_sound;
    [SerializeField] private AudioClip die_sound;
    [SerializeField] private AudioClip basketball_sound;

    private Spine.AnimationState spineAnimationState;
    private Spine.Skeleton skeleton;
    private Renderer _renderer;
    
    private MaterialPropertyBlock _propBlock;

    SkeletonAnimation skeletonAnimation2;

    private string ani_idle;
    private string ani_walk;
    private string ani_shoot;
    private string ani_death;
    private float[] anim_speed;

    private int ani_action;

    private float shoot_x;
    [Header("移速")]
    public float normal_speed = 1f;
    [Header("篮球伤害")]
    public float atk = 20f;
    [Header("攻击间隔")]
    public float ani_time = 0.8f;
    [Header("篮球上限")]
    public int buscket_num = 20;
    [Header("我方判定大小")]
    public Vector2 eat_data2 = new Vector2(0.3f, 0.5f);

    private float ani_time_now;

    private bool is_fight;

    [Header("篮球发射高度和dx")]
    public Vector2 bas_offset = new Vector2(0.7f, 0.3f);

    private gongyuan_parent[] temp_object = new gongyuan_parent[2];
    
    private float phy_hp1;
    private float phy_hp2;
    private float phy_rank;
    private GameObject smoke;

    Spine.EventData eventshootData;
    [SpineEvent(dataField: "skeletonAnimation2", fallbackToTextField: true)]
    public string eventshootName;

    Spine.EventData eventData;
    [SpineEvent(dataField: "skeletonAnimation2", fallbackToTextField: true)]
    public string eventName;
    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        main = transform.GetChild(0);
        main_child = main.GetChild(0);
        sorting_group = main.GetComponent<SortingGroup>();
        _propBlock = new MaterialPropertyBlock();
        _renderer = main_child.GetComponent<MeshRenderer>();
        skeletonAnimation = main_child.GetComponent<SkeletonAnimation>();
        spineAnimationState = skeletonAnimation.AnimationState;
        skeleton = skeletonAnimation.Skeleton;

        butter_hat = main.Find("Cornpult_butter_splat");
        ice_shadow = main.Find("icetrap");
        smoke = main.Find("obj_zaboni_smoke").gameObject;

        butter_hat.gameObject.SetActive(false);
        ice_shadow.gameObject.SetActive(false);
        smoke.SetActive(false);
        
        ani_walk = "anim_walk";
        ani_shoot = "anim_shoot";
        ani_death = "anim_bounce";
        ani_idle = "anim_idle";

        //                            walk,shoot,death,idle
        anim_speed = new float[] { UnityEngine.Random.Range(0.2f, 0.3f), 0.5f, 0.5f };
    }
    protected override void On_Start_Init()
    {
        base.On_Start_Init();
        shoot_x = global.main_camera_pos.x + 4 - 1;
        var characterSkin = new Skin("yibian");
        var skeletonData = skeleton.Data;
        if (hete_sanxian)
        {
            characterSkin.AddSkin(skeletonData.FindSkin("sanxian"));
            animation_script.animation_play(spineAnimationState, 2, "异变/sanxian_shooting", true, 0.8f);
        }
        
        if (hete_data != null)
        {
            if(hete_data.皮肤 != "")
            {
                characterSkin.AddSkin(skeletonData.FindSkin(hete_data.皮肤));
                if (hete_data.动画 != "")
                {
                    animation_script.animation_play(spineAnimationState, 1, "异变/" + hete_data.插槽图, true, hete_data.动画速度);
                    hete_Entry = spineAnimationState.GetCurrent(1);
                }
            }
            else
            {
                characterSkin.AddSkin(skeletonData.FindSkin("main"));
                if(hete_data.插槽图 != null)
                {
                    animation_script.scr_change_ani_pic(skeletonAnimation, 1, "Zombie_head", hete_data.插槽图, hete_data.位置.x, hete_data.位置.y);
                    skeleton.FindSlot("Zombie_head").A = 0;
                    skeleton.FindSlot("Zombie_hair").A = 0;
                    skeleton.FindSlot("Zombie_tongue").A = 0;
                    skeleton.FindSlot("Zombie_jaw").A = 0;
                }
                else
                {
                    Debug.LogWarning("皮肤和插槽图都不存在");
                }
            }
        }
        else
        {
            characterSkin.AddSkin(skeletonData.FindSkin("main"));
        }
        skeleton.SetSkin(characterSkin);
        skinSwapper.Init();

        

        // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
        animation_script.animation_play(spineAnimationState,1, ani_walk, true, anim_speed[0]);

        //动画变量
        ani_action = 0;
        phy_hp1 = phy_allhp * 2 / 3;
        phy_hp2 = phy_allhp / 3;
        phy_rank = -1;
        normal_hsp = normal_speed;
        ani_time_now = 0;

        eat_plant = null;
        eventshootData = skeletonAnimation.Skeleton.Data.FindEvent(eventshootName);
        eventData = skeletonAnimation.Skeleton.Data.FindEvent(eventName);
        skeletonAnimation.AnimationState.Event += HandleAnimationStateEvent;

        //绘制
        if (_renderer != null)
        {
            _renderer.GetPropertyBlock(_propBlock);
            draw_event(_propBlock);
            _renderer.SetPropertyBlock(_propBlock);
        }
    }
    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        TrackEntry currentEntry = spineAnimationState.GetCurrent(1);
        float animationTime = currentEntry.AnimationTime;

        // 计算当前帧（假设动画是30fps）
        var currentFrame = animationTime * global.FPS;

        //被灰烬炸死
        if(byboom)
        {
            if (is_noyinxing == 1)
            {
                var pos = Vector3.zero;
                if (is_water)
                    pos = main_org_pos[0][1];
                global.instance_create<Event_zombieboom>(zombie_prefab_use.obj_zombieboom, view_pos + pos, Quaternion.identity, item =>
                {
                    item.gameObject.transform.localScale = main_child.lossyScale * 0.5f;
                    item.zhanwei_select = zhanwei_select;
                    item.zhanwei_id = zhanwei_id;
                    item.anim_name = "投篮";
                    item.draw_event(is_mask || is_water, view_pos.y - mask_depth);
                }, o => { global.sorting_set(o, layer_id, zhanwei_nowid); });
                is_recycle_zhanwei = false;
            }
            Destroy(gameObject);
            return;
        }

        //控制特效
        if (ice > 0)
        {
            if (!is_ice)
            {
                ice_shadow.gameObject.SetActive(true);
                ice_shadow.transform.position = shadow.position;
                is_ice = true;
            }
        }
        else if (is_ice)
        {
            ice_shadow.gameObject.SetActive(false);
            global.instance_create<UnitScript>(zombie_prefab_use.obj_ice_break, shadow.position + new Vector3(0,0.5f), Quaternion.identity, null, o => { global.sorting_set(o, layer_id, zhanwei_nowid); });
            is_ice = false;
        }

        if (butter > 0)
        {
            if (!is_butter)
            {
                butter_hat.gameObject.SetActive(true);
                Spine.Bone butter_bone = skeleton.FindSlot("Zombie_catapult_driver_head").Bone;
                Vector3 butter_wpos = skeletonAnimation.transform.TransformPoint(new Vector3(butter_bone.WorldX, butter_bone.WorldY));
                butter_hat.transform.position = butter_wpos + butter_offset;
                is_butter = true;
            }
        }
        else if (is_butter)
        {
            butter_hat.gameObject.SetActive(false);
            is_butter = false;
        }

        //死亡前才会进行的进程
        if (!is_die)
        {
            currentEntry.TimeScale = anim_speed[ani_action] * now_speed;
            if (hete_Entry != null)
                hete_Entry.TimeScale = now_speed * hete_data.动画速度;

            color_calculate();

            //移动
            if ((ani_action == 0 || is_plant) && now_speed > 0)
            {
                float the_speed = anim_speed[0] * now_speed * main.localScale.x;
                normal_hsp = normal_speed * the_speed;
                transform.position -= new Vector3(normal_hsp, 0) * Time.deltaTime;
            }
            else
                normal_hsp = 0;

            //是否在啃植物
            if(is_plant)
                eat_plant = scr_justify_zombie_eat(transform.position, eat_data2, 2, 0, true);
            else
                eat_plant = scr_justify_zombie_eat(transform.position, eat_data,2,0,true);
            if (eat_plant != null)
            {
                if (eat_plant is plantparent p)
                {
                    if (p.is_zache)
                    {
                        GameWorld.Instance.sound_play(zha_sound);
                        p_and_z_script.scr_hurt_calculate(300, eat_plant,this, 0);
                        if (boxcollider != null)
                        {
                            Destroy(boxcollider);
                            hat_hp = 0;
                            defence_hp = 0;
                            phy_hp = 0;

                            butter = 0;
                            ice = 0;
                            dizzy = 0;
                            ani_action = UnityEngine.Random.Range(1, 3);
                            now_speed = cool_speed * global.zombierampage;
                            currentEntry.TimeScale = anim_speed[ani_action] * now_speed;
                            ani_action = 2;
                            animation_script.animation_play(spineAnimationState, 1, ani_death, false, anim_speed[ani_action]);
                            is_die = true;
                            smoke.SetActive(true);
                        }
                        return;
                    }
                    p.scr_squash();
                }
            }

            if (now_speed > 0)
            {
                switch (ani_action)
                {
                    case 0:
                        if (self_transform.position.x > shoot_x || buscket_num <= 0)
                            break;

                        Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 1 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
                        Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 1);
                        Vector3 temp_pos;
                        if (!is_plant)
                            temp_pos = new Vector3(float.MinValue, transform.position.y);
                        else
                            temp_pos = new Vector3(float.MaxValue, transform.position.y);
                        temp_object = collision_script.scr_collision_line_justify(transform.position, temp_pos, false, _buffer, layer_mask, funcp, funcz, -(int)Mathf.Sign(main.localScale.x), gameObject);
                        if (temp_object[0] != null)
                        {
                            ani_action = 2;
                            if (is_plant)
                            {
                                animation_script.animation_play(spineAnimationState, 0, ani_walk, true, anim_speed[0]);
                            }
                            animation_script.animation_play(spineAnimationState, 1, ani_shoot, false, anim_speed[ani_action]);
                        }
                        break;
                    case 1:
                        if (ani_time_now <= 0)
                        {
                            if(buscket_num <= 0)
                            {
                                ani_action = 0;
                                if (is_plant)
                                {
                                    skeletonAnimation.state.ClearTrack(0);
                                }
                                animation_script.animation_play(spineAnimationState, 1, ani_walk, true, anim_speed[ani_action]);
                                break;
                            }

                            Func<plantparent, bool> funcp2 = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 1 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
                            Func<zombieparent, bool> funcz2 = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 1);
                            if (!is_plant)
                                temp_pos = new Vector3(float.MinValue, transform.position.y);
                            else
                                temp_pos = new Vector3(float.MaxValue, transform.position.y);
                            temp_object = collision_script.scr_collision_line_justify(transform.position, temp_pos, false, _buffer, layer_mask, funcp2, funcz2, -(int)Mathf.Sign(main.localScale.x), gameObject);
                            if (temp_object[0] != null && self_transform.position.x <= shoot_x)
                            {
                                ani_action = 2;
                                animation_script.animation_play(spineAnimationState, 1, ani_shoot, false, anim_speed[ani_action]);
                            }
                            else
                            {
                                ani_action = 0;
                                if (is_plant)
                                {
                                    skeletonAnimation.state.ClearTrack(0);
                                }
                                animation_script.animation_play(spineAnimationState, 1, ani_walk, true, anim_speed[ani_action]);
                            }
                        }
                        else
                        {
                            ani_time_now -= Time.deltaTime;
                        }
                        break;
                    case 2:
                        if (currentEntry.IsComplete)
                        {
                            ani_action = 1;
                            animation_script.animation_play(spineAnimationState, 1, ani_idle, true, anim_speed[ani_action]);
                            ani_time_now = ani_time;
                        }
                        break;
                }
            }
            //血量展示僵尸形态
            if (phy_hp > phy_allhp)
                phy_hp = phy_allhp;

            if (phy_hp > phy_hp1 && phy_rank != 0)
            {
                phy_rank = 0;
                skeleton.SetAttachment("Zombie_catapult_siding", "Zombie_catapult_siding");
                if (buscket_num <= 0)
                    skeleton.SetAttachment("Zombie_catapult_pole", "Zombie_catapult_pole2");
                else
                    skeleton.SetAttachment("Zombie_catapult_pole", "Zombie_catapult_pole_withball");
                skeleton.SetAttachment("Zombie_catapult_pole2", "Zombie_catapult_pole");
            }

            if (phy_hp <= phy_hp1 && phy_hp > phy_hp2 && phy_rank != 1)
            {
                phy_rank = 1;
                skeleton.SetAttachment("Zombie_catapult_siding", "Zombie_catapult_siding_damage");
                if (buscket_num <= 0)
                    skeleton.SetAttachment("Zombie_catapult_pole", "Zombie_catapult_pole2");
                else
                    skeleton.SetAttachment("Zombie_catapult_pole", "Zombie_catapult_pole_withball");
                skeleton.SetAttachment("Zombie_catapult_pole2", "Zombie_catapult_pole");
            }

            if (phy_hp <= phy_hp2 && phy_rank != 2)
            {
                phy_rank = 2;
                smoke.SetActive(true);
                skeleton.SetAttachment("Zombie_catapult_siding", "Zombie_catapult_siding_damage");
                if (buscket_num <= 0)
                    skeleton.SetAttachment("Zombie_catapult_pole", "Zombie_catapult_pole_damage2");
                else
                    skeleton.SetAttachment("Zombie_catapult_pole", "Zombie_catapult_pole_damage_withball");
                skeleton.SetAttachment("Zombie_catapult_pole2", "Zombie_catapult_pole_damage");
            }
            if (phy_hp <= 80)
            {
                main_reset_rank[0][4] = 2;
                //抖动
                var shake_x = UnityEngine.Random.Range(-0.01f, 0.01f);
                var shake_y = UnityEngine.Random.Range(-0.03f, 0f);
                main_pos[0][4] = new Vector3(shake_x, shake_y);
                phy_hp -= 20 * Time.deltaTime;
            }

            if (phy_hp <= 0)
            {
                boom();
            }
        }
        else
        {
            if (boxcollider != null)
                Destroy(boxcollider); ;

            if (currentEntry.IsComplete)
            {
                if (!is_die_stop)
                {
                    currentEntry.TimeScale = 0;
                    is_die_stop = true;
                }
            }
            if (is_die_stop)
            {
                main_reset_rank[0][4] = 2;
                //抖动
                var shake_x = UnityEngine.Random.Range(-0.01f, 0.01f);
                var shake_y = UnityEngine.Random.Range(-0.03f, 0f);
                main_pos[0][4] = new Vector3(shake_x, shake_y);

                die_time -= Time.deltaTime;
                if (die_time <= 0)
                {
                    boom();
                }
            }
        }
        //绘制
        if (_renderer != null)
        {
            _renderer.GetPropertyBlock(_propBlock);
            draw_event(_propBlock);
            _renderer.SetPropertyBlock(_propBlock);
        }
    }
    private void HandleAnimationStateEvent(TrackEntry trackEntry, Spine.Event e)
    {
        bool eventMatch = (eventData == e.Data); // Performance recommendation: Match cached reference instead of string.
        if (eventMatch)
        {
            Play();
        }

        bool eventMatch2 = (eventshootData == e.Data);
        if (eventMatch2 && hete_parent != null && hete_data.is_fight)
        {
            hete_parent.is_fight = true;
        }
    }

    private void Play()
    {
        GameWorld.Instance.sound_play(basketball_sound);
        buscket_num -= 1;
        switch(buscket_num)
        {
            case 4:
                skeleton.FindSlot("Zombie_catapult_basketball2").A = 0;
                break;
            case 3:
                skeleton.FindSlot("Zombie_catapult_basketball3").A = 0;
                break;
            case 2:
                skeleton.FindSlot("Zombie_catapult_basketball4").A = 0;
                break;
            case 1:
                skeleton.FindSlot("Zombie_catapult_basketball").A = 0;
                break;
            case 0:
                if (phy_rank == 2)
                {
                    skeleton.SetAttachment("Zombie_catapult_pole", "Zombie_catapult_pole_damage2");
                }
                else
                {
                    skeleton.SetAttachment("Zombie_catapult_pole", "Zombie_catapult_pole2");
                }
                break;
        }
        global.instance_create<Event_basketball>(obj_basketball, transform.position + new Vector3(bas_offset.y * Mathf.Sign(main.localScale.x), 0), Quaternion.identity, item =>
        {
            item.atk = !is_plant ? atk : atk * 3;
            item.obj_self = this;
            item.is_plant = is_plant;
                var bulletchild = item.main;

                var real_phigh = main.localPosition.y + bas_offset.x;
                var g = item.gravity;

                bulletchild.transform.position = transform.position + new Vector3(bas_offset.y * Mathf.Sign(main.localScale.x), real_phigh);


                if (temp_object[0] != null)
                {
                    var temp_zombie = temp_object[0];
                    item.zombie_layer_num = temp_zombie.layer_num;
                    var zsetting = temp_zombie.be_throw_setting;

                    var real_zhigh = temp_zombie.real_throw_vec.y + zsetting.y;

                    item.y_position_offset = -(Vector3)zsetting - temp_zombie.real_throw_vec;

                    var maxhigh = Mathf.Max(real_phigh + 1.6f, real_zhigh + 1.6f);
                    var vspeed = Mathf.Sqrt(Mathf.Abs(2 * g * (maxhigh - real_phigh)));

                    // 2. 计算总飞行时间
                    float discriminant = Mathf.Pow(vspeed, 2) - 2 * g * (real_zhigh - real_phigh);
                    var t_total = (vspeed + Mathf.Sqrt(Mathf.Abs(discriminant))) / g;

                    // 3. 计算初始水平速度
                    var hsp = (temp_zombie.transform.position.x - bas_offset.y * Mathf.Sign(main.localScale.x) - transform.position.x + zsetting.x) / t_total - temp_zombie.normal_hsp;
                    item.vsp_shuiping = (temp_zombie.transform.position.y - transform.position.y) / t_total;
                    item.hsp = hsp;
                    item.vsp = vspeed;
                }
                else
                {
                    var real_zhigh = 0;

                    item.y_position_offset = Vector3.zero;

                    var maxhigh = Mathf.Max(real_phigh + 1.6f, real_zhigh + 1.6f);
                    var vspeed = Mathf.Sqrt(Mathf.Abs(2 * g * (maxhigh - real_phigh)));

                    // 2. 计算总飞行时间
                    float discriminant = Mathf.Pow(vspeed, 2) - 2 * g * (real_zhigh - real_phigh);
                    var t_total = (vspeed + Mathf.Sqrt(Mathf.Abs(discriminant))) / g;

                    var mubiao = is_plant ? 12 : 0;
                    // 3. 计算初始水平速度
                    var hsp = (mubiao + bas_offset.y * Mathf.Sign(main.localScale.x) - transform.position.x) / t_total;

                    item.hsp = hsp;
                    item.vsp = vspeed;
                }
        }, null);

    }

    private void boom()
    {
        GameWorld.Instance.sound_play(die_sound);
        global.instance_create<Event_partical>(global.obj_partical, main.position + new Vector3(0, 0.5f), Quaternion.identity, item =>
        {
            item.Play("投篮爆炸");
            item.transform.localScale = new Vector3(0.7f, 0.7f);
        }, o => { global.sorting_set(o, "layer_partical", 2); });
        global.instance_create<UnitScript>(obj_catapult_boom, main.position + new Vector3(0, 1f), Quaternion.identity, null, o => { global.sorting_set(o, "layer_partical", 1); });
        Destroy(gameObject);
    }
}
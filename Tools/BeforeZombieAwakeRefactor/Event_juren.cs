using Spine;
using Spine.Unity;
using Spine.Unity.Examples;
using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using UnityEngine.XR;

public class Event_juren : zombie_normal
{
    [Header("预制体引用")]
    [SerializeField] private AudioClip squash_sound;
    [SerializeField] private AudioClip die_sound;

    private Spine.AnimationState spineAnimationState;
    private Spine.Skeleton skeleton;
    private Renderer _renderer;
    private MaterialPropertyBlock _propBlock;

    SkeletonAnimation skeletonAnimation2;

    private string ani_idle;
    private string ani_fight;
    private string ani_throw;
    private string ani_death;
    
    private float[] anim_speed;

    private int ani_action;

    [Header("砸僵尸伤害")]
    public float atk = 500f;
    [Header("投掷僵尸")]
    public Zombie_data throw_zombie;

    private string[] weapon;
    //行走停数据
    private float[] walk_time_slot;
    private float[] walk_dis_slot;

    
    private float phy_hp1;
    private float phy_hp2;
    private float phy_throw;
    private bool is_throw;
    private float phy_rank;

    Spine.EventData eventeatData;
    Spine.EventData eventthrowData;
    Spine.EventData eventdeathData;
    Spine.EventData eventshootData;

    [SpineEvent(dataField: "skeletonAnimation2", fallbackToTextField: true)]
    public string eventeatName;
    [SpineEvent(dataField: "skeletonAnimation2", fallbackToTextField: true)]
    public string eventthrowName;
    [SpineEvent(dataField: "skeletonAnimation2", fallbackToTextField: true)]
    public string eventdeathName;
    [SpineEvent(dataField: "skeletonAnimation2", fallbackToTextField: true)]
    public string eventshootName;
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

        butter_hat.gameObject.SetActive(false);
        ice_shadow.gameObject.SetActive(false);
        
        walk_time_slot = new float[] { 0f, 5f, 10f, 14f, 19f, 24f, 29f, 34f, 38f, 43f, 48f };
        walk_dis_slot = new float[] { 79.9f, 57.5f, 42.7f, 25.1f, 22.9f, 14.3f, 2.4f, -24.5f, -42.5f, -42.5f, -44.2f };

        ani_idle = "anim_walk";
        ani_fight = "anim_smash";
        ani_throw = "anim_throw";
        ani_death = "anim_death";
        weapon = new string[] { "Zombie_gargantuar_telephonepole", "Zombie_gargantuar_duckxing", "Zombie_gargantuar_zombie" };
        var random = UnityEngine.Random.Range(0, weapon.Length);
        die_sprite_rank = random;
        skeleton.SetAttachment("Zombie_gargantuar_telephonepole", weapon[random]);

        anim_speed = new float[] { UnityEngine.Random.Range(0.2f, 0.3f), 0.5f, 0.5f ,0.5f};
        
    }
    protected override void On_Start_Init()
    {
        base.On_Start_Init();
        
/*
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
*/
        // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
        animation_script.animation_play(spineAnimationState,0, ani_idle, true, anim_speed[0]);

        //动画变量
        ani_action = 0;
        phy_hp1 = phy_allhp * 2 / 3;
        phy_hp2 = phy_allhp / 3;
        phy_throw = phy_allhp / 2;
        hand_is_throw = false;
        phy_rank = -1;

        eat_plant = null;
        eventeatData = skeletonAnimation.Skeleton.Data.FindEvent(eventeatName);
        eventthrowData = skeletonAnimation.Skeleton.Data.FindEvent(eventthrowName);
        eventdeathData = skeletonAnimation.Skeleton.Data.FindEvent(eventdeathName);
        eventshootData = skeletonAnimation.Skeleton.Data.FindEvent(eventshootName);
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
        
        TrackEntry currentEntry = spineAnimationState.GetCurrent(0);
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
                    item.anim_name = "巨人";
                    item.draw_event(is_mask || is_water, view_pos.y - mask_depth);
                }, o => { global.sorting_set(o, layer_id, zhanwei_nowid + 1); });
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
            global.instance_create<UnitScript>(zombie_prefab_use.obj_ice_break, shadow.position + new Vector3(0,0.5f), Quaternion.identity, null, o => { global.sorting_set(o, layer_id, zhanwei_nowid + 1); });
            is_ice = false;
        }

        if (butter > 0)
        {
            if (!is_butter)
            {
                butter_hat.gameObject.SetActive(true);
                Spine.Bone butter_bone = skeleton.FindSlot("anim_head1").Bone;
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

            if (now_speed > 0)
            {
                //是否在啃植物
                eat_plant = scr_justify_zombie_eat(transform.position,eat_data,2);
                switch (ani_action)
                {
                    case 0:
                        if (phy_hp <= phy_throw && !is_throw)
                        {
                            ani_action = 2;
                            animation_script.animation_play(spineAnimationState, 0, ani_throw, true, anim_speed[ani_action]);
                            break;
                        }
                        if (eat_plant)
                        {
                            ani_action = 1;
                            animation_script.animation_play(spineAnimationState, 0, ani_fight, false, anim_speed[ani_action]);
                        }
                        break;
                    case 1:
                        if (currentEntry.IsComplete)
                        {
                            if (phy_hp <= phy_throw && !is_throw)
                            {
                                ani_action = 2;
                                animation_script.animation_play(spineAnimationState, 0, ani_throw, true, anim_speed[ani_action]);
                                break;
                            }
                            if (eat_plant)
                            {
                                ani_action = 1;
                                animation_script.animation_play(spineAnimationState, 0, ani_fight, false, anim_speed[ani_action]);
                            }
                            else
                            {
                                ani_action = 0;
                                animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);
                            }
                        }
                        break;
                    case 2:
                        if (currentEntry.IsComplete && !is_throw)
                        {
                            is_throw = true;
                            ani_action = 0;
                            animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);
                        }
                        break;
                }

                //行走停
                if (ani_action == 0)
                {
                    float the_speed = currentEntry.TimeScale * main.localScale.x;
                    for (int i = 0; i < walk_dis_slot.Length - 1; i++)
                    {
                        var max_frame = walk_time_slot[i + 1];
                        var min_frame = walk_time_slot[i];

                        if (currentFrame >= min_frame && currentFrame < max_frame)
                        {
                            Vector3 min_dis = new Vector3((walk_dis_slot[i]) / 100f, 0, 0);
                            Vector3 max_dis = new Vector3((walk_dis_slot[i + 1]) / 100f, 0, 0);

                            transform.position += (max_dis - min_dis) / ((max_frame - min_frame) / global.FPS) * the_speed * (is_gameover_walk ? Time.unscaledDeltaTime : Time.deltaTime);;
                        }
                    }
                    normal_hsp = 0.3f * the_speed;
                }
                else
                {
                    normal_hsp = 0;
                }
            }
            else
            {
                normal_hsp = 0;
            }
            //血量展示僵尸形态
            if (phy_hp > phy_allhp)
                phy_hp = phy_allhp;

            if (phy_hp > phy_hp1 && phy_rank != 0)
            {
                phy_rank = 0;
                skinSwapper.SetPartState("Zombie_gargantuar_outerarm_lower", 0);
                skinSwapper.SetPartState("anim_head1", 0);
            }

            if (phy_hp <= phy_hp1 && phy_hp > phy_hp2 && phy_rank != 1)
            {
                phy_rank = 1;
                skinSwapper.SetPartState("Zombie_gargantuar_outerarm_lower", 1);
                skinSwapper.SetPartState("anim_head1", 0);
            }

            if (phy_hp <= phy_hp2 && phy_rank != 2)
            {
                phy_rank = 2;
                skinSwapper.SetPartState("Zombie_gargantuar_outerarm_lower", 1);
                skinSwapper.SetPartState("anim_head1", 1);
            }

            if (phy_hp <= 0)
            {
                if(boxcollider != null)
                {
                    Destroy(boxcollider);;
                    skinSwapper.SetPartState("Zombie_gargantuar_outerarm_lower", 1);
                    skinSwapper.SetPartState("anim_head1", 1);
                    hat_hp = 0;
                    defence_hp = 0;
                    phy_hp = 0;

                    butter = 0;
                    ice = 0;
                    dizzy = 0;
                    now_speed = cool_speed * global.zombierampage;
                    ani_action = 3;
                    currentEntry.TimeScale = anim_speed[ani_action] * now_speed;
                    animation_script.animation_play(spineAnimationState, 0, ani_death, false, anim_speed[ani_action]);
                    GameWorld.Instance.sound_play(die_sound);
                    is_die = true;
                }
            }
        }
        //死亡后才会运行
        else
        {
            if(boxcollider != null)
                Destroy(boxcollider);;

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
                die_time -= Time.deltaTime;
                if (die_time <= 0)
                {
                    if (is_fuhuo)
                    {
                        //水中死亡：复活粒子也要下沉 water_depth
                        var fuhuo_pos = transform.position;
                        if (is_water || dead_in_water)
                            fuhuo_pos.y = grass_script.scr_grass(0, layer_num).y - water_depth;
                        global.instance_create<Event_boss8fuhuopartical>(zombie_prefab_use.obj_boss8fuhuopartical, fuhuo_pos, Quaternion.identity, item =>
                        {
                            item.zombie_Data = zombiedata;
                            item.hete_data = hete_data;
                            item.layer_num = layer_num;
                        }, o => { global.sorting_set(o, layer_id, zhanwei_nowid + 1); });
                    }
                    if (is_noyinxing == 1)
                    {
                        //水中死亡：尸体也要下沉 water_depth
                        var corpse_pos = main_child.position;
                        if (is_water || dead_in_water)
                            corpse_pos.y = grass_script.scr_grass(0, layer_num).y - water_depth;
                        global.instance_create<Event_zombie_death>(zombie_prefab_use.zombie_death, corpse_pos, Quaternion.identity, item =>
                        {
                            item.gameObject.transform.localScale = main_child.lossyScale * 0.5f;
                            item.GetComponent<SpriteRenderer>().sprite = die_sprite[die_sprite_rank];
                            item.is_fuhuo = is_fuhuo;
                            item.zhanwei_select = zhanwei_select;
                            item.zhanwei_id = zhanwei_id;
                            item.draw_event(tempcolor.r, tempcolor.g, tempcolor.b, is_mask || is_water || dead_in_water, view_pos.y - mask_depth, is_fuhuo, imitate, 模仿灰色倍率);
                        }, o => { global.sorting_set(o, layer_id, zhanwei_nowid + 1); });
                        is_recycle_zhanwei = false;
                    }
                    Destroy(gameObject);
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
        bool eventMatch = (eventeatData == e.Data);
        if (eventMatch)
        {
            global.main_camera.shake_camera(0.1f, new Vector4(0.04f, -0.05f, 0f, 0.02f));
            GameWorld.Instance.sound_play(squash_sound);
            
            if (eat_plant != null)
            {
                if (eat_plant is plantparent p)
                {
                    if (p.is_no_squash)
                    {
                        p_and_z_script.scr_hurt_calculate(atk, eat_plant,this, 0);
                    }
                    else
                    {
                        p.scr_squash();
                    }
                }
                else if (eat_plant is zombieparent)
                {
                    p_and_z_script.scr_hurt_calculate(atk, eat_plant,this, 0);
                }
            }
        }

        eventMatch = (eventthrowData == e.Data); 
        if (eventMatch)
        {
            Spine.Bone bone = skeleton.FindSlot("Zombie_imp_body1").Bone;
            Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
            p_and_z_script.scr_zombie_create(throw_zombie, null, wpos.x, layer_num, is_plant, imitate, 模仿灰色倍率,
                action: a => { a.GetComponent<Event_xiaogui>().is_throw = true; });
            skeleton.FindSlot("Zombie_gargantuar_whiterope").A = 0;
            skeleton.FindSlot("Zombie_imp_body1").A = 0;
            skeleton.FindSlot("Zombie_imp_body2").A = 0;
            skeleton.FindSlot("Zombie_imp_head").A = 0;
            skeleton.FindSlot("Zombie_imp_innerarm_lower").A = 0;
            skeleton.FindSlot("Zombie_imp_innerarm_upper").A = 0;
            skeleton.FindSlot("Zombie_imp_innerleg_foot").A = 0;
            skeleton.FindSlot("Zombie_imp_innerleg_lower").A = 0;
            skeleton.FindSlot("Zombie_imp_innerleg_upper").A = 0;
            skeleton.FindSlot("Zombie_imp_jaw").A = 0;
            skeleton.FindSlot("Zombie_imp_outerarm_lower").A = 0;
            skeleton.FindSlot("Zombie_imp_outerarm_upper").A = 0;
            skeleton.FindSlot("Zombie_imp_outerleg_foot").A = 0;
            skeleton.FindSlot("Zombie_imp_outerleg_lower").A = 0;
            skeleton.FindSlot("Zombie_imp_outerleg_upper").A = 0;
        }

        eventMatch = (eventdeathData == e.Data);
        if (eventMatch)
        {
            GameWorld.Instance.sound_play(squash_sound);
            global.main_camera.shake_camera(0.1f, new Vector4(0.04f, -0.05f, 0f, 0.02f));
        }

        eventMatch = (eventshootData == e.Data);
        if (eventMatch && hete_parent != null && hete_data.is_fight)
        {
            hete_parent.is_fight = true;
        }
    }
}
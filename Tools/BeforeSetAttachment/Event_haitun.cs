using Spine;
using Spine.Unity;
using Spine.Unity.Examples;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using Unity.Entities.UniversalDelegates;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using UnityEngine.XR;

public class Event_haitun : zombie_normal
{
    [Header("预制体引用")]
    [SerializeField] private Sprite spr_ZombieHaitunHead;
    [SerializeField] private Sprite spr_Zombie_haitun_outerarm_lower;
    [SerializeField] private AudioClip[] phy_throw_sound;
    [SerializeField] private AudioClip swim_sound;
    [SerializeField] private AudioClip jump_sound;
    [SerializeField] private AudioClip unjump_sound;

    private Spine.AnimationState spineAnimationState;
    private Spine.Skeleton skeleton;
    private Renderer _renderer;
    private MaterialPropertyBlock _propBlock;

    SkeletonAnimation skeletonAnimation2;

    private string ani_fight;
    private string ani_walk;
    private string ani_walk_dolphin;
    private string ani_swim;
    private string ani_throw_dolphin;
    private string ani_run;
    private string ani_death;
    private string ani_jump;
    private float[] anim_speed;

    private int ani_action;

    [Header("跳跃时的eat_data")]
    public Vector2 jump_data = new Vector2(0,0.8f);

    [Header("骑行速度")] 
    public float ride_speed = 1f;
    [Header("伤害")]
    public float atk = 100;
    private Vector3 now_bullet_get_pos_offset;
    //行走停数据
    private float[][] walk_time_slot;
    private float[][] walk_dis_slot;

    private gongyuan_parent[] uncan_jump = new gongyuan_parent[2];
    [Header("高坚果距离落脚")]
    public float gaojianguo_dx = 0.2f;

    Spine.EventData eventeatData;
    Spine.EventData eventshootData;
    Spine.EventData eventswimData;
    Spine.EventData eventdeepswimData;
    [SpineEvent(dataField: "skeletonAnimation2", fallbackToTextField: true)]
    public string eventeatName;
    [SpineEvent(dataField: "skeletonAnimation2", fallbackToTextField: true)]
    public string eventswimName;
    [SpineEvent(dataField: "skeletonAnimation2", fallbackToTextField: true)]
    public string eventdeepswimName;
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
        
        walk_time_slot = new float[4][];
        walk_time_slot[0] = new float[] { 0f,4f ,7f,11f,15f,19f,24f,28f,32f,38f};//行走
        walk_time_slot[1] = new float[] { 21f, 36f};//扔海豚
        walk_time_slot[2] = new float[] { 1f,15f };//跳
        walk_time_slot[3] = new float[] { 0f, 5f, 8f,12f,16f,21f,26f,31f,35f,41f};//游
        walk_dis_slot = new float[4][];
        walk_dis_slot[0] = new float[] { 59.9f , 55.6f , 47.3f,42.2f,37.4f,32.7f,25.7f,17.5f,9.3f,-1.4f};
        walk_dis_slot[1] = new float[] { 48.13179f , -13.0f};
        walk_dis_slot[2] = new float[] { -13.01f,-128.74f};
        walk_dis_slot[3] = new float[] { 59.9f , 55.6f , 47.3f, 42.2f , 37.4f ,  32.2f , 25.7f,17.5f,9.3f,-1.4f };

        ani_run = "anim_ride";
        ani_walk = "anim_walk";
        ani_walk_dolphin = "anim_walkdolphin";
        ani_throw_dolphin = "anim_jumpinpool";
        ani_fight = "anim_eat";
        ani_swim = "anim_swim";
        ani_death = "anim_death";
        ani_jump = "anim_dolphinjump";
        //                                    walk,throw_dolphin,ride,jump,swim,eat,die
        anim_speed = new float[] { UnityEngine.Random.Range(0.7f, 0.8f), 1f,0.6f,0.4f,UnityEngine.Random.Range(0.3f, 0.4f), 0.7f, 0.7f };

    }
    protected override void On_Start_Init()
    {
        base.On_Start_Init();
        now_bullet_get_pos_offset = be_throw_setting;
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
        
        //动画变量
        ani_action = 0;
        animation_script.animation_play(spineAnimationState, 0, ani_walk_dolphin, true, anim_speed[ani_action]);

        eat_plant = null;
        eventeatData = skeletonAnimation.Skeleton.Data.FindEvent(eventeatName);
        eventshootData = skeletonAnimation.Skeleton.Data.FindEvent(eventshootName);
        eventswimData = skeletonAnimation.Skeleton.Data.FindEvent(eventswimName);
        eventdeepswimData = skeletonAnimation.Skeleton.Data.FindEvent(eventdeepswimName);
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
                    item.anim_name = "普僵";
                    item.draw_event(is_mask || is_water, view_pos.y - mask_depth);
                }, o => { global.sorting_set(o, layer_id, zhanwei_nowid); });
                is_recycle_zhanwei = false;
            }
            Destroy(gameObject);
            return;
        }
        if (kill == 2)
            return;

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
                Spine.Bone butter_bone = skeleton.FindSlot("Zombie_dolphinrider_head").Bone;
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
                switch (ani_action)
                {
                    case 0:
                        if (transform.position.x < global.grass_startx + global.grass_dx * 9.5f && transform.position.x > global.grass_startx)
                        {
                            ani_action = 1;
                            animation_script.animation_play(spineAnimationState, 0, ani_throw_dolphin, false, anim_speed[ani_action]);
                        }
                        break;
                    case 1:
                        if (currentEntry.IsComplete)
                        {
                            is_noshadow = true;
                            ani_action = 2;
                            animation_script.animation_play(spineAnimationState, 0, ani_run, true, anim_speed[ani_action]);
                            be_throw_setting -= new Vector2(0, water_depth);
                        }
                        break;
                    case 2:
                        eat_plant = scr_justify_zombie_eat(transform.position, jump_data);
                        if (transform.position.x < global.grass_startx)
                        {
                            GameWorld.Instance.sound_play(swim_sound);
                            var str = "layer_fight_line_bullet_" + layer_num.ToString();
                            global.instance_create<Event_partical>(global.obj_partical, view_pos- new Vector3(0.4f,0f), Quaternion.identity, item =>
                            {
                                item.Play("水花");
                                item.transform.localScale = new Vector3(0.8f, 0.6f, 1);
                            }, o => { global.sorting_set(o, str, 0); });
                            ani_action = 0;
                            animation_script.animation_play(spineAnimationState, 0, ani_walk_dolphin, true, anim_speed[ani_action]);
                            is_noshadow = false;
                            be_throw_setting = now_bullet_get_pos_offset;
                        }
                        else if (phy_hp > head_throw_hp && eat_plant != null)
                        {
                            ani_action = 3;
                            animation_script.animation_play(spineAnimationState, 0, ani_jump, false, anim_speed[ani_action]);
                            unhit_rank = 2;
                            GameWorld.Instance.sound_play(jump_sound);
                        }
                        break;
                    case 3:
                        transform.position -= new Vector3(global.grass_dx * 1.5f, 0, 0) * Time.deltaTime * currentEntry.TimeScale * main.localScale.x;
                        if (eat_plant)
                        {
                            Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu && c.is_high && (c.layer_num == layer_num || c.layer_num == eat_plant.layer_num));
                            Func<zombieparent, bool> funcz = _ => false;
                            uncan_jump = collision_script.scr_collision_line_justify(eat_plant.self_transform.position, transform.position,false, _buffer, layer_mask, funcp, funcz, -2, gameObject);
                        }
                        if (!uncan_jump[0] || eat_plant == null)
                        {
                            if (currentEntry.IsComplete)
                            {
                                ani_action = 4;
                                animation_script.animation_play(spineAnimationState, 0, ani_swim, true, anim_speed[ani_action]);
                                unhit_rank = 0;
                            }
                        }
                        else
                        {
                            if (currentFrame >= 7)
                            {
                                transform.position = uncan_jump[0].transform.position + new Vector3(gaojianguo_dx, 0, 0);
                                change_line_y = uncan_jump[0].transform.position.y;
                                GameWorld.Instance.sound_play(unjump_sound);
                                ani_action = 4;
                                animation_script.animation_play(spineAnimationState, 0, ani_swim, true, anim_speed[ani_action]);
                                unhit_rank = 0;
                                main_pos[0][4] = new Vector3(0, 0.25f, 0);
                            }
                        }
                        break;
                    case 4:
                    case 5:
                        if (transform.position.x < global.grass_startx)
                        {
                            GameWorld.Instance.sound_play(swim_sound);
                            var str = "layer_fight_line_bullet_" + layer_num.ToString();
                            global.instance_create<Event_partical>(global.obj_partical, view_pos- new Vector3(0.4f,0f), Quaternion.identity, item =>
                            {
                                item.Play("水花");
                                item.transform.localScale = new Vector3(0.8f, 0.6f, 1);
                            }, o => { global.sorting_set(o, str, 0); });
                            ani_action = 0;
                            animation_script.animation_play(spineAnimationState, 0, ani_walk, true, anim_speed[ani_action]);
                            is_noshadow = false;
                            be_throw_setting = now_bullet_get_pos_offset;
                        }
                        else if (phy_hp > head_throw_hp)
                        {
                            eat_plant = scr_justify_zombie_eat(transform.position, eat_data);
                            if (eat_plant && ani_action == 4)
                            {
                                ani_action = 5;
                                animation_script.animation_play(spineAnimationState, 0, ani_fight, true, anim_speed[ani_action]);
                            }

                            if (ani_action == 5)
                            {
                                if (!eat_plant)
                                {
                                    ani_action = 4;
                                    animation_script.animation_play(spineAnimationState, 0, ani_swim, true, anim_speed[ani_action]);
                                }
                                else
                                {
                                    p_and_z_script.scr_hurt_calculate_zombie_atk(atk * now_speed * Time.deltaTime, eat_plant, this);
                                }
                            }
                        }
                        break;
                }

                //行走停
                if (ani_action == 0 || ani_action == 1 || ani_action == 3 || ani_action == 4)
                {
                    float the_speed = currentEntry.TimeScale * main.localScale.x;
                    int now_anim = 0;
                    switch (ani_action)
                    {
                        case 0:
                            now_anim = 0;
                            normal_hsp = 0.3f * the_speed;
                            break;
                        case 1:
                            now_anim = 1;
                            normal_hsp = 0.3f * the_speed;
                            break;
                        case 3:
                            now_anim = 2;
                            normal_hsp = 0.3f * the_speed;
                            break;
                        case 4:
                            now_anim = 3;
                            normal_hsp = 0.3f * the_speed;
                            break;
                    }
                    for (int i = 0; i < walk_dis_slot[now_anim].Length - 1; i++)
                    {
                        var max_frame = walk_time_slot[now_anim][i + 1];
                        var min_frame = walk_time_slot[now_anim][i];

                        if (currentFrame >= min_frame && currentFrame < max_frame)
                        {
                            Vector3 min_dis = new Vector3((walk_dis_slot[now_anim][i]) / 100f, 0, 0);
                            Vector3 max_dis = new Vector3((walk_dis_slot[now_anim][i + 1]) / 100f, 0, 0);

                            transform.position += (max_dis - min_dis) / ((max_frame - min_frame) / global.FPS) * the_speed * (is_gameover_walk ? Time.unscaledDeltaTime : Time.deltaTime);;
                        }
                    }
                }
                else
                {
                    if (ani_action == 2)
                    {
                        float the_speed = currentEntry.TimeScale * main.localScale.x;
                        normal_hsp = ride_speed * the_speed;
                        transform.position -= new Vector3(normal_hsp, 0) * Time.deltaTime;
                    }
                    else
                        normal_hsp = 0;
                }
            }
            else
            {
                normal_hsp = 0;
            }

            //血量展示僵尸形态
            if (phy_hp <= hand_throw_hp && !hand_is_throw)
            {
                throw_hand();
            }

            if (phy_hp <= head_throw_hp && !head_is_throw)
            {
                throw_head();no_butter = true;
            }

            if (head_is_throw)
                phy_hp -= 20 * Time.deltaTime;

            if (phy_hp <= 0)
            {
                if(boxcollider != null)
                {
                    Destroy(boxcollider);;
                    throw_hand();
                    hat_hp = 0;
                    defence_hp = 0;
                    phy_hp = 0;

                    butter = 0;
                    ice = 0;
                    dizzy = 0;
                    now_speed = cool_speed * global.zombierampage;
                    ani_action = 6;
                    currentEntry.TimeScale = anim_speed[ani_action] * now_speed;
                    animation_script.animation_play(spineAnimationState,0,ani_death, false, anim_speed[ani_action]);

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
                Destroy(gameObject);
                return;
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

    private void throw_hand()
    {
        skeleton.SetAttachment("Zombie_dolphinrider_outerarm_upper", "Zombie_dolphinrider_outerarm_upper2");

        skeleton.FindSlot("Zombie_dolphinrider_outerarm_lower").A = 0;

        skeleton.FindSlot("Zombie_dolphinrider_outerarm_hand").A = 0;

        if (!hand_is_throw)
        {
            GameWorld.Instance.sound_play(phy_throw_sound[UnityEngine.Random.Range(0, phy_throw_sound.Length)]);
            Spine.Bone bone = skeleton.FindBone("Zombie_dolphinrider_outerarm_lowerthrow");
            Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
            var bone_ag = bone.WorldRotationY - 90;
            scr_stuff_throw(this, wpos, Quaternion.Euler(new Vector3(0, 0, bone_ag)), layer_id, zhanwei_nowid, spr_Zombie_haitun_outerarm_lower, Vector3.Scale(new Vector3(0.8f, 0.8f, 1f),transform.localScale), 1);
            hand_is_throw = true;
        }
    }

    private void throw_head()
    {
        if (!head_is_throw)
        {
            GameWorld.Instance.sound_play(phy_throw_sound[UnityEngine.Random.Range(0, phy_throw_sound.Length)]);
            if (hete_data != null)
            {
                Spine.Bone rootBone = skeleton.FindBone("Zombie_dolphinrider_allhead");

                if (rootBone == null)
                {
                    Debug.LogWarning($"未找到骨骼: Zombie_dolphinrider_allhead");
                    return;
                }

                // 收集骨骼层级下的所有骨骼（包括自身）
                List<Spine.Bone> boneHierarchy = new List<Spine.Bone>();
                CollectBoneHierarchy(rootBone, boneHierarchy);

                // 隐藏这些骨骼下的所有插槽
                HideSlotsUnderBones(skeleton, boneHierarchy);

                if (hete_parent != null)
                    Destroy(hete_parent.gameObject);
            }
            
            skeleton.FindSlot("Zombie_dolphinrider_head").A = 0;
            skeleton.FindSlot("head2").A = 0;

            Spine.Bone bone = skeleton.FindSlot("Zombie_dolphinrider_head").Bone;
            Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
            var bone_ag = bone.WorldRotationY - 90f;
            scr_stuff_throw(this, wpos, Quaternion.Euler(new Vector3(0, 0, bone_ag)), layer_id, zhanwei_nowid, spr_ZombieHaitunHead, Vector3.Scale(new Vector3(0.8f, 0.8f, 1f), transform.localScale), 0);
            head_is_throw = true;
        }
    }

    protected override void enter_water()
    {
        
    }

    protected override void exit_water()
    {

    }

    protected override void car_kill()
    {
        base.car_kill();
        throw_hand();
        throw_head();
    }
    private void HandleAnimationStateEvent(TrackEntry trackEntry, Spine.Event e)
    {
        //bool eventMatch = string.Equals(e.Data.Name, eventName, System.StringComparison.Ordinal); // Testing recommendation: String compare.
        bool eventMatch = (eventeatData == e.Data); // Performance recommendation: Match cached reference instead of string.
        if (eventMatch && phy_hp > head_throw_hp && eat_plant != null)
        {
            p_and_z_script.scr_hurt_calculate_zombie_hit(atk * Time.deltaTime * now_speed, eat_plant,this);
            if (eat_plant.eat_change_line)
            {
                GameWorld.Instance.sound_play(zombie_prefab_use.la_sound[UnityEngine.Random.Range(0, zombie_prefab_use.la_sound.Length)]);
                change_line_set();
            }
        }

        eventMatch = (eventshootData == e.Data);
        if (eventMatch && hete_parent != null && hete_data.is_fight)
        {
            hete_parent.is_fight = true;
        }

        eventMatch = (eventswimData == e.Data);
        if (eventMatch)
        {
            GameWorld.Instance.sound_play(swim_sound);
            var str = "layer_fight_line_bullet_" + layer_num.ToString();
            global.instance_create<Event_partical>(global.obj_partical, view_pos - new Vector3(0.4f,0f), Quaternion.identity, item =>
            {
                item.Play("水花");
                item.transform.localScale = new Vector3(0.8f, 0.6f, 1);
            }, o => { global.sorting_set(o, str, 0); });
        }
        
        eventMatch = (eventdeepswimData == e.Data);
        if (eventMatch)
        {
            GameWorld.Instance.sound_play(swim_sound);
            var str = "layer_fight_line_bullet_" + layer_num.ToString();
            global.instance_create<Event_partical>(global.obj_partical, view_pos - new Vector3(0.4f,0.3f), Quaternion.identity, item =>
            {
                item.Play("水花");
                item.transform.localScale = new Vector3(0.8f, 0.6f, 1);
            }, o => { global.sorting_set(o, str, 0); });
        }
    }
}
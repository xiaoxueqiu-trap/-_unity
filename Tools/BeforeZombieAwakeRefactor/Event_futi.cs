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
public class Event_futi : zombie_normal
{
    [Header("预制体引用")]
    [SerializeField] private Sprite spr_ZombieLadderHead;
    [SerializeField] private Sprite spr_Zombie_ladder_1_damage2;
    [SerializeField] private Sprite spr_Zombie_ladder_outerarm_lower;
    [SerializeField] private AudioClip[] phy_throw_sound;
    [SerializeField] private AudioClip[] phy_down_sound;
    [SerializeField] private AudioClip tizi_sound;

    private Spine.AnimationState spineAnimationState;
    private Spine.Skeleton skeleton;
    private Renderer _renderer;
    
    private MaterialPropertyBlock _propBlock;
    SkeletonAnimation skeletonAnimation2;

    private string[] ani_fight;
    private string[] ani_walk;
    private string ani_death;
    private string ani_placeladder;
    private float[] anim_speed;

    private int ani_action;
    private gongyuan_parent temp_eat_plant;

    private float ladder_speed;

    [Header("伤害")]
    public float atk = 100;

    //行走停数据
    private float[] walk_time_slot;
    private float[] walk_dis_slot;

    private int ladder_rank;

    Spine.EventData eventeatData;
    Spine.EventData eventshootData;

    [SpineEvent(dataField: "skeletonAnimation2", fallbackToTextField: true)]
    public string eventeatName;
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
        
        walk_time_slot = new float[] {0f, 4f,8f,13f,18f,22f,27f,32f,37f,41f,46f};
        walk_dis_slot = new float[] { 39.9f, 36.6f, 25.1f, 5.5f, 1.7f, 1.7f, -3f, -13.9f, -24.2f,-26.1f, -26.1f };
        ani_walk = new string[] { "anim_ladderwalk","anim_walk" };
        ani_fight = new string[] { "anim_laddereat", "anim_eat" };
        ani_death = "anim_death";
        ani_placeladder = "anim_placeladder";

        //                                  walk.eat,placeladder,die
        anim_speed = new float[] { UnityEngine.Random.Range(1f, 1.1f), 1.2f, 1f ,0.8f};
    }
    protected override void On_Start_Init()
    {
        base.On_Start_Init();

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
        
        ladder_rank = 0;
        ladder_speed = 0.5f;
        // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
        animation_script.animation_play(spineAnimationState,0, ani_walk[ladder_rank], true, anim_speed[0]);

        //动画变量
        ani_action = 0;

        ciligu_fangju = new ciligu_fangju_set[1];
        ciligu_fangju[0] = new ciligu_fangju_set
        {
            fangju_sprite = ciligu_sprite[0],
            bone_name = "Zombie_ladder_1"
        };

        eat_plant = null;
        eventeatData = skeletonAnimation.Skeleton.Data.FindEvent(eventeatName);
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
                    item.anim_name = "普僵";
                    item.draw_event(is_mask || is_water, view_pos.y - mask_depth);
                }, o => { global.sorting_set(o, layer_id, zhanwei_nowid + 1); });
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
            global.instance_create<UnitScript>(zombie_prefab_use.obj_ice_break, shadow.position + new Vector3(0,0.5f), Quaternion.identity, null, o => { global.sorting_set(o, layer_id, zhanwei_nowid + 1); });
            is_ice = false;
        }

        if (butter > 0)
        {
            if (!is_butter)
            {
                butter_hat.gameObject.SetActive(true);
                Spine.Bone butter_bone = skeleton.FindSlot("Zombie_ladder_head").Bone;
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
            if(ani_action == 0 && ladder_rank == 1)
                currentEntry.TimeScale = anim_speed[ani_action] * now_speed * ladder_speed;
            else
                currentEntry.TimeScale = anim_speed[ani_action] * now_speed;
            if (hete_Entry != null)
                hete_Entry.TimeScale = now_speed * hete_data.动画速度;

            color_calculate();

            if (now_speed > 0)
            {
                //是否在啃植物
                eat_plant = scr_justify_zombie_eat(transform.position,eat_data);
                if (phy_hp > head_throw_hp)
                {
                    if (eat_plant != null)
                    {
                        if (eat_plant is plantparent p && defence_rank != 3)
                        {
                            if (p.ladder_set && ani_action != 2)
                            {
                                if (!p.is_ladder)
                                {
                                    ani_action = 2;
                                    temp_eat_plant = eat_plant;
                                    animation_script.animation_play(spineAnimationState, 0, ani_placeladder, false, anim_speed[ani_action]);
                                    currentEntry.TrackTime = 0;
                                }
                            }
                        }
                    }
                }

                eat_anim_change();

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
            if (defence_rank != 3)
            {
                if (defence_hp > defence_allhp)
                    defence_hp = defence_allhp;


                if (defence_hp > defence_hp1 && defence_rank != 0)
                {
                    defence_rank = 0;
                    ciligu_fangju[0].fangju_sprite = ciligu_sprite[0];
                    animation_script.scr_change_ani_pic(skeletonAnimation, 2, "Zombie_ladder_1", "Zombie_ladder_1", 0f, 0f);
                }

                if (defence_hp <= defence_hp1 && defence_hp > defence_hp2 && defence_rank != 1)
                {
                    defence_rank = 1;
                    ciligu_fangju[0].fangju_sprite = ciligu_sprite[1];
                    animation_script.scr_change_ani_pic(skeletonAnimation, 2, "Zombie_ladder_1", "Zombie_ladder_1_damage1", 0f, 0f);
                }

                if (defence_hp <= defence_hp2 && defence_rank != 2)
                {
                    defence_rank = 2;
                    ciligu_fangju[0].fangju_sprite = ciligu_sprite[2];
                    animation_script.scr_change_ani_pic(skeletonAnimation, 2, "Zombie_ladder_1", "Zombie_ladder_1_damage2", 0f, 0f);
                }

                if (defence_hp <= 0 || ciligu_fangju[0].is_null == 1)
                {
                    defence_rank = 3;
                    if (ciligu_fangju[0].is_null != 1)
                    {
                        Spine.Bone bone = skeleton.FindSlot("Zombie_ladder_1").Bone;
                        Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
                        scr_stuff_throw(this, wpos, Quaternion.identity, layer_id, zhanwei_nowid + 1, spr_Zombie_ladder_1_damage2, Vector3.Scale(new Vector3(0.8f, 0.8f, 1f), transform.localScale), 3,false);
                        ciligu_fangju[0].is_null = 1;
                    }
                    ladder_rank = 1;
                    if (ani_action == 1)
                    {
                        animation_script.animation_play(spineAnimationState, 0, ani_fight[ladder_rank], true, anim_speed[ani_action], animationTime);
                    }
                    if (ani_action == 0)
                    {
                        animation_script.animation_play(spineAnimationState, 0, ani_walk[ladder_rank], true, anim_speed[ani_action], animationTime);
                    }
                    defence_hp = 0;
                }
            }
            else
            {
                defence_hp = 0;
            }
            //血量展示僵尸形态
            if (phy_hp <= hand_throw_hp && !hand_is_throw && defence_rank == 3)
            {
                throw_hand();
            }

            if (phy_hp <= head_throw_hp && !head_is_throw)
            {
                for (int i = 0; i < ciligu_fangju.Length; i++)
                    if (ciligu_fangju[i].is_null == 0)
                        ciligu_fangju[i].is_null = 2;
                throw_head();no_butter = true;
            }

            if (head_is_throw)
                phy_hp -= 20 * Time.deltaTime;

            if (phy_hp <= 0)
            {
                if(boxcollider != null)
                {
                    if (defence_rank != 3)
                    {
                        defence_rank = 3;
                        Spine.Bone bone = skeleton.FindSlot("Zombie_ladder_1").Bone;
                        Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
                        scr_stuff_throw(this, wpos, Quaternion.identity, layer_id, zhanwei_nowid + 1, spr_Zombie_ladder_1_damage2, Vector3.Scale(new Vector3(0.8f, 0.8f, 1f), transform.localScale), 3, false);
                        defence_hp = 0;
                    }

                    Destroy(boxcollider);;
                    throw_hand();
                    hat_hp = 0;
                    defence_hp = 0;
                    phy_hp = 0;

                    butter = 0;
                    ice = 0;
                    dizzy = 0;
                    now_speed = cool_speed * global.zombierampage;
                    currentEntry.TimeScale = anim_speed[3] * now_speed;
                    ani_action = 3;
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
                if (!is_die_stop)
                {
                    currentEntry.TimeScale = 0;
                    is_die_stop = true;
                    GameWorld.Instance.sound_play(phy_down_sound[UnityEngine.Random.Range(0, phy_down_sound.Length)]);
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

    private void throw_hand()
    {
        skinSwapper.SetPartState("Zombie_ladder_outerarm_upper", 1);

        skeleton.FindSlot("Zombie_ladder_outerarm_lower").A = 0;

        skeleton.FindSlot("Zombie_ladder_outerarm_hand2").A = 0;

        if (!hand_is_throw)
        {
            GameWorld.Instance.sound_play(phy_throw_sound[UnityEngine.Random.Range(0, phy_throw_sound.Length)]);
            Spine.Bone bone = skeleton.FindBone("Zombie_ladder_outerarm_lowerthrow");
            Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
            var bone_ag = bone.WorldRotationY - 90;
            scr_stuff_throw(this, wpos, Quaternion.Euler(new Vector3(0, 0, bone_ag)), layer_id, zhanwei_nowid + 1, spr_Zombie_ladder_outerarm_lower, Vector3.Scale(new Vector3(0.8f, 0.8f, 1f),transform.localScale), 1);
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
                Spine.Bone rootBone = skeleton.FindBone("Zombie_ladder_allhead");

                if (rootBone == null)
                {
                    Debug.LogWarning($"未找到骨骼: Zombie_ladder_allhead");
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

            skeleton.FindSlot("Zombie_ladder_head").A = 0;
            skeleton.FindSlot("Zombie_ladder_jaw").A = 0;

             Spine.Bone bone = skeleton.FindSlot("Zombie_ladder_head").Bone;
            Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
            var bone_ag = bone.WorldRotationY - 90f;
            scr_stuff_throw(this, wpos, Quaternion.Euler(new Vector3(0, 0, bone_ag)), layer_id, zhanwei_nowid + 1, spr_ZombieLadderHead, Vector3.Scale(new Vector3(0.8f, 0.8f, 1f),transform.localScale), 0);
            head_is_throw = true;
        }
    }
    protected override void car_kill()
    {
        base.car_kill();
        throw_hand();
        throw_head();
    }
    private void eat_anim_change()
    {
        switch (ani_action)
        {
            case 0:
                if (eat_plant && phy_hp > head_throw_hp)
                {
                    ani_action = 1;
                    animation_script.animation_play(spineAnimationState, 0, ani_fight[ladder_rank], true, anim_speed[ani_action]);
                }
                break;
            case 1:
                if (phy_hp > head_throw_hp)
                {
                    if (!eat_plant)
                    {
                        ani_action = 0;
                        animation_script.animation_play(spineAnimationState, 0, ani_walk[ladder_rank], true, anim_speed[ani_action]);
                    }
                    else
                    {
                        p_and_z_script.scr_hurt_calculate_zombie_atk(atk * now_speed * Time.deltaTime, eat_plant, this);
                    }
                }
                break;
            case 2:
                TrackEntry currentEntry = spineAnimationState.GetCurrent(0);
                if (currentEntry.IsComplete)
                {
                    if(temp_eat_plant != null && defence_rank != 3)
                    {
                        if (temp_eat_plant is plantparent p)
                        {
                            if (!p.is_ladder)
                            {
                                GameWorld.Instance.sound_play(tizi_sound);
                                p.is_ladder = true;
                                ciligu_fangju[0].is_null = 1;
                                ladder_rank = 1;
                                ladder_speed = 0.5f;
                                defence_hp = 0;
                                defence_rank = 3;
                            }
                        }
                    }
                    ani_action = 1;
                    animation_script.animation_play(spineAnimationState, 0, ani_fight[ladder_rank], true, anim_speed[ani_action]);
                }
                break;
        }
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

        bool eventMatch2 = (eventshootData == e.Data);
        if (eventMatch2 && hete_parent != null && hete_data.is_fight)
        {
            hete_parent.is_fight = true;
        }
    }
}
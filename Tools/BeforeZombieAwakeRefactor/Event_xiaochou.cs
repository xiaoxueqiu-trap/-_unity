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

public class Event_xiaochou : zombie_normal
{
    [Header("预制体引用")]
    [SerializeField] private Sprite spr_ZombieHead;
    [SerializeField] private Sprite spr_ZombieJackboxArm;
    [SerializeField] private GameObject xiaochou_part;
    [SerializeField] private AudioClip[] phy_throw_sound;
    [SerializeField] private AudioClip[] phy_down_sound;
    [SerializeField] private AudioClip[] jinya_sound;
    [SerializeField] private AudioClip boom_sound;

    private Spine.AnimationState spineAnimationState;
    private Spine.Skeleton skeleton;
    private Renderer _renderer;
    
    private MaterialPropertyBlock _propBlock;

    SkeletonAnimation skeletonAnimation2;

    private string ani_fight;
    private string ani_walk;
    private string ani_death;
    private string ani_pop;
    private float[] anim_speed;

    private int ani_action;

    [Header("伤害")]
    public float atk = 50;
    [Header("爆炸伤害")]
    public float boom_atk = 1800;
    [HideInInspector] public bool xiaochou_sound = true;

    //行走停数据
    private float[] walk_time_slot;
    private float[] walk_dis_slot;

    //开盒倒计时（秒）：早爆 5% 4.4~7.54s，晚爆 95% 13.22~22.68s，生成时随机
    private float boom_alltime = 20f;
    [Header("早爆概率")]
    public float early_boom_rate = 0.05f;
    [Header("早爆开盒时间区间（秒）")]
    public Vector2 early_boom_range = new Vector2(4.4f, 7.54f);
    [Header("晚爆开盒时间区间（秒）")]
    public Vector2 late_boom_range = new Vector2(13.22f, 22.68f);
    [Header("爆炸待机时间")]
    public float boom_wait_time = 0.5f;
    private float temp_time;

    Spine.EventData eventeatData;
    Spine.EventData eventsurpriseData;
    Spine.EventData eventshootData;

    [SpineEvent(dataField: "skeletonAnimation2", fallbackToTextField: true)]
    public string eventeatName;
    [SpineEvent(dataField: "skeletonAnimation2", fallbackToTextField: true)]
    public string eventsurpriseName;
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
        
        walk_time_slot = new float[] { 0f, 1f, 4f, 6f, 8f, 9f, 12f, 14f, 16f, 18f};
        walk_dis_slot = new float[] { 49.9f, 49.9f, 48f, 40.8f, 38.8f, 38.8f, 35.9f, 32.2f,32.2f, 29f};

        ani_walk = "anim_walk";
        ani_fight = "anim_eat";
        ani_death = "anim_death";
        ani_pop = "anim_pop";
        //                                    walk,eat,die,boom
        anim_speed = new float[] { UnityEngine.Random.Range(1f, 1.1f), 0.8f, 0.8f, 0.8f };
    }
    protected override void On_Start_Init()
    {
        base.On_Start_Init();

        //开盒倒计时：早爆丑（低概率，短时间） / 晚爆丑（高概率，长时间）
        if (UnityEngine.Random.value < early_boom_rate)
            boom_alltime = UnityEngine.Random.Range(early_boom_range.x, early_boom_range.y);
        else
            boom_alltime = UnityEngine.Random.Range(late_boom_range.x, late_boom_range.y);
        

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
        animation_script.animation_play(spineAnimationState, 0, ani_walk, true, anim_speed[ani_action]);

        ciligu_fangju = new ciligu_fangju_set[1];
        ciligu_fangju[0] = new ciligu_fangju_set
        {
            fangju_sprite = ciligu_sprite[0],
            bone_name = "Zombie_jackbox_box"
        };

        eat_plant = null;
        eventeatData = skeletonAnimation.Skeleton.Data.FindEvent(eventeatName);
        eventsurpriseData = skeletonAnimation.Skeleton.Data.FindEvent(eventsurpriseName);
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
                Spine.Bone butter_bone = skeleton.FindSlot("Zombie_jackbox_head1").Bone;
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

            if (ciligu_fangju[0].is_null == 1 && ani_action != 3)
            {
                die_sprite_rank = 1;
                skeleton.FindSlot("Zombie_jackbox_box").A = 0;
                skeleton.FindSlot("Zombie_jackbox_handle").A = 0;
                xiaochou_sound = false;
            }

            if (now_speed > 0)
            {
                //是否在啃植物
                //按真实秒倒计时（不乘动画速度，否则冻结/减速会改变开盒时间）
                boom_alltime -= Time.deltaTime;

                if (phy_hp > head_throw_hp && ani_action != 3 && ciligu_fangju[0].is_null == 0)
                {
                    if (boom_alltime <= 0)
                    {
                        GameWorld.Instance.sound_play(jinya_sound[0]);
                        ani_action = 3;
                        animation_script.animation_play(spineAnimationState, 0, ani_pop, false, anim_speed[ani_action]);
                        xiaochou_sound = false;
                        currentEntry.TrackTime = 0;
                        temp_time = boom_wait_time;
                        ciligu_fangju[0].is_null = 2;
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
            if (phy_hp <= hand_throw_hp && !hand_is_throw && ani_action != 3)
            {
                throw_hand();
            }

            if (phy_hp <= head_throw_hp && !head_is_throw && ani_action != 3)
            {
                for (int i = 0; i < ciligu_fangju.Length; i++)
                    if (ciligu_fangju[i].is_null == 0)
                        ciligu_fangju[i].is_null = 2;
                throw_head();
                no_butter = true;
            }

            if (head_is_throw)
                phy_hp -= 20 * Time.deltaTime;

            if (phy_hp <= 0 && ani_action != 3)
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
                    ani_action = 2;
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
        skinSwapper.SetPartState("Zombie_jackbox_outerarm_lower", 1);

        if (!hand_is_throw)
        {
            GameWorld.Instance.sound_play(phy_throw_sound[UnityEngine.Random.Range(0, phy_throw_sound.Length)]);
            Spine.Bone bone = skeleton.FindBone("Zombie_jackbox_outerarm_lower");
            Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
            var bone_ag = bone.WorldRotationY - 90;
            scr_stuff_throw(this, wpos, Quaternion.Euler(new Vector3(0, 0, bone_ag)), layer_id, zhanwei_nowid + 1, spr_ZombieJackboxArm, Vector3.Scale(new Vector3(0.8f, 0.8f, 1f),transform.localScale), 1);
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
                Spine.Bone rootBone = skeleton.FindBone("Zombie_jackbox_allhead1");

                if (rootBone == null)
                {
                    Debug.LogWarning($"未找到骨骼: Zombie_jackbox_allhead1");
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

            skeleton.FindSlot("Zombie_jackbox_head1").A = 0;
            skeleton.FindSlot("Zombie_jackbox_jaw").A = 0;

            Spine.Bone bone = skeleton.FindSlot("Zombie_jackbox_head1").Bone;
            Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
            var bone_ag = bone.WorldRotationY - 90;
            scr_stuff_throw(this, wpos, Quaternion.Euler(new Vector3(0, 0, bone_ag)), layer_id, zhanwei_nowid + 1, spr_ZombieHead, Vector3.Scale(new Vector3(0.8f, 0.8f, 1f), transform.localScale), 0);
            head_is_throw = true;
        }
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
        eventMatch = (eventsurpriseData == e.Data);
        if (eventMatch)
        {
            GameWorld.Instance.sound_play(jinya_sound[UnityEngine.Random.Range(1, jinya_sound.Length)]);
        }

        eventMatch = (eventshootData == e.Data);
        if (eventMatch && hete_parent != null && hete_data.is_fight)
        {
            hete_parent.is_fight = true;
        }
    }

    private void eat_anim_change()
    {
        eat_plant = scr_justify_zombie_eat(transform.position,eat_data);
        switch (ani_action)
        {
            case 0:
                if (eat_plant && phy_hp > head_throw_hp)
                {
                    ani_action = 1;
                    animation_script.animation_play(spineAnimationState, 0, ani_fight, true, anim_speed[ani_action]);
                }
                break;
            case 1:
                if (phy_hp > head_throw_hp)
                {
                    if (!eat_plant)
                    {
                        ani_action = 0;
                        animation_script.animation_play(spineAnimationState, 0, ani_walk, true, anim_speed[ani_action]);
                    }
                    else
                    {
                        p_and_z_script.scr_hurt_calculate_zombie_atk(atk * now_speed * Time.deltaTime, eat_plant, this);
                    }
                }
                break;
            case 3:
                TrackEntry currentEntry = spineAnimationState.GetCurrent(0);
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
                    temp_time -= Time.deltaTime;
                    if(temp_time <= 0)
                    {
                        GameWorld.Instance.sound_play(boom_sound);
                        global.instance_create<Event_partical>(global.obj_partical, view_pos + new Vector3(0,0.3f), Quaternion.identity, item =>
                        {
                            item.Play("小丑爆炸");
                            item.transform.localScale = new Vector3(0.8f, 0.8f);
                        }, o => { global.sorting_set(o, "layer_partical", 2); });
                        global.instance_create<UnitScript>(xiaochou_part, view_pos + new Vector3(0, 0.3f), Quaternion.identity, null, o => { global.sorting_set(o, "layer_partical", 1); });
                        Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 2 && !c.is_delete_this && !is_delete_this);
                        Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 2);
                        collision_script.scr_collision_area_justify(transform.position, new Vector3(global.grass_dx, global.grass_dy) * 1.5f, _buffer, layer_mask, funcp, funcz, "",gameObject,
                            c => c.kill = true, c => p_and_z_script.scr_hurt_calculate(boom_atk, c,this, 0,1));
                        Destroy(gameObject);
                    }
                }
                break;
        }
    }
}
using Spine;
using Spine.Unity;
using Spine.Unity.Examples;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_tiaotiao : zombie_normal
{
    [Header("预制体引用")]
    [SerializeField] private Sprite spr_ZombiePogoHead;
    [SerializeField] private Sprite spr_Zombie_paper_glasses;
    [SerializeField] private Sprite spr_Zombie_pogo_outerarm_lower;
    [SerializeField] private Sprite[] spr_ZombiePogo;
    [SerializeField] private AudioClip[] phy_throw_sound;
    [SerializeField] private AudioClip[] phy_down_sound;
    [SerializeField] private AudioClip jump_sound;
    [SerializeField] private AudioClip jump_hit_sound;
    [SerializeField] private AudioClip unjump_sound;

    private Spine.AnimationState spineAnimationState;
    private Spine.Skeleton skeleton;
    private Renderer _renderer;
    
    private MaterialPropertyBlock _propBlock;
    
    SkeletonAnimation skeletonAnimation2;

    private string ani_pogo;
    private string ani_fight;
    private string ani_walk;
    private string ani_death;
    private float[] anim_speed;

    public int ani_action;

    [Header("伤害")]
    public float atk = 50;

    [Header("跳初速度")]
    public float jump_speed = 3f;
    [Header("跳加速度")]
    public float jump_a = 6f;
    [Header("跳跃时的eat_data")]
    public Vector2 jump_data = new Vector2(0,0.8f);
    private float sprint_speed;
    [Header("跳前速度")]
    public float jump_move = 0.3f;
    [Header("撞击伤害")]
    public float pong_atk = 300f;

    private int is_sprint = 0;
    private bool is_move = true;
    //行走停数据
    private float[] walk_time_slot;
    private float[] walk_dis_slot;

    private gongyuan_parent[] uncan_jump = new gongyuan_parent[2];
    private Vector3Int pogo_pos = new Vector3Int(int.MaxValue,0);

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
        
        walk_time_slot = new float[] { 0f, 12f, 16f, 20f, 24f ,32f,40f,46f};
        walk_dis_slot = new float[] { 9.9f,-7.1f,  -10.5f, -11f, -11f,  -29.9f ,-39.4f,-40f};

        ani_pogo = "anim_pogo";
        ani_walk = "anim_walk";
        ani_fight = "anim_eat";
        ani_death = "anim_death";
        //                                 idle,pogo,walk,eat,death
        anim_speed = new float[] { UnityEngine.Random.Range(0.45f, 0.55f), 0.5f,UnityEngine.Random.Range(0.45f, 0.55f), 1.1f, 0.7f };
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

        // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
        //动画变量
        ani_action = 1;
        animation_script.animation_play(spineAnimationState, 0, ani_pogo, true, anim_speed[ani_action]);
        main_change_pos_speed[0][3] = jump_speed;

        ciligu_fangju = new ciligu_fangju_set[1];
        ciligu_fangju[0] = new ciligu_fangju_set
        {
            fangju_sprite = ciligu_sprite[0],
            bone_name = "Zombie_pogo_stick",
            fangju_offset = new Vector3(0,-0.3f)
        };

        no_butter= true;
        no_ice= true;

        eat_plant = null;
        eventeatData = skeletonAnimation.Skeleton.Data.FindEvent(eventeatName);
        eventshootData = skeletonAnimation.Skeleton.Data.FindEvent(eventshootName);
        skeletonAnimation.AnimationState.Event += HandleAnimationStateEvent;

        is_use_ladder = false;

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
                Spine.Bone butter_bone = skeleton.FindSlot("Zombie_pogo_head").Bone;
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
                    case 1:
                        main_reset_rank[0][3] = 2;
                        if (main_change_pos_speed[0][3] < -jump_speed)
                        {
                            GameWorld.Instance.sound_play(jump_sound);
                            Play();
                            eat_plant = scr_pogo_justify(transform.position, jump_data);
                            if (eat_plant)
                            {
                                if (is_sprint < 2)
                                    is_sprint += 1;
                                else
                                {
                                    is_sprint = 1;
                                }
                                if (is_sprint == 2)
                                {
                                    if (eat_plant is plantparent p)
                                    {
                                        pogo_pos = p.temp_grasspos;
                                        sprint_speed = (Mathf.Abs(transform.position.x - p.transform.position.x) + p.poge_jump_width * p.transform.localScale.x) * jump_a / (jump_speed * 1.9f);
                                    }
                                    else
                                        sprint_speed = global.grass_dx * jump_a / (jump_speed * 2);
                                }
                            }
                            else
                                is_sprint = 1;
                            main_change_pos_speed[0][3] = jump_speed;
                            main_pos[0][3] = main_org_pos[0][3];
                        }
                        if (main_change_pos_speed[0][3] < 0 && !eat_plant && is_sprint != 2)
                            is_sprint = 0;
                        main_pos[0][3] += new Vector3(0, main_change_pos_speed[0][3]) * Time.deltaTime;
                        main_change_pos_speed[0][3] -= jump_a * Time.deltaTime;

                        if (hat_rank == 3)
                        {
                            ani_action = 2;
                            animation_script.animation_play(spineAnimationState, 0, ani_walk, true, anim_speed[ani_action]);
                            main_reset_rank[0][3] = 0;
                            main_change_pos_speed[0][3] = global.grass_dy;
                        }
                        break;
                    case 2:
                    case 3:
                        if(main_pos[0][3] == main_end_pos[0][3])
                        {
                            is_move = true;
                            is_use_ladder = true;
                            no_butter = false;
                            no_ice = false;
                            eat_plant = scr_justify_zombie_eat(transform.position, eat_data);
                            if (phy_hp > head_throw_hp)
                            {
                                switch (ani_action)
                                {
                                    case 2:
                                        if (eat_plant)
                                        {
                                            ani_action = 3;
                                            animation_script.animation_play(spineAnimationState, 0, ani_fight, true, anim_speed[ani_action]);
                                        }
                                        break;
                                    case 3:
                                        if (!eat_plant)
                                        {
                                            ani_action = 2;
                                            animation_script.animation_play(spineAnimationState, 0, ani_walk, true, anim_speed[ani_action]);
                                        }
                                        else
                                        {
                                            p_and_z_script.scr_hurt_calculate_zombie_atk(atk * now_speed * Time.deltaTime, eat_plant, this);
                                        }
                                        break;
                                }
                            }
                        }
                        break;
                }

                //移动
                if (ani_action == 1)
                {
                    normal_hsp = jump_move * currentEntry.TimeScale * transform.localScale.x;
                    if (is_sprint == 2)
                    {
                        if (main_change_pos_speed[0][3] < jump_speed * 0.9f)
                            transform.position -= new Vector3(sprint_speed, 0) * Time.deltaTime * now_speed * main.localScale.x;
                        if (eat_plant != null && main_change_pos_speed[0][3] <= 0)
                        { 
                            Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu && c.is_high && (c.layer_num == layer_num || c.layer_num == eat_plant.layer_num));
                            Func<zombieparent, bool> funcz = _ => false;
                            uncan_jump = collision_script.scr_collision_line_justify(eat_plant.self_transform.position, transform.position, false, _buffer, layer_mask, funcp, funcz, -2, gameObject);

                            if (uncan_jump[0])
                            {
                                if (uncan_jump[0] is plantparent p)
                                {
                                    if (p.is_high)
                                    {
                                        GameWorld.Instance.sound_play(unjump_sound);
                                        hat_hp = 0;
                                        is_move = false;
                                    }
                                }
                            }
                        }
                    }
                    else if (!eat_plant)
                        transform.position -= new Vector3(normal_hsp, 0) * Time.deltaTime * main.localScale.x * now_speed;
                }
                else if (ani_action == 2 && is_move)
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

                            transform.position += (max_dis - min_dis) / ((max_frame - min_frame) / global.FPS) * the_speed * (is_gameover_walk ? Time.unscaledDeltaTime : Time.deltaTime);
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
            if (hat_rank != 3)
            {
                if (hat_hp > hat_allhp)
                    hat_hp = hat_allhp;

                if (hat_hp > hat_hp1 && hat_rank != 0)
                {
                    hat_rank = 0;
                    ciligu_fangju[0].fangju_sprite = ciligu_sprite[0];
                    animation_script.scr_change_ani_pic(skeletonAnimation, 1, "Zombie_pogo_stick", "Zombie_pogo_stick", 0,0);
                    animation_script.scr_change_ani_pic(skeletonAnimation, 1, "Zombie_pogo_stick2", "Zombie_pogo_stick2", 0, 0);
                }

                if (hat_hp <= hat_hp1 && hat_hp > hat_hp2 && hat_rank != 1)
                {
                    hat_rank = 1;
                    ciligu_fangju[0].fangju_sprite = ciligu_sprite[1];
                    animation_script.scr_change_ani_pic(skeletonAnimation, 1, "Zombie_pogo_stick", "Zombie_pogo_stickdamage1", 0, 0);
                    animation_script.scr_change_ani_pic(skeletonAnimation, 1, "Zombie_pogo_stick2", "Zombie_pogo_stick2damage1", 0, 0);
                }

                if (hat_hp <= hat_hp2 && hat_rank != 2)
                {
                    hat_rank = 2;
                    ciligu_fangju[0].fangju_sprite = ciligu_sprite[2];
                    animation_script.scr_change_ani_pic(skeletonAnimation, 1, "Zombie_pogo_stick", "Zombie_pogo_stickdamage2", 0, 0);
                    animation_script.scr_change_ani_pic(skeletonAnimation, 1, "Zombie_pogo_stick2", "Zombie_pogo_stick2damage2", 0, 0);
                }

                if (hat_hp <= 0 || ciligu_fangju[0].is_null == 1)
                {
                    if (ciligu_fangju[0].is_null != 1)
                    {
                        Spine.Bone bone = skeleton.FindSlot("Zombie_pogo_stick").Bone;
                        Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
                        var num = 2;
                        if (!is_move)
                            num = hat_rank;
                        scr_stuff_throw(this, wpos - new Vector3(0,0.3f * transform.localScale.y), Quaternion.identity, layer_id, zhanwei_nowid + 1, spr_ZombiePogo[num], Vector3.Scale(new Vector3(0.8f, 0.8f, 1f), transform.localScale), 2,false);
                        ciligu_fangju[0].is_null = 1;
                    }
                    hat_rank = 3;
                }
            }
            else
                hat_hp = 0;

            if (phy_hp <= hand_throw_hp && !hand_is_throw)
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
                    if (hat_rank != 3)
                    {
                        Spine.Bone bone = skeleton.FindSlot("Zombie_pogo_stick").Bone;
                        Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
                        scr_stuff_throw(this, wpos - new Vector3(0, 0.3f * transform.localScale.y), Quaternion.identity, layer_id, zhanwei_nowid + 1, spr_ZombiePogo[hat_rank - 1], Vector3.Scale(new Vector3(0.8f, 0.8f, 1f), transform.localScale), 2,false);
                        hat_rank = 3;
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
                    ani_action = 4;
                    currentEntry.TimeScale = anim_speed[ani_action] * now_speed;
                    animation_script.animation_play(spineAnimationState,0,ani_death, false, anim_speed[ani_action]);
                    is_die = true;
                    main_reset_rank[0][3] = 0;
                    main_change_pos_speed[0][3] = global.grass_dy;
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
        skinSwapper.SetPartState("Zombie_pogo_outerarm_upper", 1);

        skeleton.FindSlot("Zombie_pogo_outerarm_lower").A = 0;

        skeleton.FindSlot("Zombie_outerarm_hand").A = 0;

        if (!hand_is_throw)
        {
            GameWorld.Instance.sound_play(phy_throw_sound[UnityEngine.Random.Range(0, phy_throw_sound.Length)]);
            Spine.Bone bone = skeleton.FindBone("Zombie_pogo_outerarm_lowerthrow");
            Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
            var bone_ag = bone.WorldRotationY - 90;
            scr_stuff_throw(this, wpos, Quaternion.Euler(new Vector3(0, 0, bone_ag)), layer_id, zhanwei_nowid + 1, spr_Zombie_pogo_outerarm_lower, Vector3.Scale(new Vector3(0.8f, 0.8f, 1f),transform.localScale), 1);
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
                Spine.Bone rootBone = skeleton.FindBone("Zombie_pogo_allhead");

                if (rootBone == null)
                {
                    Debug.LogWarning($"未找到骨骼: Zombie_pogo_allhead");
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

            skeleton.FindSlot("Zombie_pogo_hair").Attachment = null;
            skeleton.FindSlot("Zombie_pogo_head").Attachment = null;
            skeleton.FindSlot("Zombie_pogo_jaw").Attachment = null;
            skeleton.FindSlot("Zombie_paper_glasses").A = 0;

            Spine.Bone bone = skeleton.FindSlot("Zombie_pogo_head").Bone;
            Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
            var bone_ag = bone.WorldRotationY - 90f;

            Spine.Bone bone2 = skeleton.FindSlot("Zombie_paper_glasses").Bone;
            Vector3 wpos2 = skeletonAnimation.transform.TransformPoint(new Vector3(bone2.WorldX, bone2.WorldY));
            var bone_ag2 = bone2.WorldRotationY - 90f;
            scr_stuff_throw(this, wpos, Quaternion.Euler(new Vector3(0, 0, bone_ag)), layer_id, zhanwei_nowid + 1, spr_ZombiePogoHead, Vector3.Scale(new Vector3(0.8f, 0.8f, 1f), transform.localScale), 0);
            scr_stuff_throw(this, wpos2, Quaternion.Euler(new Vector3(0, 0, bone_ag2)), layer_id, zhanwei_nowid + 1, spr_Zombie_paper_glasses, Vector3.Scale(new Vector3(0.8f, 0.8f, 1f), transform.localScale), 0);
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
            p_and_z_script.scr_hurt_calculate_zombie_hit(atk * Time.deltaTime, eat_plant, this);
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

    protected gongyuan_parent scr_pogo_justify(Vector3 pos, Vector2 eat_data)
    {
        if (global.boss_ignore_plant > 0 || change_line_y != transform.position.y)
            return null;

        Func<plantparent, bool> funcp;
        Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0);

        var _pogo_pos = pogo_pos;
        var sign = (int)Mathf.Sign(main.localScale.x);
        if (!is_use_ladder)
            funcp = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 1 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu && c.temp_grasspos.x * sign < _pogo_pos.x * sign);
        else
            funcp = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 1 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu && c.ladder_list.Count == 0 && c.temp_grasspos.x * sign < _pogo_pos.x * sign);
        var a = collision_script.scr_collision_line_justify(pos + new Vector3(eat_data.x, 0) * transform.localScale.x * sign, pos - new Vector3(eat_data.y, 0) * transform.localScale.x * sign, false, _buffer, layer_mask, funcp, funcz,sign, gameObject, null, null, null, null, false)[0];
        return a;
    }
    private void Play()
    {
        Func<plantparent, bool> funcp = c => false;
        Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0);
        var a = collision_script.scr_collision_line_justify(transform.position - new Vector3(global.grass_dx * 0.5f, 0), transform.position + new Vector3(global.grass_dx * 0.5f, 0), false, _buffer, layer_mask, funcp, funcz, -2, gameObject,null, 
            c => p_and_z_script.scr_hurt_calculate(pong_atk, c,this, 0, 0, 2),null,null,false)[0];
        if (a)
        {
            GameWorld.Instance.sound_play(jump_hit_sound);
        }
    }
}
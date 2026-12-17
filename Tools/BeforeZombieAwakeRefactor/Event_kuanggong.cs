using Spine;
using Spine.Unity;
using Spine.Unity.Examples;
using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using Unity.Entities.UniversalDelegates;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using UnityEngine.XR;

public class Event_kuanggong : zombie_normal
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_dirt;
    [SerializeField] private Sprite spr_ZombieDiggerArm;
    [SerializeField] private Sprite spr_ZombieDiggerHead;
    [SerializeField] private Sprite spr_Zombie_digger_hardhat3;
    [SerializeField] private GameObject obj_wenhao;
    [SerializeField] private AudioClip[] phy_throw_sound;
    [SerializeField] private AudioClip[] phy_down_sound;
    [SerializeField] private AudioClip[] chutu_sound;

    private Spine.AnimationState spineAnimationState;
    private Spine.Skeleton skeleton;
    private Renderer _renderer;
    
    private MaterialPropertyBlock _propBlock;

    SkeletonAnimation skeletonAnimation2;

    private string ani_dig;
    private string ani_zhuan;
    private string ani_landing;
    private string ani_dizzy;
    private string ani_fight;
    private string ani_walk;
    private string ani_death;
    private float[] anim_speed;

    private int ani_action;

    [Header("伤害")]
    public float atk = 50;

    private float chutu_dx;
    [Header("挖地速度")]
    public float dig_speed = 6f;
    [Header("越起高度")]
    public float dig_high = 0.1f;
    private Vector3 temp_main_pos;
    [Header("眩晕时间")]
    public float dizzy_time = 1f;
    [Header("没稿子暂停时间")]
    public float dig_stop_time = 1f;
    [Header("出土升起时间")]
    public float dirt_up_time = 1f;
    private float temp_time;
    private GameObject part;
    private float dig_stop_speed = 1;
    private int dig_stop_rank;
    [HideInInspector] public bool kuanggong_sound = true;

    //行走停数据
    private float[] walk_time_slot;
    private float[] walk_dis_slot;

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
        part = main.Find("obj_zombie_digger").gameObject;
        
        walk_time_slot = new float[] { 0f, 4f, 8f, 10f, 12f ,16f,20f,24f,28f,30f,32f,36f};
        walk_dis_slot = new float[] { 59.9f,53f,  41.4f,  38.4f,  35.3f,  25f ,12.7f,5f,0.7f,-2.5f,-6.1f,-12.6f};

        ani_dig = "anim_dig";
        ani_zhuan = "anim_drill";
        ani_landing = "anim_landing";
        ani_dizzy = "anim_dizzy";
        ani_walk = "anim_walk";
        ani_fight = "anim_eat";
        ani_death = "anim_death";

        //                  dig,zhuan,landing,dizzy,walk,fight,death
        anim_speed = new float[] {0.5f, 0.75f ,1.5f,0.5f, UnityEngine.Random.Range(0.2f, 0.3f), 0.75f,0.5f};
        unhit_rank = 2;
    }
    protected override void On_Start_Init()
    {
        base.On_Start_Init();

        chutu_dx = grass_script.scr_grass(0.6f, 0,false).x;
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
        animation_script.animation_play(spineAnimationState,0, ani_dig, true, anim_speed[0]);

        //动画变量
        ani_action = 0;

        ciligu_fangju = new ciligu_fangju_set[1];
        ciligu_fangju[0] = new ciligu_fangju_set
        {
            fangju_sprite = ciligu_sprite[0],
            bone_name = "Zombie_digger_pickaxe"
        };

        is_noshadow = true;

        eat_plant = null;
        eventeatData = skeletonAnimation.Skeleton.Data.FindEvent(eventeatName);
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
                    item.transform.localScale = main_child.lossyScale * 0.5f;
                    item.zhanwei_select = zhanwei_select;
                    item.zhanwei_id = zhanwei_id;
                    item.anim_name = die_sprite_rank == 1 ? "矿工2" : "矿工";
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
                Spine.Bone butter_bone = skeleton.FindSlot("Zombie_digger_head").Bone;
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
            currentEntry.TimeScale = anim_speed[ani_action] * now_speed * dig_stop_speed;
            if (hete_Entry != null)
                hete_Entry.TimeScale = now_speed * hete_data.动画速度;

            color_calculate();

            if (now_speed > 0)
            {
                switch (ani_action)
                {
                    case 0:
                        if (ciligu_fangju[0].is_null == 1)
                        {
                            if (dig_stop_rank == 0)
                            {
                                die_sprite_rank = 1;
                                skeleton.FindSlot("Zombie_digger_pickaxe").A = 0;
                                skeleton.FindSlot("Zombie_digger_pickaxe_dig").A = 0;
                                skeleton.FindSlot("Zombie_digger_dirt").A = 0;

                                dig_stop_speed = 0;
                                dig_stop_rank = 1;
                                if (part != null)
                                    Destroy(part);
                                kuanggong_sound = false;
                                global.instance_create<UnitScript>(obj_wenhao, main.position + new Vector3(0f, 0.2f, 0), Quaternion.identity, null, o => { global.sorting_set(o, layer_id, zhanwei_id); });
                            }
                            dig_stop_time -= Time.deltaTime;
                            if(dig_stop_time < 0)
                            {
                                GameWorld.Instance.sound_play(chutu_sound[0]);
                                ani_action = 1;
                                animation_script.animation_play(spineAnimationState, 0, ani_zhuan, false, 0);
                                main_end_pos[0][3] = new Vector3(0, dig_high);
                                main_pos[0][3] = new Vector3(0, -main_dirt_depth, 0);
                                main_change_pos_speed[0][3] = -dirt_up_time;
                                is_noshadow = false;
                                main_calculate = 0;
                                global.instance_create<UnitScript>(obj_dirt, view_pos - new Vector3(0,0.2f), Quaternion.identity, null, o => { global.sorting_set(o, layer_id, zhanwei_id); });
                                main_localposition_set();
                            }
                        }
                        else
                        {
                            normal_hsp = dig_speed * currentEntry.TimeScale * main.localScale.x;
                            transform.position -= new Vector3(normal_hsp, 0) * Time.deltaTime;
                            bool chutu = transform.position.x <= chutu_dx;
                            if (is_plant)
                                chutu = transform.position.x >= global.grass_startx + global.grass_dx * 9;
                            if (chutu)
                            {
                                GameWorld.Instance.sound_play(chutu_sound[0]);
                                GameWorld.Instance.sound_play(chutu_sound[1]);
                                ani_action = 1;
                                animation_script.animation_play(spineAnimationState, 0, ani_zhuan, false, anim_speed[ani_action]);
                                main_end_pos[0][3] = new Vector3(0, dig_high);
                                main_pos[0][3] = new Vector3(0, -main_dirt_depth, 0);
                                main_change_pos_speed[0][3] = -dirt_up_time;
                                is_noshadow = false;
                                main_pos[1][0] = new Vector3(-1, 1, 1);
                                main_calculate = 0;
                                if (part != null)
                                    Destroy(part);
                                kuanggong_sound = false;
                                global.instance_create<UnitScript>(obj_dirt, view_pos - new Vector3(0, 0.2f), Quaternion.identity, null, o => { global.sorting_set(o, layer_id, zhanwei_id); });
                                main_localposition_set();
                            }
                        }
                        break;
                    case 1:
                        if (dig_stop_rank == 1)
                        {
                            dirt_up_time -= Time.deltaTime;
                            if(dirt_up_time <= -0.1f)
                            {
                                ani_action = 2;
                                dig_stop_rank = 2;
                                dig_stop_speed = 1;
                                animation_script.animation_play(spineAnimationState, 0, ani_landing, false, anim_speed[ani_action]);
                                main_end_pos[0][3] = main_org_pos[0][3];
                                main_change_pos_speed[0][3] = -0.25f;
                                main_calculate = 1;
                            }
                        }
                        else if (currentEntry.IsComplete)
                        {
                            ani_action = 2;
                            animation_script.animation_play(spineAnimationState, 0, ani_landing, false, anim_speed[ani_action]);
                            main_end_pos[0][3] = main_org_pos[0][3];
                            main_change_pos_speed[0][3] = -0.25f;
                            main_calculate = 1;
                        }
                        break;
                    case 2:
                        if (currentEntry.IsComplete)
                        {
                            unhit_rank = 0;
                            if (dig_stop_rank == 2)
                            {
                                dig_stop_rank = 3;
                                ani_action = 4;
                                animation_script.animation_play(spineAnimationState, 0, ani_walk, true, anim_speed[ani_action]);
                            }
                            else
                            {
                                ani_action = 3;
                                animation_script.animation_play(spineAnimationState, 0, ani_dizzy, true, anim_speed[ani_action]);
                                temp_time = dizzy_time;
                            }
                        }
                        break;
                    case 3:
                        temp_time -= Time.deltaTime;
                        if (temp_time <= 0)
                        {
                            ani_action = 4;
                            animation_script.animation_play(spineAnimationState, 0, ani_walk, true, anim_speed[ani_action]);
                        }
                        break;
                    case 4:
                    case 5:
                        //是否在啃植物
                        eat_plant = scr_justify_zombie_eat(transform.position,eat_data);
                        if (phy_hp > head_throw_hp)
                        {
                            switch (ani_action)
                            {
                                case 4:
                                    if (eat_plant)
                                    {
                                        ani_action = 5;
                                        animation_script.animation_play(spineAnimationState, 0, ani_fight, true, anim_speed[ani_action]);
                                    }
                                    break;
                                case 5:
                                    if (!eat_plant)
                                    {
                                        ani_action = 4;
                                        animation_script.animation_play(spineAnimationState, 0, ani_walk, true, anim_speed[ani_action]);
                                    }
                                    else
                                    {
                                        p_and_z_script.scr_hurt_calculate_zombie_atk(atk * now_speed * Time.deltaTime, eat_plant, this);
                                    }
                                    break;
                            }
                        }
                        break;

                }

                //行走停
                if (ani_action == 4)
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

            if (ciligu_fangju[0].is_null == 1 && ani_action != 0)
            {
                die_sprite_rank = 1;
                skeleton.FindSlot("Zombie_digger_pickaxe").A = 0;
                skeleton.FindSlot("Zombie_digger_pickaxe_dig").A = 0;
                skeleton.FindSlot("Zombie_digger_dirt").A = 0;
            }

            //血量展示僵尸形态
            if (hat_rank != 3)
            {
                if (hat_hp > hat_allhp)
                    hat_hp = hat_allhp;

                if (hat_hp > hat_hp1 && hat_rank != 0)
                {
                    hat_rank = 0;
                    animation_script.scr_change_ani_pic(skeletonAnimation, 1, "Zombie_digger_hardhat", "Zombie_digger_hardhat", 0,0);
                }

                if (hat_hp <= hat_hp1 && hat_hp > hat_hp2 && hat_rank != 1)
                {
                    hat_rank = 1;
                    animation_script.scr_change_ani_pic(skeletonAnimation, 1, "Zombie_digger_hardhat", "Zombie_digger_hardhat2", 0, 0);
                }

                if (hat_hp <= hat_hp2 && hat_rank != 2)
                {
                    hat_rank = 2;
                    animation_script.scr_change_ani_pic(skeletonAnimation, 1, "Zombie_digger_hardhat", "Zombie_digger_hardhat3", 0, 0);
                }

                if (hat_hp <= 0)
                {
                    hat_rank = 3;
                    Spine.Bone bone = skeleton.FindSlot("Zombie_digger_hardhat").Bone;
                    Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
                    scr_stuff_throw(this, wpos, Quaternion.identity, layer_id, zhanwei_nowid + 1, spr_Zombie_digger_hardhat3, Vector3.Scale(new Vector3(0.8f, 0.8f, 1f), transform.localScale), 2,false);
                    skeleton.FindSlot("Zombie_digger_hardhat").A = 0;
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
                throw_head();
                no_butter = true;
            }

            if (head_is_throw)
                phy_hp -= 20 * Time.deltaTime;

            if (phy_hp <= 0)
            {
                if(boxcollider != null)
                {
                    if (hat_rank != 3)
                    {
                        hat_rank = 3;
                        Spine.Bone bone = skeleton.FindSlot("Zombie_digger_hardhat2").Bone;
                        Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
                        scr_stuff_throw(this, wpos, Quaternion.identity, layer_id, zhanwei_nowid + 1, spr_Zombie_digger_hardhat3, Vector3.Scale(new Vector3(0.8f, 0.8f, 1f), transform.localScale), 2,false);
                        skeleton.FindSlot("Zombie_digger_hardhat").A = 0;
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
                    currentEntry.TimeScale = anim_speed[6] * now_speed;
                    ani_action = 6;
                    animation_script.animation_play(spineAnimationState,0,ani_death, false, anim_speed[ani_action]);
                    if (part != null)
                        Destroy(part);
                    kuanggong_sound = false;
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
        skinSwapper.SetPartState("Zombie_digger_outerarm_upper", 1);

        skeleton.FindSlot("Zombie_digger_outerarm_lower").A = 0;

        skeleton.FindSlot("Zombie_digger_outerarm_hand").A = 0;

        if (!hand_is_throw)
        {
            GameWorld.Instance.sound_play(phy_throw_sound[UnityEngine.Random.Range(0, phy_throw_sound.Length)]);
            Spine.Bone bone = skeleton.FindBone("Zombie_digger_outerarm_lowerthrow");
            Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
            var bone_ag = bone.WorldRotationY - 90;
            scr_stuff_throw(this, wpos, Quaternion.Euler(new Vector3(0, 0, bone_ag)), layer_id, zhanwei_nowid + 1, spr_ZombieDiggerArm, Vector3.Scale(new Vector3(0.8f, 0.8f, 1f),transform.localScale), 1);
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
                Spine.Bone rootBone = skeleton.FindBone("Zombie_allhead");

                if (rootBone == null)
                {
                    Debug.LogWarning($"未找到骨骼: Zombie_allhead");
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

            skeleton.FindSlot("Zombie_digger_head").A = 0;
            skeleton.FindSlot("Zombie_digger_jaw").A = 0;

            Spine.Bone bone = skeleton.FindSlot("Zombie_digger_head").Bone;
            Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
            var bone_ag = bone.WorldRotationY - 90f;
            scr_stuff_throw(this, wpos, Quaternion.Euler(new Vector3(0, 0, bone_ag)), layer_id, zhanwei_nowid + 1, spr_ZombieDiggerHead, Vector3.Scale(new Vector3(0.8f, 0.8f, 1f), transform.localScale), 0);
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

        bool eventMatch2 = (eventshootData == e.Data);
        if (eventMatch2 && hete_parent != null && hete_data.is_fight)
        {
            hete_parent.is_fight = true;
        }
    }

    protected override float main_change_pos_calculate(float t, int num, int j, int i )
    {
        if (j == 0 && i == 0)
        {
            switch (num)
            {
                case 0:
                    return 2 * t - t * t;
                case 1:
                    return t * t;
                default:
                    return t;
            }
        }
        else
            return t;
    }
}
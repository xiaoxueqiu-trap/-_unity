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

public class Event_wuwang : zombie_normal
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_dirt_zombiemake;
    [SerializeField] private GameObject obj_wuwanglight;
    [SerializeField] private Sprite spr_ZombieDancerHead;
    [SerializeField] private Sprite spr_Zombie_Jackson_outerarm_hand;
    [SerializeField] private AudioClip[] phy_throw_sound;
    [SerializeField] private AudioClip[] phy_down_sound;

    private Spine.AnimationState spineAnimationState;
    private Spine.Skeleton skeleton;
    private Renderer _renderer;
    
    private MaterialPropertyBlock _propBlock;

    SkeletonAnimation skeletonAnimation2;

    private string ani_moonwalk;
    private string ani_walk;
    private string ani_fight;
    private string ani_death;
    private string ani_armraise;
    private string ani_point;
    private float[] anim_speed;

    private int ani_action;

    [Header("伤害")]
    public float atk = 50;
    
    private GameObject _light = null;
    private bool is_point = true;
    [Header("太空步移动时间")]
    public float moon_walk_time = 4f;
    [Header("土与召唤间隔")]
    public float dirt_time = 0.5f;
    [Header("举手时间")]
    public float point_alltime = 2f;
    private float wuwang_temp_time = 0f;
    [Header("举手间隔")]
    public float arm_raise_alltime = 2f;
    [Header("跳舞时间")]
    public float arm_raise_now_alltime = 2f;
    [Header("召唤僵尸类型")]
    public Zombie_data zombie_data;

    public GameObject[] banwu = new GameObject[4] { null, null, null, null };
    //行走停数据
    private float[][] walk_time_slot;
    private float[][] walk_dis_slot;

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
        
        walk_time_slot = new float[2][];
        walk_time_slot[0] = new float[] { 0f, 2f ,5f,8f,11f,14f,16f,17f,20f,23f,26f};
        walk_time_slot[1] = new float[] { 0f, 4f, 10f, 14f};
        walk_dis_slot = new float[2][];
        walk_dis_slot[0] = new float[] { -9.9f, -9.9f ,-20.2f,-26.5f,-30.9f,-51.2f,-51.2f,-53.9f,-63f,-72.5f,-89.9f};
        walk_dis_slot[1] = new float[] { 9.9f, 0.2f, 0.2f, -16.3f};

        ani_moonwalk = "anim_moonwalk";
        ani_point = "anim_point";
        ani_walk = "anim_walk";
        ani_armraise = "anim_armraise";
        ani_fight = "anim_eat";
        ani_death = "anim_death";
        //moonwalk,point,walk,aemraise,eat,death
        anim_speed = new float[] { 0.8f, 0.75f, 0.5f,0.5f,1f,0.8f };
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
        animation_script.animation_play(spineAnimationState,0, ani_moonwalk, true, anim_speed[0]);
        skeleton.ScaleX = -1;

        //动画变量
        ani_action = 0;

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
                Spine.Bone butter_bone = skeleton.FindSlot("Zombie_jackson_head").Bone;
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
            eat_plant = scr_justify_zombie_eat(transform.position,eat_data);

            currentEntry.TimeScale = anim_speed[ani_action] * now_speed;
            if (hete_Entry != null)
                hete_Entry.TimeScale = now_speed * hete_data.动画速度;

            color_calculate();

            if (now_speed > 0)
            {
                switch (ani_action)
                {
                    case 0:
                        moon_walk_time -= Time.deltaTime;
                        if (moon_walk_time <= 0 || eat_plant != null)
                        {
                            ani_action = 1;
                            animation_script.animation_play(spineAnimationState, 0, ani_point, false, anim_speed[ani_action]);
                            wuwang_temp_time = point_alltime;
                            skeleton.ScaleX = 1;
                        }
                        break;
                    case 1:
                        if (currentEntry.IsComplete && is_point)
                        {
                            is_point = false;
                            if (_light == null)
                            {
                                _light = global.instance_create<UnitScript>(obj_wuwanglight, transform.position, Quaternion.identity, null, o => o.transform.SetParent(transform)).return_obj;
                                _light.GetComponent<Event_wuwang_light>().event_wuwang = this;
                            }

                            Vector3Int[] pos = new Vector3Int[] { new Vector3Int(0, 1), new Vector3Int(0, -1), new Vector3Int(1, 0), new Vector3Int(-1, 0) };
                            var miny = 1;
                            var maxy = global.本关行数;
                            for (int i = 0; i < pos.Length; i++)
                            {
                                var posnow = grass_script.scr_grass_reversal(transform.position.x, transform.position.y,false) + pos[i];
                                if (posnow.y >= miny && posnow.y <= maxy && banwu[i] == null)
                                {
                                    global.instance_create<Event_dirt_zombiemake>(obj_dirt_zombiemake, transform.position + Vector3.Scale(pos[i],new Vector3(1.5f * global.grass_dx,-global.grass_dy)), Quaternion.identity, item =>
                                    {
                                        item.dirt_time = dirt_time;
                                        item.zombie_data = zombie_data;
                                        item.number = i;
                                        item.wuwang = this;
                                        item.is_plant = is_plant;
                                        item.is_imitate = imitate;
                                    });
                                }
                            }
                        }
                        wuwang_temp_time -= Time.deltaTime * now_speed;
                        if (wuwang_temp_time <= 0)
                        {
                            ani_action = 2;
                            animation_script.animation_play(spineAnimationState, 0, ani_walk, true, anim_speed[ani_action]);
                            wuwang_temp_time = arm_raise_alltime - 1f;
                            is_point = true;
                        }
                        break;
                    case 2:
                        wuwang_temp_time -= Time.deltaTime * now_speed;
                        if (wuwang_temp_time <= 0)
                        {
                            scr_dance(0);
                            Vector3Int[] pos = new Vector3Int[] { new Vector3Int(0, 1), new Vector3Int(0, -1), new Vector3Int(1, 0), new Vector3Int(-1, 0) };
                            var miny = 1;
                            var maxy = global.本关行数;
                            for (int i = 0; i < pos.Length; i++)
                            {
                                var posnow = grass_script.scr_grass_reversal(transform.position.x, transform.position.y,false) + pos[i];
                                if (posnow.y >= miny && posnow.y <= maxy && banwu[i] == null)
                                {
                                    ani_action = 1;
                                    animation_script.animation_play(spineAnimationState, 0, ani_point, false, anim_speed[ani_action]);
                                    wuwang_temp_time = point_alltime;
                                    skeleton.ScaleX = 1;
                                    break;
                                }
                            }
                            if (ani_action != 1)
                            {
                                ani_action = 3;
                                animation_script.animation_play(spineAnimationState, 0, ani_armraise, true, anim_speed[ani_action]);
                                wuwang_temp_time = arm_raise_now_alltime;
                                skeleton.ScaleX = -1;
                            }
                        }
                        break;
                    case 3:
                        wuwang_temp_time -= Time.deltaTime * now_speed;
                        if (currentEntry.IsComplete)
                        {
                            currentEntry.TrackTime = 0;
                            skeleton.ScaleX *= -1;
                        }
                        if (wuwang_temp_time <= 0)
                        {
                            ani_action = 2;
                            animation_script.animation_play(spineAnimationState, 0, ani_walk, true, anim_speed[ani_action]);
                            wuwang_temp_time = arm_raise_alltime;
                            skeleton.ScaleX = 1;
                            scr_dance(1);
                        }
                        break;
                }
                //是否在啃植物
                eat_plant = scr_justify_zombie_eat(transform.position,eat_data);
                if (phy_hp > head_throw_hp)
                {
                    switch (ani_action)
                    {
                        case 2:
                        case 3:
                            if (eat_plant)
                            {
                                ani_action = 4;
                                animation_script.animation_play(spineAnimationState, 0, ani_fight, true, anim_speed[ani_action]);
                                skeleton.ScaleX = 1;
                            }
                            break;
                        case 4:
                            if (!eat_plant)
                            {
                                ani_action = 2;
                                animation_script.animation_play(spineAnimationState, 0, ani_walk, true, anim_speed[ani_action]);
                                wuwang_temp_time = arm_raise_alltime;
                            }
                            else
                            {
                                p_and_z_script.scr_hurt_calculate_zombie_atk(atk * now_speed * Time.deltaTime, eat_plant, this);
                            }
                            break;
                    }
                }

                //行走停
                if (ani_action == 0 || ani_action == 2)
                {
                    float the_speed = currentEntry.TimeScale * main.localScale.x;
                    int now_anim = 0;
                    switch (ani_action)
                    {
                        case 0:
                            now_anim = 0;
                            normal_hsp = 0.3f * the_speed;
                            break;
                        case 2:
                            now_anim = 1;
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
                throw_head();
                no_butter = true;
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
                    currentEntry.TimeScale = anim_speed[5] * now_speed;
                    ani_action = 5;
                    animation_script.animation_play(spineAnimationState,0,ani_death, false, anim_speed[ani_action]);
                    skeleton.ScaleX = 1;
                    if (_light != null)
                        Destroy(_light.gameObject);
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
        skinSwapper.SetPartState("Zombie_Jackson_outerarm_upper", 1);

        skeleton.FindSlot("Zombie_Jackson_outerarm_hand").A = 0;

        skeleton.FindSlot("Zombie_Jackson_outerarm_lower").A = 0;

        if (!hand_is_throw)
        {
            GameWorld.Instance.sound_play(phy_throw_sound[UnityEngine.Random.Range(0, phy_throw_sound.Length)]);
            Spine.Bone bone = skeleton.FindBone("Zombie_Jackson_outerarm_lowerthrow");
            Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
            var bone_ag = bone.WorldRotationY - 90;
            scr_stuff_throw(this, wpos, Quaternion.Euler(new Vector3(0, 0, bone_ag)), layer_id, zhanwei_nowid + 1, spr_Zombie_Jackson_outerarm_hand, Vector3.Scale(new Vector3(0.8f, 0.8f, 1f),transform.localScale), 1);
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

            skeleton.FindSlot("Zombie_Jackson_hair").Attachment = null;
            skeleton.FindSlot("Zombie_jackson_head").Attachment = null;
            skeleton.FindSlot("Zombie_jaw").Attachment = null;

            Spine.Bone bone = skeleton.FindSlot("Zombie_jackson_head").Bone;
            Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
            var bone_ag = bone.WorldRotationY - 90f;
            scr_stuff_throw(this, wpos, Quaternion.Euler(new Vector3(0, 0, bone_ag)), layer_id, zhanwei_nowid + 1, spr_ZombieDancerHead, Vector3.Scale(new Vector3(0.8f, 0.8f, 1f), transform.localScale), 0);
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
    private void scr_dance(int ani_action)
    {
        for(int i = 0; i < banwu.Length; i++)
        {
            if(banwu[i] != null)
            {
                var component = banwu[i].GetComponent<Event_banwu>();
                if (component != null)
                {
                    if(component.ani_action == ani_action)
                        component.wuwang_temp_time = 0;
                }
            }
        }
    }
}
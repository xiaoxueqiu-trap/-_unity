using Spine;
using Spine.Unity;
using Spine.Unity.Examples;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Burst.CompilerServices;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_tietongtiemen : zombie_normal
{
    [Header("预制体引用")]
    [SerializeField] private Sprite spr_ZombieArm;
    [SerializeField] private Sprite spr_ZombieHead;
    [SerializeField] private Sprite spr_Zombie_bucket3;
    [SerializeField] private Sprite spr_Zombie_screendoor3;
    [SerializeField] private AudioClip[] phy_throw_sound;
    [SerializeField] private AudioClip[] phy_down_sound;

    private Spine.AnimationState spineAnimationState;
    private Spine.Skeleton skeleton;
    private Renderer _renderer;
    private MaterialPropertyBlock _propBlock;

    SkeletonAnimation skeletonAnimation2;

    private string ani_idle;
    private string[] ani_fight;
    private string[] ani_walk;
    private string[] ani_death;
    private string[] ani_la;
    private float[] anim_speed;
    private int anim_is_swim = 0;
    //死亡那一刻是否在水里（死亡动画期间地形状态可能变化，用这个记住）
    private bool die_in_water = false;

    private int ani_action;

    [Header("伤害")]
    public float atk = 100;
    [Header("la时间1")]
    public float la = 0.6f;
    [Header("la时间2")]
    public float la2 = 1f;
    private float temp_time;
    private Vector3 now_bullet_get_pos_offset;
    
    //插槽图ͣ插槽图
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
        
        walk_time_slot = new float[3][];
        walk_time_slot[0] = new float[] { 0f, 12f ,16f,20f,24f,32f,40f,46f};//走1
        walk_time_slot[1] = new float[] { 0f ,16f,23f,39f,46f};//走2
        walk_time_slot[2] = new float[] { 0f, 12f ,16f,20f,24f,32f,40f,41f};//游泳
        walk_dis_slot = new float[3][];
        walk_dis_slot[0] = new float[] { 9.9f, -7.1f ,-10.5f,-11f,-11f,-29.9f,-39.4f,-40f};
        walk_dis_slot[1] = new float[] { 9.9f, -10.5f,-11f,-39.4f,-40f};
        walk_dis_slot[2] = new float[] { 9.9f, -7.1f ,-10.5f,-11f,-11f,-29.9f,-39.4f,-40f};

        string[] _walk = { "anim_walk", "anim_walk2" };
        string[] _idle = { "anim_idle", "anim_idle2" };
        string[] _death = { "anim_death", "anim_death2" };
        ani_idle = _idle[UnityEngine.Random.Range(0, _idle.Length)];
        ani_walk = new string[]{_walk[UnityEngine.Random.Range(0, _walk.Length)],"anim_swim"};
        ani_fight = new string[]{ "anim_eat","anim_water_eat"};
        ani_death= new string[]{ _death[UnityEngine.Random.Range(0, _death.Length)],"anim_waterdeath"};
        ani_la = new string[]{ "anim_la","anim_swim_la"};
        anim_is_swim = 0;
        if (ani_death[anim_is_swim] == "anim_death2")
        {
            die_sprite_rank = 1;
        }
        else
            die_sprite_rank = 0;
        
        anim_speed = new float[] { UnityEngine.Random.Range(0.4f,0.6f), 1f, 0.7f ,0f};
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
        if (tuxi)
        {
            characterSkin.AddSkin(skeletonData.FindSkin("shuicao"));
        }
        //铁门在水中半截显示：额外混合 screen_waterline 皮肤（提供 _waterline 附件）
        characterSkin.AddSkin(skeletonData.FindSkin("screen_waterline"));

        skeleton.SetSkin(characterSkin);
        skinSwapper.Init();
        if (tuxi)
        {
            skinSwapper.SetPartState("shuicao0", UnityEngine.Random.Range(0, 4));
            skinSwapper.SetPartState("shuicao1", UnityEngine.Random.Range(0, 4));
            skinSwapper.SetPartState("shuicao2", UnityEngine.Random.Range(0, 4));
        }

        // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
        animation_script.animation_play(spineAnimationState,0, ani_walk[anim_is_swim], true, anim_speed[0]);
        waterline_set(anim_is_swim == 1);
        bool[] is_tongue = { false, true };
        skeleton.FindSlot("Zombie_cone1").Attachment = null;
        skeleton.FindSlot("Zombie_outerarm_lower").A = 0;
        skeleton.FindSlot("Zombie_outerarm_upper").A = 0;
        skeleton.FindSlot("Zombie_outerarm_hand").A = 0;
        skeleton.FindSlot("Zombie_innerarm_upper").A = 0;
        skeleton.FindSlot("Zombie_innerarm_lower").A = 0;
        skeleton.FindSlot("Zombie_innerarm_hand").A = 0;
        if(!is_in_waterline && anim_is_swim == 0)
            skeleton.FindSlot("Zombie_duckytube_whole").A = 0;
        skeleton.FindSlot("Zombie_flaghand").Attachment = null;
        if (is_tongue[UnityEngine.Random.Range(0, is_tongue.Length)])
            skeleton.FindSlot("Zombie_tongue").A = 0;

        //插槽图插槽图
        ani_action = 0;

        ciligu_fangju = new ciligu_fangju_set[2];
        ciligu_fangju[0] = new ciligu_fangju_set
        {
            fangju_sprite = ciligu_sprite[0],
            bone_name = "Zombie_bucket1"
        };
        ciligu_fangju[1] = new ciligu_fangju_set
        {
            fangju_sprite = ciligu_sprite[3],
            bone_name = "Zombie_screendoor1"
        };

        eat_plant = null;
        eventeatData = skeletonAnimation.Skeleton.Data.FindEvent(eventeatName);
        eventshootData = skeletonAnimation.Skeleton.Data.FindEvent(eventshootName);
        skeletonAnimation.AnimationState.Event += HandleAnimationStateEvent;
        //插槽图
        if (_renderer != null)
        {
            _renderer.GetPropertyBlock(_propBlock);
            draw_event(_propBlock);
            _renderer.SetPropertyBlock(_propBlock);
        }
    }
    // Update is called once per frame
    //铁门在水中半截显示：
    //门还在 + 正在播水中动画（anim_swim / anim_water_eat / anim_swim_la）时，
    //打开 screendoor_waterline 插槽下的 _waterline 附件；
    //门被打掉：关掉该附件，并把 Zombie_screendoor_whitewater 的 A 设为 0
    protected override void Update()
    {
        base.Update();


        TrackEntry currentEntry = spineAnimationState.GetCurrent(0);
        float animationTime = currentEntry.AnimationTime;

        // ���㵱ǰ֡插槽图�趯插槽图30fps��
        var currentFrame = animationTime * global.FPS;

        //被灰烬炸死
        if (byboom)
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

        //插槽图��Ч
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
                Spine.Bone butter_bone = skeleton.FindSlot("Zombie_head").Bone;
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

        //插槽图ǰ�Ż���еĽ���
        if (!is_die)
        {
            currentEntry.TimeScale = anim_speed[ani_action] * now_speed;
            if(hete_Entry != null)
                hete_Entry.TimeScale = now_speed * hete_data.动画速度;

            color_calculate();

            //���⻻��
            if (phy_hp > head_throw_hp)
            {
                if (change_anim != 0)
                {
                    if (ani_action != 3)
                    {
                        if (change_anim == 1)
                        {
                            temp_time = la;
                            change_anim = 2;
                        }
                        else
                            temp_time -= Time.deltaTime;
                        if (temp_time <= 0)
                        {
                            ani_action = 3;
                            animation_script.animation_play(spineAnimationState, 0, ani_la[anim_is_swim], false, anim_speed[ani_action]);
                            waterline_set(anim_is_swim == 1);
                            temp_time = la2;
                            GameWorld.Instance.sound_play(zombie_prefab_use.la_sound[UnityEngine.Random.Range(0, zombie_prefab_use.la_sound.Length)]);
                            if (defence_rank != 3)
                            {
                                skeleton.FindSlot("Zombie_innerarm_upper").A = 0;
                                skeleton.FindSlot("Zombie_innerarm_lower").A = 0;
                                skeleton.FindSlot("Zombie_innerarm_hand").A = 0;
                                skeleton.FindSlot("Zombie_outerarm_upper").A = 0;
                                skeleton.FindSlot("Zombie_outerarm_lower").A = 0;
                                skeleton.FindSlot("Zombie_outerarm_hand").A = 0;
                            }
                        }
                    }
                    else
                    {
                        temp_time -= Time.deltaTime;
                        if (temp_time <= 0.5f && change_anim == 2)
                        {
                            change_line_set();
                            change_anim = 3;
                        }
                        if (temp_time <= 0)
                        {
                            ani_action = 0;
                            animation_script.animation_play(spineAnimationState, 0, ani_walk[anim_is_swim], true, anim_speed[ani_action]);
                            waterline_set(anim_is_swim == 1);
                            change_anim = 0;
                            if (defence_rank != 3)
                            {
                                skeleton.FindSlot("Zombie_innerarm_upper").A = 0;
                                skeleton.FindSlot("Zombie_innerarm_lower").A = 0;
                                skeleton.FindSlot("Zombie_innerarm_hand").A = 0;
                                skeleton.FindSlot("Zombie_outerarm_upper").A = 0;
                                skeleton.FindSlot("Zombie_outerarm_lower").A = 0;
                                skeleton.FindSlot("Zombie_outerarm_hand").A = 0;
                            }
                        }
                    }
                }
            }

            if (now_speed > 0)
            {
                if (phy_hp > head_throw_hp)
                {
                    eat_plant = scr_justify_zombie_eat(transform.position,eat_data);

                    switch (ani_action)
                    {
                        case 0:
                            if (eat_plant)
                            {
                                ani_action = 1;
                                animation_script.animation_play(spineAnimationState, 0, ani_fight[anim_is_swim], true, anim_speed[ani_action]);
                                waterline_set(anim_is_swim == 1);
                                if (defence_rank != 3)
                                {
                                    skeleton.FindSlot("Zombie_innerarm_upper").A = 1;
                                    skeleton.FindSlot("Zombie_innerarm_lower").A = 1;
                                    skeleton.FindSlot("Zombie_innerarm_hand").A = 1;
                                    skeleton.FindSlot("Zombie_outerarm_upper").A = 1;
                                    skeleton.FindSlot("Zombie_outerarm_lower").A = 1;
                                    skeleton.FindSlot("Zombie_outerarm_hand").A = 1;
                                }
                            }
                            break;
                        case 1:
                            if (!eat_plant)
                            {
                                ani_action = 0;
                                animation_script.animation_play(spineAnimationState, 0, ani_walk[anim_is_swim], true, anim_speed[ani_action]);
                                waterline_set(anim_is_swim == 1);
                                if (defence_rank != 3)
                                {
                                    skeleton.FindSlot("Zombie_innerarm_upper").A = 0;
                                    skeleton.FindSlot("Zombie_innerarm_lower").A = 0;
                                    skeleton.FindSlot("Zombie_innerarm_hand").A = 0;
                                    skeleton.FindSlot("Zombie_outerarm_upper").A = 0;
                                    skeleton.FindSlot("Zombie_outerarm_lower").A = 0;
                                    skeleton.FindSlot("Zombie_outerarm_hand").A = 0;
                                }
                            }
                            else
                            {
                                if (change_anim == 0)
                                    p_and_z_script.scr_hurt_calculate_zombie_atk(atk * now_speed * Time.deltaTime, eat_plant, this);
                            }
                            break;
                    }
                }
                
                //插槽图ͣ
                if (ani_action == 0)
                {
                    int now_anim = 0;
                    float the_speed = currentEntry.TimeScale * main.localScale.x;
                    switch (ani_walk[anim_is_swim])
                    {
                        case "anim_walk":
                            now_anim = 0;
                            normal_hsp = 0.3f * the_speed;
                            break;
                        case "anim_walk2":
                            now_anim = 1;
                            normal_hsp = 0.3f * the_speed;
                            break;
                        case "anim_swim":
                            now_anim = 2;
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

                            transform.position += (max_dis - min_dis) / ((max_frame - min_frame) / global.FPS) * the_speed * (is_gameover_walk ? Time.unscaledDeltaTime : Time.deltaTime);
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
            //Ѫ��չʾ��ʬ��̬
            if (defence_rank != 3)
            {
                if (defence_hp > defence_allhp)
                    defence_hp = defence_allhp;


                if (defence_hp > defence_hp1 && defence_rank != 0)
                {
                    defence_rank = 0;
                    ciligu_fangju[1].fangju_sprite = ciligu_sprite[3];
                    animation_script.scr_change_ani_pic(skeletonAnimation, 2, "Zombie_screendoor1", "Zombie_screendoor1", 0f, 0f);
                }

                if (defence_hp <= defence_hp1 && defence_hp > defence_hp2 && defence_rank != 1)
                {
                    defence_rank = 1;
                    ciligu_fangju[1].fangju_sprite = ciligu_sprite[4];
                    animation_script.scr_change_ani_pic(skeletonAnimation, 2, "Zombie_screendoor1", "Zombie_screendoor2", 0f, 0f);
                }

                if (defence_hp <= defence_hp2 && defence_rank != 2)
                {
                    defence_rank = 2;
                    ciligu_fangju[1].fangju_sprite = ciligu_sprite[5];
                    animation_script.scr_change_ani_pic(skeletonAnimation, 2, "Zombie_screendoor1", "Zombie_screendoor3", 0f, 0f);
                }

                if (defence_hp <= 0 || ciligu_fangju[1].is_null == 1)
                {
                    defence_rank = 3;
                    if (ciligu_fangju[1].is_null != 1)
                    {
                        Spine.Bone bone = skeleton.FindSlot("Zombie_screendoor1").Bone;
                        Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
                        scr_stuff_throw(this, wpos, Quaternion.identity, layer_id, zhanwei_nowid + 1, spr_Zombie_screendoor3, Vector3.Scale(new Vector3(0.8f, 0.8f, 1f), transform.localScale), 3,false);
                        ciligu_fangju[1].is_null = 1;
                    }
                    defence_hp = 0;
                    skeleton.FindSlot("Zombie_outerarm_screendoor").A = 0;
                    skeleton.FindSlot("Zombie_innerarm_screendoor_hand").A = 0;
                    skeleton.FindSlot("Zombie_screendoor1").A = 0;
                    waterline_set(false);
                    skeleton.FindSlot("Zombie_screendoor_whitewater").A = 0;
                    skeleton.FindSlot("Zombie_innerarm_screendoor").A = 0;
                    skeleton.FindSlot("Zombie_innerarm_upper").A = 1;
                    skeleton.FindSlot("Zombie_innerarm_lower").A = 1;
                    skeleton.FindSlot("Zombie_innerarm_hand").A = 1;
                    skeleton.FindSlot("Zombie_outerarm_lower").A = 1;
                    skeleton.FindSlot("Zombie_outerarm_upper").A = 1;
                    skeleton.FindSlot("Zombie_outerarm_hand").A = 1;
                }
            }
            else
                defence_hp = 0;

            if (hat_rank != 3)
            {
                if (hat_hp > hat_allhp)
                    hat_hp = hat_allhp;

                if (hat_hp > hat_hp1 && hat_rank != 0)
                {
                    hat_rank = 0;
                    ciligu_fangju[0].fangju_sprite = ciligu_sprite[0];
                    animation_script.scr_change_ani_pic(skeletonAnimation, 1, "Zombie_bucket1", "Zombie_bucket1", 0f, 0f);
                }

                if (hat_hp <= hat_hp1 && hat_hp > hat_hp2 && hat_rank != 1)
                {
                    hat_rank = 1;
                    ciligu_fangju[0].fangju_sprite = ciligu_sprite[1];
                    animation_script.scr_change_ani_pic(skeletonAnimation, 1, "Zombie_bucket1", "Zombie_bucket2", 0f, 0f);
                }

                if (hat_hp <= hat_hp2 && hat_rank != 2)
                {
                    hat_rank = 2;
                    ciligu_fangju[0].fangju_sprite = ciligu_sprite[2];
                    animation_script.scr_change_ani_pic(skeletonAnimation, 1, "Zombie_bucket1", "Zombie_bucket3", 0f, 0f);
                }

                if (hat_hp <= 0 || ciligu_fangju[0].is_null == 1)
                {
                    hat_rank = 3;
                    if (ciligu_fangju[0].is_null != 1)
                    {
                        Spine.Bone bone = skeleton.FindSlot("Zombie_bucket1").Bone;
                        Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
                        scr_stuff_throw(this, wpos, Quaternion.identity, layer_id, zhanwei_nowid + 1, spr_Zombie_bucket3, Vector3.Scale(new Vector3(0.8f, 0.8f, 1f), transform.localScale), 2,false);
                        ciligu_fangju[0].is_null = 1;
                    }
                    hat_hp = 0;
                    skeleton.FindSlot("Zombie_bucket1").Attachment = null;
                }
            }
            else
                hat_hp = 0;

            if (phy_hp <= hand_throw_hp && !hand_is_throw && defence_rank == 3)
            {
                throw_hand();
            }

            if (phy_hp <= head_throw_hp && !head_is_throw)
            {
                for (int i = 0; i < ciligu_fangju.Length; i++)
                    if(ciligu_fangju[i].is_null == 0)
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
                    if (defence_rank != 3)
                    {
                        defence_rank = 3;
                        Spine.Bone bone = skeleton.FindSlot("Zombie_screendoor1").Bone;
                        Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
                        scr_stuff_throw(this, wpos, Quaternion.identity, layer_id, zhanwei_nowid + 1, spr_Zombie_screendoor3, Vector3.Scale(new Vector3(0.8f, 0.8f, 1f), transform.localScale), 3,false);
                        defence_hp = 0;
                        skeleton.FindSlot("Zombie_outerarm_screendoor").A = 0;
                        skeleton.FindSlot("Zombie_innerarm_screendoor_hand").A = 0;
                        skeleton.FindSlot("Zombie_screendoor1").A = 0;
                        waterline_set(false);
                        skeleton.FindSlot("Zombie_screendoor_whitewater").A = 0;
                        skeleton.FindSlot("Zombie_innerarm_screendoor").A= 0;
                        skeleton.FindSlot("Zombie_innerarm_upper").A = 1;
                        skeleton.FindSlot("Zombie_innerarm_lower").A = 1;
                        skeleton.FindSlot("Zombie_innerarm_hand").A = 1;
                        skeleton.FindSlot("Zombie_outerarm_lower").A = 1;
                        skeleton.FindSlot("Zombie_outerarm_upper").A = 1;
                        skeleton.FindSlot("Zombie_outerarm_hand").A = 1;
                    }

                    if (hat_rank != 3)
                    {
                        hat_rank = 3;
                        Spine.Bone bone = skeleton.FindSlot("Zombie_bucket1").Bone;
                        Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
                        scr_stuff_throw(this, wpos, Quaternion.identity, layer_id, zhanwei_nowid + 1, spr_Zombie_bucket3, Vector3.Scale(new Vector3(0.8f, 0.8f, 1f), transform.localScale), 2,false);
                        skeleton.FindSlot("Zombie_bucket1").Attachment = null;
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
                    currentEntry.TimeScale = anim_speed[2] * now_speed;
                    ani_action = 2;
                    //记录死亡时的水域状态：死亡动画播放期间地形/水域状态可能变化
                    die_in_water = is_water || anim_is_swim == 1;
                    //入水死亡时确保走水中死亡表现
                    if (die_in_water)
                        anim_is_swim = 1;
                    animation_script.animation_play(spineAnimationState,0,ani_death[anim_is_swim], false, anim_speed[ani_action]);
                    waterline_set(false);

                    is_die = true;
                }
            }
        }
        //插槽图��Ż插槽图�
        else
        {
            if(boxcollider != null)
                Destroy(boxcollider);;

            if (currentEntry.IsComplete)
            {
                //水中死亡：播完死亡动画直接销毁，不生成尸体
                if (die_in_water || anim_is_swim == 1 || is_water)
                {
                    Destroy(gameObject);
                    return;
                }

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
                        var fuhuo_pos = view_pos;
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
        //插槽图
        if (_renderer != null)
        {
            _renderer.GetPropertyBlock(_propBlock);
            draw_event(_propBlock);
            _renderer.SetPropertyBlock(_propBlock);
        }
    }

    //铁门在水中半截显示：
    //切换到水中动画（anim_swim / anim_water_eat / anim_swim_la）时打开 screendoor_waterline 下的 _waterline 附件；
    //切到其它动画、或铁门被打掉时关掉
    private void waterline_set(bool in_water_anim)
    {
        var slot = skeleton.FindSlot("screendoor_waterline");
        if (slot != null)
        {
            bool has_door = defence_rank != 3;
            Attachment att = null;
            if (in_water_anim && has_door && skeleton.Skin != null)
                att = skeleton.Skin.GetAttachment(slot.Data.Index, "_waterline");

            slot.Attachment = att;
        }
    }

    private void throw_hand()
    {
        skinSwapper.SetPartState("Zombie_outerarm_upper", 1);

        skeleton.FindSlot("Zombie_outerarm_lower").Attachment = null;

        skeleton.FindSlot("Zombie_outerarm_hand").A = 0;

        if (!hand_is_throw)
        {
            GameWorld.Instance.sound_play(phy_throw_sound[UnityEngine.Random.Range(0, phy_throw_sound.Length)]);
            Spine.Bone bone = skeleton.FindBone("Zombie_outerarm_lowerthrow");
            Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
            var bone_ag = bone.WorldRotationY - 90;
            scr_stuff_throw(this, wpos, Quaternion.Euler(new Vector3(0, 0, bone_ag)), layer_id, zhanwei_nowid + 1, spr_ZombieArm, Vector3.Scale(new Vector3(0.8f, 0.8f, 1f), transform.localScale), 1);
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
                    Debug.LogWarning($"δ�ҵ插槽图�: Zombie_allhead");
                    return;
                }

                // �ռ插槽图��㼶�µ插槽图й插槽图插槽图插槽图��
                List<Spine.Bone> boneHierarchy = new List<Spine.Bone>();
                CollectBoneHierarchy(rootBone, boneHierarchy);

                // 插槽图��Щ插槽图�µ插槽图в��
                HideSlotsUnderBones(skeleton, boneHierarchy);

                if (hete_parent != null)
                    Destroy(hete_parent.gameObject);
            }

            skeleton.FindSlot("Zombie_hair").Attachment = null;
            skeleton.FindSlot("Zombie_tongue").Attachment = null;
            skeleton.FindSlot("Zombie_head").A = 0;
            if(tuxi)
                skeleton.FindSlot("shuicao2").A = 0;
            skeleton.FindSlot("Zombie_jaw").Attachment = null;

            Spine.Bone bone = skeleton.FindSlot("Zombie_head").Bone;
            Vector3 wpos = skeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
            var bone_ag = bone.WorldRotationY - 90f;
            scr_stuff_throw(this, wpos, Quaternion.Euler(new Vector3(0, 0, bone_ag)), layer_id, zhanwei_nowid + 1, spr_ZombieHead, Vector3.Scale(new Vector3(0.8f, 0.8f, 1f), transform.localScale), 0);
            head_is_throw = true;
        }
    }
    protected override void enter_water()
    {
        if(!is_in_waterline)
            skeleton.FindSlot("Zombie_duckytube_whole").A = 1;
        anim_is_swim = 1;
        be_throw_setting -= new Vector2(0, water_depth);
        change_water_idle();
        is_noshadow = true;
        var str = "layer_fight_line_bullet_" + layer_num.ToString();
        global.instance_create<Event_partical>(global.obj_partical, view_pos, Quaternion.identity, item =>
        {
            item.Play("水花");
            item.transform.localScale = Vector3.one * 0.6f;
        }, o => { global.sorting_set(o, str, 0); });
        play_inwater_sound();
    }

    protected override void exit_water()
    {
        if(!is_in_waterline)
            skeleton.FindSlot("Zombie_duckytube_whole").A = 0;
        anim_is_swim = 0;
        be_throw_setting = now_bullet_get_pos_offset;
        is_noshadow = false;
        change_water_idle();
        var str = "layer_fight_line_bullet_" + layer_num.ToString();
        global.instance_create<Event_partical>(global.obj_partical, view_pos, Quaternion.identity, item =>
        {
            item.Play("水花");
            item.transform.localScale = Vector3.one * 0.6f;
        }, o => { global.sorting_set(o, str, 0); });
        play_inwater_sound();
    }

    void change_water_idle()
    {
        switch (ani_action)
        {
            case 0:
                animation_script.animation_play(spineAnimationState, 0, ani_walk[anim_is_swim], true, anim_speed[ani_action]);
                waterline_set(anim_is_swim == 1);
                break;
            case 1:
                animation_script.animation_play(spineAnimationState, 0, ani_fight[anim_is_swim], true, anim_speed[ani_action]);
                waterline_set(anim_is_swim == 1);
                break;
            case 2:
                animation_script.animation_play(spineAnimationState,0,ani_death[anim_is_swim], false, anim_speed[ani_action]);
                waterline_set(false);
                break;
            case 3:
                animation_script.animation_play(spineAnimationState, 0, ani_la[anim_is_swim], false, anim_speed[ani_action]);
                waterline_set(anim_is_swim == 1);
                break;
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
                change_anim = 1;
            }
        }
            

        bool eventMatch2 = (eventshootData == e.Data);
        if (eventMatch2 && hete_parent != null && hete_data.is_fight)
        {
            hete_parent.is_fight = true;
        }
    }
}
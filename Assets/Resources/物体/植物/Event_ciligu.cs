using Spine;
using Spine.Unity;
using Spine.Unity.Examples;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Cryptography;
using Unity.Burst.CompilerServices;
using Unity.Entities.UniversalDelegates;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class Event_ciligu : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_ciligu_fangju;
    [SerializeField] private AudioClip fight_sound;

    [SpineAnimation]
    public string ani_idle;

    [SpineAnimation]
    public string ani_xi;

    [SpineAnimation]
    public string ani_xi_idle;

    [SpineAnimation]
    public string ani_sleep;

    [SerializeField] SkeletonAnimation skeletonAnimation;

    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    public Spine.AnimationState spineAnimationState;
    public Spine.Skeleton skeleton;
    [SerializeField] private Renderer _renderer;

    private MaterialPropertyBlock _propBlock;
    
    private float[] anim_speed;
    private int ani_action;

    [Header("吸时间")]
    public float xi_time = 3;
    [Header("冷却时间")]
    public float cd_time = 5;
    private float temp_time = 0;

    private GameObject fangju;
    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        _propBlock = new MaterialPropertyBlock();


        spineAnimationState = skeletonAnimation.AnimationState;
        skeleton = skeletonAnimation.Skeleton;

        init(false);
        if (!global.fight_data.是否为夜晚)
            sleep = true;
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        if (carddata != null)
        {
            //绘制
            color_calculate();
            if (_renderer != null)
            {
                _renderer.GetPropertyBlock(_propBlock);
                draw_event(_propBlock);
                _renderer.SetPropertyBlock(_propBlock);
            }
        }
    }

    protected override void On_Start_Init()
    {
        base.On_Start_Init();
        //                        idle,xi,xi_idle,sleep
        anim_speed = new float[] { UnityEngine.Random.Range(0.45f, 0.55f), 1, 0.2f, 0.5f };

        //绘制
        color_calculate();
        if (_renderer != null)
        {
            _renderer.GetPropertyBlock(_propBlock);
            draw_event(_propBlock);
            _renderer.SetPropertyBlock(_propBlock);
        }
    
        //动画变量
        if (sleep && !no_sleep)
        {
            sleeping.gameObject.SetActive(true);
            ani_action = 3;
            animation_script.animation_play(spineAnimationState, 0, ani_sleep, true, anim_speed[ani_action]);
        }
        else
        {
            sleeping.gameObject.SetActive(false);
            ani_action = 0;
            animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);
        }
        temp_unbeatable = now_speed != 0 && (unbeatable || unbeatable_time > 0);
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        TrackEntry currentEntry = spineAnimationState.GetCurrent(0);
        float animationTime = currentEntry.AnimationTime;

        currentEntry.TimeScale = now_speed * anim_speed[ani_action];

        if (sleep && !no_sleep)
        {
            if (ani_action != 3)
            {
                ani_action = 3;
                animation_script.animation_play(spineAnimationState, 0, ani_sleep, true, anim_speed[ani_action]);
                if (fangju != null)
                    Destroy(fangju);
            }
        }
        else
        {
            if (ani_action == 3)
            {
                ani_action = 0;
                animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);
            }

            switch (ani_action)
            {
                case 0:
                    if (now_speed <= 0)
                        break;

                    Func<plantparent, bool> funcp = c => (c.is_plant == is_plant && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu && c.is_ladder);
                    Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant);
                    List<gongyuan_parent> zombie = new List<gongyuan_parent>();
                    var temp_obj = scr_collision_area_justify(transform.position, new Vector3(global.grass_dx, global.grass_dy) * 2.5f, _buffer, LayerMask.GetMask("zombie", "z_baohusan", "z_huoju", "plant", "baohusan", "huoju"), funcp, funcz);

                    if (temp_obj != null)
                    {
                        if (temp_obj is zombie_normal component)
                        {
                            for (int i = 0; i < component.ciligu_fangju.Length; i++)
                            {

                                if (component.ciligu_fangju[i].is_null == 0)
                                {
                                    var skeleton = component.SkeletonAnimation.skeleton;
                                    var data = component.ciligu_fangju[i];
                                    Spine.Bone bone = skeleton.FindSlot(data.bone_name).Bone;
                                    Vector3 wpos = component.SkeletonAnimation.transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY));
                                    fangju = global.instance_create<UnitScript>(obj_ciligu_fangju, wpos + data.fangju_offset, Quaternion.identity, null, o => { o.transform.SetParent(main); global.sorting_set(o, "layer_ui", 100); }).return_obj;
                                    var fangju_e = fangju.GetComponent<Event_ciligu_fangju>();
                                    fangju_e.main = this;
                                    fangju_e.zhanwei_nowid = component.zhanwei_nowid;
                                    fangju.GetComponent<SpriteRenderer>().sprite = data.fangju_sprite;
                                    component.ciligu_fangju[i].is_null = 1;

                                    ani_action = 1;
                                    animation_script.animation_play(spineAnimationState, 0, ani_xi, true, anim_speed[ani_action]);
                                    temp_time = xi_time;
                                    GameWorld.sound_play(fight_sound);
                                    break;
                                }
                            }
                        }
                        else
                        {
                            if (temp_obj is plantparent component2)
                            {
                                var obj = component2.ladder;
                                if (obj != null)
                                {
                                    var ladder_e = obj.GetComponent<Event_ladder>();
                                    //梯子对象平时是禁用的（首次激活才跑 Awake），这里先保证初始化
                                    ladder_e.Event_Init_Set();
                                    var ladder = ladder_e.main_child;
                                    fangju = global.instance_create<UnitScript>(obj_ciligu_fangju, ladder.transform.position, Quaternion.identity, null, o => { o.transform.SetParent(main); global.sorting_set(o, "layer_ui", 100); }).return_obj;
                                    var fangju_e = fangju.GetComponent<Event_ciligu_fangju>();
                                    fangju_e.main = this;
                                    fangju_e.zhanwei_nowid = component2.zhanwei_nowid;
                                    fangju.GetComponent<SpriteRenderer>().sprite = ladder.sprite;
                                    component2.is_ladder = false;

                                    ani_action = 1;
                                    animation_script.animation_play(spineAnimationState, 0, ani_xi, true, anim_speed[ani_action]);
                                    temp_time = xi_time;
                                    GameWorld.sound_play(fight_sound);
                                    break;
                                }
                            }
                        }
                    }
                    break;
                case 1:
                temp_time -= Time.deltaTime * now_speed;
                if (temp_time < 0)
                {
                    ani_action = 2;
                    animation_script.animation_play(spineAnimationState, 0, ani_xi_idle, true, anim_speed[ani_action]);
                    temp_time = cd_time;
                }
                break;
            case 2:
                temp_time -= Time.deltaTime * now_speed;
                if (temp_time < 0)
                {
                    ani_action = 0;
                    animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);
                    if (fangju != null)
                        Destroy(fangju);
                }
                break;
            }
        }


        //绘制
        color_calculate();
        if (_renderer != null)
        {
            _renderer.GetPropertyBlock(_propBlock);
            draw_event(_propBlock);
            _renderer.SetPropertyBlock(_propBlock);
        }
    }
    private gongyuan_parent scr_collision_area_justify(Vector3 pos, Vector3 halfextents, Collider[] _buffer, int mask, System.Func<plantparent, bool> plant_judgement_function, System.Func<zombieparent, bool> zombie_judgement_function, Action<plantparent> actionp = null, Action<zombieparent> actionz = null)
    {
        int count = Physics.OverlapBoxNonAlloc(pos, halfextents, _buffer, Quaternion.identity, mask);
        gongyuan_parent temp_object = null;
        float closestDistSqr = float.MaxValue;
        for (int i = 0; i < count; i++)
        {
            if (_buffer[i].gameObject == gameObject)
                continue;

            if (collision_script.collision_all.TryGetValue(_buffer[i], out var component))
            {
                if (component is plantparent p)
                {
                    if (!plant_judgement_function(p))
                        continue;

                    float sqrDist = (component.self_transform.position - transform.position).sqrMagnitude;
                    //0子弹，1啃食或投掷，2灰烬
                    if(sqrDist < closestDistSqr)
                    {
                        closestDistSqr = component.self_transform.position.x;
                        temp_object = component;
                    }
                }
                else if (component is zombie_normal z)
                {
                    if (!zombie_judgement_function(z))
                        continue;

                    bool ok = false;
                    for (int ii = 0; ii < z.ciligu_fangju.Length; ii++)
                    {
                        if (z.ciligu_fangju[ii].is_null == 0)
                        {
                            ok = true;
                            break;
                        }
                    }
                    float sqrDist = (component.self_transform.position - transform.position).sqrMagnitude;
                    //0直线，1投掷，2灰烬
                    if (sqrDist < closestDistSqr && ok)
                    {
                        closestDistSqr = component.self_transform.position.x;
                        temp_object = component;
                    }
                }
            }
        }
        return temp_object;
    }
}
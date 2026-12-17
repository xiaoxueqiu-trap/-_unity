using Spine;
using Spine.Unity;
using Spine.Unity.Examples;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class Event_hanbingu : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_ice_part;
    [SerializeField] private AudioClip fight_sound;

    [SpineAnimation]
    public string ani_idle;

    [SpineAnimation]
    public string ani_sleep;

    [SerializeField] SkeletonAnimation skeletonAnimation;
    
    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    public Spine.AnimationState spineAnimationState;
    [SerializeField] private Renderer _renderer;
    
    private MaterialPropertyBlock _propBlock;

    private float[] anim_speed;
    private int ani_action;

    [Header("待机时间")]
    public float idle_time = 1f; // 冻结时间，单位为秒

    private float idle_temp_time;
    [Header("随机冻结时间")]
    public Vector2 freeze_time = new Vector2(3f,4f); // 冻结时间，单位为秒

    [Header("伤害")]
    public float atk = 20f; // 冻结时间，单位为秒

    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        _propBlock = new MaterialPropertyBlock();
        
        spineAnimationState = skeletonAnimation.AnimationState;

        init(false);
        if (!global.fight_data.是否为夜晚)
            sleep = true;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        if (carddata != null)
        {
            //动画变量
            if (sleep && !no_sleep)
            {
                sleeping.gameObject.SetActive(true);
                ani_action = 1;
                animation_script.animation_play(spineAnimationState, 0, ani_sleep, true, anim_speed[ani_action]);
            }
            else
            {
                temp_unbeatable = true;
                unbeatable = true;
                sleeping.gameObject.SetActive(false);
                ani_action = 0;
                animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);
            }

            idle_temp_time = idle_time;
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

        anim_speed = new float[] { UnityEngine.Random.Range(0.45f, 0.55f), 0.5f };

        //动画变量
        if (sleep && !no_sleep)
        {
            sleeping.gameObject.SetActive(true);
            ani_action = 1;
            animation_script.animation_play(spineAnimationState, 0, ani_sleep, true, anim_speed[ani_action]);
        }
        else
        {
            temp_unbeatable = true;
            unbeatable = true;
            sleeping.gameObject.SetActive(false);
            ani_action = 0;
            animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);
        }
        idle_temp_time = idle_time;
        //绘制
        color_calculate();
        if (_renderer != null)
        {
            _renderer.GetPropertyBlock(_propBlock);
            draw_event(_propBlock);
            _renderer.SetPropertyBlock(_propBlock);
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
            if (ani_action != 1)
            {
                ani_action = 1;
                animation_script.animation_play(spineAnimationState, 0, ani_sleep, true, anim_speed[ani_action]);
            }
        }
        else
        {
            if (ani_action == 1)
            {
                temp_unbeatable = true;
                unbeatable = true;
                ani_action = 0;
                animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);
            }
            idle_temp_time -= Time.deltaTime;
            if (idle_temp_time <= 0 && now_speed > 0)
            {
                Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.unhit_rank <= 2 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
                Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.unhit_rank <= 1);
                collision_script.scr_collision_all_justify(funcp, funcz,  -2,gameObject,
                    fight_set, fight_set);
                foreach (var component in collision_script.obstancle_all.Values)
                {
                    if (component.名称 == "火")
                    {
                        Destroy(component.gameObject);
                    }
                }
                GameWorld.sound_play(fight_sound);
                global.instance_create<UnitScript>(obj_ice_part, main.position + new Vector3(0, 0.3f), Quaternion.identity, null, o => { global.sorting_set(o, "layer_partical", 0); });
                scr_die(is_fuhuo, is_toumin);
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
    private void fight_set(gongyuan_parent component)
    {
        global.main_camera.light_camera(0.5f, new Color(0,1,1,1));
        p_and_z_script.scr_hurt_calculate(atk, component,this, 0);
        var freeze_time_random = UnityEngine.Random.Range(freeze_time.x, freeze_time.y);
        component.cool = 8 + freeze_time_random;
        component.ice = freeze_time_random;
    }
}
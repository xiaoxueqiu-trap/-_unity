using NUnit.Framework;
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
public class obj_dazuihua : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private AudioClip fight_sound;

    [SpineAnimation]
    public string ani_idle;

    [SpineAnimation]
    public string ani_eat;

    [SpineAnimation]
    public string ani_eat_idle;
    
    [SpineAnimation]
    public string ani_eat_over;

    [SerializeField] SkeletonAnimation skeletonAnimation;
    
    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    public Spine.AnimationState spineAnimationState;
    public Spine.Skeleton skeleton;
    [SerializeField] private Renderer _renderer;
    
    private MaterialPropertyBlock _propBlock;
    

    Spine.EventData eventeatData;

    [SpineEvent(dataField: "skeletonAnimation", fallbackToTextField: true)]
    public string eventeatName;

    private float[] anim_speed;
    private int ani_action;

    [Header("咀嚼时间")]
    public float chew_time = 15f;
    private float temp_time;

    [Header("伤害")]
    public float atk = 50;

    private bool is_chew = false;
    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        _propBlock = new MaterialPropertyBlock();
        
        spineAnimationState = skeletonAnimation.AnimationState;
        skeleton = skeletonAnimation.Skeleton;

        eventeatData = skeletonAnimation.Skeleton.Data.FindEvent(eventeatName);
        skeletonAnimation.AnimationState.Event += HandleAnimationStateEvent;
        
        init();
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

        anim_speed = new float[] { UnityEngine.Random.Range(0.45f, 0.55f), 0.75f,0.5f,0.5f };

        //动画变量
        ani_action = 0;

        animation_script.animation_play(spineAnimationState,0, ani_idle, true, 0);
        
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
        //出土
        switch (ani_action)
        {
            case 0:
                Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
                Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0);
                if (collision_script.scr_collision_line_justify(transform.position - new Vector3(global.grass_dx * 0.3f, 0), transform.position + new Vector3(global.grass_dx * 1.7f, 0), true, _buffer, layer_mask, funcp, funcz, -2, gameObject)[0])
                {
                    ani_action = 1;
                    animation_script.animation_play(spineAnimationState, 0, ani_eat, false, ani_action);
                }
                break;
            case 1:
                if (currentEntry.TrackTime >= currentEntry.AnimationEnd)
                {
                    if (is_chew)
                    {
                        ani_action = 2;
                        animation_script.animation_play(spineAnimationState, 0, ani_eat_idle, true, ani_action);
                        temp_time = chew_time;
                    }
                    else
                    {
                        ani_action = 0;
                        animation_script.animation_play(spineAnimationState, 0, ani_idle, true, ani_action);
                    }
                }
                break;
            case 2:
                temp_time -= Time.deltaTime * now_speed;
                if (temp_time <= 0)
                {
                    ani_action = 3;
                    animation_script.animation_play(spineAnimationState, 0, ani_eat_over, false, ani_action);
                }
                break;
            case 3:
                if (currentEntry.TrackTime >= currentEntry.AnimationEnd)
                {
                    ani_action = 0;
                    animation_script.animation_play(spineAnimationState, 0, ani_idle, true, ani_action);
                }
                break;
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

    private void HandleAnimationStateEvent(TrackEntry trackEntry, Spine.Event e)
    {
        //bool eventMatch = string.Equals(e.Data.Name, eventName, System.StringComparison.Ordinal); // Testing recommendation: String compare.
        bool eventMatch = (eventeatData == e.Data); // Performance recommendation: Match cached reference instead of string.
        if (eventMatch && now_speed > 0)
            is_chew = Play();
    }
    private bool Play()
    {
        GameWorld.sound_play(fight_sound);
        Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
        Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0);
        var component = collision_script.scr_collision_line_justify(transform.position - new Vector3(global.grass_dx * 0.3f, 0), transform.position + new Vector3(global.grass_dx * 1.7f, 0), true, _buffer, layer_mask, funcp, funcz, 0, gameObject);
        if (component[0])
        {
            if (component[0] is zombie_normal z)
            {
                if (z.is_dazui_buff && !z.head_is_throw)
                {
                    z.kill = 3;
                    return true;
                }
                else
                {
                    p_and_z_script.scr_hurt_calculate(atk, component[0],this, 0);
                    return false;
                }
            }
            else
            {
                p_and_z_script.scr_hurt_calculate(atk, component[0],this, 0);
                return false;
            }
        }
        else
            return false;
    }
}
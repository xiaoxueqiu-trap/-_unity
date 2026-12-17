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

public class Event_kafeidou : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private AudioClip fight_sound;

    [SpineAnimation]
    public string ani_idle;

    [SpineAnimation]
    public string ani_use;

    [SerializeField] SkeletonAnimation skeletonAnimation;
    
    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    public Spine.AnimationState spineAnimationState;
    public Spine.Skeleton skeleton;
    [SerializeField] private Renderer _renderer;
    
    private MaterialPropertyBlock _propBlock;

    private float[] anim_speed;
    private int ani_action;

    [Header("待机时间")]
    public float idle_time = 1f;

    Spine.EventData eventData;
    [SpineEvent(dataField: "skeletonAnimation", fallbackToTextField: true)]
    public string eventName;
    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        _propBlock = new MaterialPropertyBlock();
        
        
        spineAnimationState = skeletonAnimation.AnimationState;
        skeleton = skeletonAnimation.Skeleton;

        eventData = skeletonAnimation.Skeleton.Data.FindEvent(eventName);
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

        anim_speed = new float[] { 0.5f, 0.5f };

        //动画变量
        ani_action = 0;

        animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);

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

        switch (ani_action)
        {
            case 0:
                idle_time -= Time.deltaTime;
                if (idle_time <= 0)
                {
                    ani_action = 1;
                    animation_script.animation_play(spineAnimationState, 0, ani_use, false, anim_speed[ani_action]);
                }
                break;
            case 1:
                if (currentEntry.TrackTime >= currentEntry.AnimationEnd)
                {
                    Destroy(gameObject);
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
        bool eventMatch = (eventData == e.Data); // Performance recommendation: Match cached reference instead of string.
        if (eventMatch && now_speed > 0)
        {
            Func<plantparent, bool> funcp = c => (c.is_plant == is_plant && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
            Func<zombieparent, bool> funcz = _ => false;
            var a = collision_script.scr_collision_point_justify(transform.position, _buffer,global.plant_layer_mask_use, funcp, funcz, -2, gameObject,
                c => c.cafeidou_rank = 1);
            if(a)
            {
                GameWorld.sound_play(fight_sound);
            }
        }
    }
}
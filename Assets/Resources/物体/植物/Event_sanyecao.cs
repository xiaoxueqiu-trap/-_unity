using Spine;
using Spine.Unity;
using Spine.Unity.Examples;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class Event_sanyecao : plantparent
{
    [SpineAnimation]
    public string ani_idle;
    [SerializeField] private AudioClip fight_sound;

    [SpineAnimation]
    public string ani_loop;

    [SerializeField] SkeletonAnimation skeletonAnimation;
    
    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    public Spine.AnimationState spineAnimationState;
    public Spine.Skeleton skeleton;
    [SerializeField] private Renderer _renderer;
    
    private MaterialPropertyBlock _propBlock;
    
    private float[] anim_speed;
    private int ani_action;

    [Header("循环时间")]
    public float loop_time = 3;
    private float temp_time;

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
        unbeatable = true;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        if (carddata != null)
        {
            ani_action = 0;
            animation_script.animation_play(spineAnimationState, 0, ani_idle, false, anim_speed[ani_action]);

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

        anim_speed = new float[] { 0.75f, 0.75f };

        //动画变量
        ani_action = 0;
        animation_script.animation_play(spineAnimationState, 0, ani_idle, false, anim_speed[ani_action]);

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

        switch(ani_action)
        {
            case 0:
                if (currentEntry.IsComplete)
                {
                    ani_action = 1;
                    temp_time = loop_time;
                    animation_script.animation_play(spineAnimationState, 0, ani_loop, true, anim_speed[ani_action]);
                }
                break;
            case 1:
                temp_time -= Time.deltaTime * now_speed;
                if (temp_time <= 0)
                {
                    scr_die(is_fuhuo, is_toumin);
                }
                break ;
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
        if (eventMatch)
        {
            GameWorld.sound_play(fight_sound);
            if (global.fog)
            {
                global.fog.is_blow = true;
                global.fog.blow_time = global.fog.blow_alltime;
            }
        }
    }
}
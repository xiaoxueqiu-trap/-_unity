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

public class Event_meihuogu : plantparent
{
    [SpineAnimation]
    public string ani_idle;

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

        anim_speed = new float[] { UnityEngine.Random.Range(0.45f, 0.55f), 0.5f };

        //动画变量
        if (sleep && !no_sleep)
        {
            sleeping.gameObject.SetActive(true);
            is_meihuo_buff2 = 0;
            ani_action = 1;
            animation_script.animation_play(spineAnimationState, 0, ani_sleep, true, anim_speed[ani_action]);
        }
        else
        {
            sleeping.gameObject.SetActive(false);
            is_meihuo_buff2 = 1;
            ani_action = 0;
            animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);
        }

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
                if(is_meihuo_buff2 == 1)
                    is_meihuo_buff2 = 0;
                ani_action = 1;
                animation_script.animation_play(spineAnimationState, 0, ani_sleep, true, anim_speed[ani_action]);
            }
        }
        else
        {
            if (ani_action == 1)
            {
                if (is_meihuo_buff2 == 0)
                    is_meihuo_buff2 = 1;
                ani_action = 0;
                animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);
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
}
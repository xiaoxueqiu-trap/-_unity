using Spine;
using Spine.Unity;
using Spine.Unity.Examples;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class Event_hanbinsheshou : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_bean;
    [SerializeField] private AudioClip[] fight_sound;
    [SerializeField] private AudioClip icebean_sound;

    [SpineAnimation]
    public string ani_idle;

    [SpineAnimation]
    public string ani_head_idle;

    [SpineAnimation]
    public string ani_fight;

    [SerializeField] SkeletonAnimation skeletonAnimation;

    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    
    public Spine.AnimationState spineAnimationState;
    public Spine.Skeleton skeleton;
    [SerializeField] private Renderer _renderer;
    
    private MaterialPropertyBlock _propBlock;

    private float[] anim_speed;
    private int ani_action;
    [Header("攻击间隔")]
    public float ani_time = 0.8f;
    
    
    private float ani_time_now;

    private float atk;

    private bool is_fight;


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

        anim_speed = new float[] { UnityEngine.Random.Range(0.45f, 0.55f), 1f };

        //动画变量
        ani_action = 0;
        ani_time_now = UnityEngine.Random.Range(0, ani_time);

        animation_script.animation_play(spineAnimationState,0, ani_idle, true, anim_speed[0]);
        animation_script.animation_play(spineAnimationState, 1, ani_head_idle, true, anim_speed[0]);

        //伤害
        atk = 20;
        is_fight = false;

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

        TrackEntry currentEntry0 = spineAnimationState.GetCurrent(0);
        TrackEntry currentEntry = spineAnimationState.GetCurrent(1);
        float animationTime = currentEntry0.AnimationTime;

        currentEntry.TimeScale = now_speed * anim_speed[ani_action];
        currentEntry0.TimeScale = now_speed * anim_speed[0];

        switch (ani_action)
        {
            case 0:
                if (ani_time_now <= 0)
                {
                    Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
                    Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0);
                    if (collision_script.scr_collision_line_justify(transform.position, new Vector3(float.MaxValue, transform.position.y), true,_buffer, layer_mask, funcp, funcz, -2, gameObject)[0])
                    {
                        if (is_fight)
                        {
                            ani_action = 1;
                            animation_script.animation_play(spineAnimationState, 1, ani_fight, false, anim_speed[ani_action]);
                        }
                        else
                        {
                            ani_time_now = Mathf.Max(ani_time_now, UnityEngine.Random.Range(0, ani_time));
                            is_fight = true;
                        }
                    }
                    else
                    {
                        is_fight = false;
                    }
                }
                else
                {
                    ani_time_now -= Time.deltaTime * now_speed;
                }
                break;
            case 1:
                if (currentEntry.IsComplete)
                {
                    ani_action = 0;
                    animation_script.animation_play(spineAnimationState, 1, ani_head_idle, true, anim_speed[ani_action], animationTime);
                    ani_time_now = ani_time;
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
            Play();
        }
    }
    private void Play()
    {
        GameWorld.sound_play(fight_sound[UnityEngine.Random.Range(0, fight_sound.Length)]);
        GameWorld.sound_play(icebean_sound);
        bullet_pool.create<Event_bean>(obj_bean, transform.position + new Vector3(0.3f,0,0), Quaternion.identity, item =>
        {
            item.bullet_rank = -1;
            item.moveSpeed = 3.6f;
            item.atk = atk;
            item.obj_self = this;
            item.dy = bullet_dy + main.localPosition.y;
        }, null);
    }
}

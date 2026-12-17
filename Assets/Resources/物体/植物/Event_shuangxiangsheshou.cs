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
public class Event_shuangxiangsheshou : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_bean;
    [SerializeField] private AudioClip[] fight_sound;

    [SpineAnimation]
    public string ani_idle;

    [SpineAnimation]
    public string[] ani_head_idle;

    [SpineAnimation]
    public string[] ani_fight;

    [SerializeField] SkeletonAnimation skeletonAnimation;

    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    
    public Spine.AnimationState spineAnimationState;
    public Spine.Skeleton skeleton;
    [SerializeField] private Renderer _renderer;
    
    private MaterialPropertyBlock _propBlock;

    private float[] anim_speed;
    private int[] ani_action;
    [Header("攻击间隔：前后")]
    public float[] ani_time;

    private float[] ani_time_now = new float[2];

    private float atk;

    private bool[] is_fight = new bool[2];


    Spine.EventData eventfrontData;
    Spine.EventData eventhindData;

    [SpineEvent(dataField: "skeletonAnimation", fallbackToTextField: true)]
    public string eventfrontName;
    [SpineEvent(dataField: "skeletonAnimation", fallbackToTextField: true)]
    public string eventhindName;
    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        _propBlock = new MaterialPropertyBlock();
        
        
        spineAnimationState = skeletonAnimation.AnimationState;
        skeleton = skeletonAnimation.Skeleton;

        eventfrontData = skeletonAnimation.Skeleton.Data.FindEvent(eventfrontName);
        eventhindData = skeletonAnimation.Skeleton.Data.FindEvent(eventhindName);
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
        
        //                    (idle,head_idle,head_idle2),fight,fight2
        anim_speed = new float[] { UnityEngine.Random.Range(0.45f, 0.55f), 1.2f,1.2f };

        //动画变量
        ani_action = new int[] { 0, 0 };
        for (int i = 0; i < 2; i++)
        {
            ani_time_now[i] = UnityEngine.Random.Range(0, ani_time[i]);
            is_fight[i] = false;
        }

        animation_script.animation_play(spineAnimationState,0, ani_idle, true, anim_speed[0]);
        animation_script.animation_play(spineAnimationState, 1, ani_head_idle[0], true, anim_speed[0]);
        animation_script.animation_play(spineAnimationState, 2, ani_head_idle[1], true, anim_speed[0]);

        //伤害
        atk = 20;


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
        TrackEntry[] currentEntry1 = new TrackEntry[2];
        currentEntry1[0] = spineAnimationState.GetCurrent(1);
        currentEntry1[1] = spineAnimationState.GetCurrent(2);
        float animationTime = currentEntry0.AnimationTime;

        currentEntry0.TimeScale = now_speed * anim_speed[0];
        currentEntry1[0].TimeScale = now_speed * anim_speed[ani_action[0]];
        currentEntry1[1].TimeScale = now_speed * anim_speed[ani_action[1]];

        for (int i = 0; i < 2; i++)
        {
            switch (ani_action[i])
            {
                case 0:
                    if (ani_time_now[i] <= 0)
                    {
                        bool b = false;
                        Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
                        Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0);
                        if (i == 0)
                            b = collision_script.scr_collision_line_justify(transform.position, new Vector3(float.MaxValue, transform.position.y), true,_buffer, layer_mask, funcp, funcz, -2, gameObject)[0];
                        else if (i == 1)
                            b = collision_script.scr_collision_line_justify(transform.position, new Vector3(float.MinValue, transform.position.y), true, _buffer, layer_mask, funcp, funcz, -2, gameObject)[0];
                        if (b)
                        {
                            if (is_fight[i])
                            {
                                ani_action[i] = 1;
                                animation_script.animation_play(spineAnimationState, i+1, ani_fight[i], false, anim_speed[ani_action[i]]);
                            }
                            else
                            {
                                ani_time_now[i] = Mathf.Max(ani_time_now[i], UnityEngine.Random.Range(0, ani_time[i]));
                                is_fight[i] = true;
                            }
                        }
                        else
                        {
                            is_fight[i] = false;
                        }
                    }
                    else
                    {
                        ani_time_now[i] -= Time.deltaTime * now_speed;
                    }
                    break;
                case 1:
                    if (currentEntry1[i].IsComplete)
                    {
                        ani_action[i] = 0;
                        animation_script.animation_play(spineAnimationState, i + 1, ani_head_idle[i], true, anim_speed[ani_action[i]], animationTime);
                        ani_time_now[i] = ani_time[i];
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
    private void HandleAnimationStateEvent(TrackEntry trackEntry, Spine.Event e)
    {
        bool eventMatch;
        //bool eventMatch = string.Equals(e.Data.Name, eventName, System.StringComparison.Ordinal); // Testing recommendation: String compare.
        eventMatch = (eventfrontData == e.Data); // Performance recommendation: Match cached reference instead of string.
        if (eventMatch && now_speed > 0)
        {
            Play();
        }

        eventMatch = (eventhindData == e.Data); // Performance recommendation: Match cached reference instead of string.
        if (eventMatch && now_speed > 0)
        {
            Play2();
        }
    }
    private void Play()
    {
        GameWorld.sound_play(fight_sound[UnityEngine.Random.Range(0, fight_sound.Length)]);
        bullet_pool.create<Event_bean>(obj_bean, transform.position + new Vector3(0.3f,0,0), Quaternion.identity, item =>
        {
            item.moveSpeed = 3.6f;
            item.atk = atk;
            item.obj_self = this;
            item.dy = bullet_dy + main.localPosition.y;
        }, null);
    }
    private void Play2()
    {
        GameWorld.sound_play(fight_sound[UnityEngine.Random.Range(0, fight_sound.Length)]);
        bullet_pool.create<Event_bean>(obj_bean, transform.position - new Vector3(0.3f, 0, 0), Quaternion.identity, item =>
        {
            item.moveSpeed = 3.6f;
            item.moveRotation = new Vector3(-1, 0);
            item.atk = atk;
            item.obj_self = this;
            item.dy = bullet_dy + main.localPosition.y;
        }, null);
    }
}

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

public class Event_yangtao : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_star;
    [SerializeField] private AudioClip[] fight_sound;

    [SpineAnimation]
    public string ani_idle;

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
    public float ani_time = 0.9f;
    
    public Vector2 random_ani_time = new Vector2(0.4f, 0.9f);
    private float ani_time_now;

    private float atk;

    private bool is_fight;

    private float[] dir = new float[5];
    private Vector3[] offset = new Vector3[5];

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
        ani_time = 0.8f;
        ani_time_now = UnityEngine.Random.Range(0, ani_time);

        animation_script.animation_play(spineAnimationState,0, ani_idle, true, anim_speed[0]);

        //伤害
        atk = 20;
        is_fight = false;

        //发射方向
        dir[0] = 30;
        dir[1] = 90;
        dir[2] = 180;
        dir[3] = -90;
        dir[4] = -30;

        offset[0] = new Vector3(0, 0.2f);
        offset[1] = Vector3.zero;
        offset[2] = Vector3.zero;
        offset[3] = Vector3.zero;
        offset[4] = new Vector3(0, 0.2f);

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
                if (ani_time_now <= 0)
                {
                    var is_zombie_appear = false;
                    for (var i = 0; i < 5; i++)
                    {
                        var angle = dir[i] * Mathf.Deg2Rad;
                        Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
                        Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0);
                        if (collision_script.scr_collision_line_justify(transform.position + offset[i], transform.position + offset[i] + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * 100, true,_buffer, layer_mask, funcp, funcz, -2, gameObject)[0])
                        {
                            is_zombie_appear = true;
                            break;
                        }

                    }
                    if(is_zombie_appear)
                    {
                        if (is_fight)
                        {
                            ani_action = 1;
                            animation_script.animation_play(spineAnimationState, 0, ani_fight, false, anim_speed[ani_action]);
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
                    animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);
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
        for (var i = 0; i < 5; i += 1)
        {
            var angle = dir[i] * Mathf.Deg2Rad;
            bullet_pool.create<Event_star>(obj_star, transform.position + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle))*0.08f, Quaternion.identity, item =>
            {
                item.dy = bullet_dy + main.localPosition.y;
                item.moveSpeed = 3.6f;
                item.moveRotation = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle));
                item.atk = atk;
                item.obj_self = this;
            }, null);
        }
    }
}

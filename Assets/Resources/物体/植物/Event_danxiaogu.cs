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


public class Event_danxiaogu : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_baozi;
    [SerializeField] private AudioClip fight_sound;

    [SpineAnimation]
    public string ani_idle;

    [SpineAnimation]
    public string ani_fight;

    [SpineAnimation]
    public string ani_fear;

    [SpineAnimation]
    public string ani_fear_idle;

    [SpineAnimation]
    public string ani_fear_over;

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
    [Header("攻击间隔")]
    public float ani_time = 0.8f;
    
    
    private float ani_time_now;

    [Header("攻击力")]
    public float atk = 20;

    private bool is_fight;
    private bool is_fear;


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
        //                         idle,fight,fear,fear_idle,fear_over,sleep
        anim_speed = new float[] { UnityEngine.Random.Range(0.45f, 0.55f), 1f, 0.3f, 0.5f, 0.3f ,0.5f};

        ani_time_now = UnityEngine.Random.Range(0, ani_time);

        //动画变量
        if (sleep && !no_sleep)
        {
            sleeping.gameObject.SetActive(true);
            ani_action = 5;
            animation_script.animation_play(spineAnimationState, 0, ani_sleep, true, anim_speed[ani_action]);
        }
        else
        {
            sleeping.gameObject.SetActive(false);
            ani_action = 0;
            animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);
        }

        //伤害
        is_fight = false;
        is_fear = false;
        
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
            if (ani_action != 5)
            {
                ani_action = 5;
                animation_script.animation_play(spineAnimationState, 0, ani_sleep, true, anim_speed[ani_action]);
            }
        }
        else
        {
            if (ani_action == 5)
            {
                ani_action = 0;
                animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);
            }
            //攻击	
            List<gongyuan_parent> list = new List<gongyuan_parent>();
            Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.unhit_rank <= 2 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
            Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.unhit_rank <= 2);
            is_fear = collision_script.scr_collision_area_justify(transform.position, new Vector3(global.grass_dx, global.grass_dy) * 1.5f, _buffer, layer_mask, funcp, funcz, "", gameObject);
            if (now_speed > 0)
            {
                switch (ani_action)
                {
                    case 0:
                        if (is_fear)
                        {
                            ani_action = 2;
                            animation_script.animation_play(spineAnimationState, 0, ani_fear, false, anim_speed[ani_action]);
                        }
                        else
                        {
                            Func<plantparent, bool> funcp2 = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
                            Func<zombieparent, bool> funcz2 = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0);
                            if (collision_script.scr_collision_line_justify(transform.position, new Vector3(float.MaxValue, transform.position.y), true,_buffer, layer_mask, funcp, funcz, -2, gameObject)[0])
                            {
                                if (!is_fight)
                                    is_fight = true;
                            }
                            else if (is_fight)
                            {
                                ani_time_now = Mathf.Max(ani_time_now, UnityEngine.Random.Range(0, ani_time));
                                is_fight = false;
                            }

                            if (is_fight)
                                ani_time_now -= now_speed * Time.deltaTime;

                            if (ani_time_now <= 0)
                            {
                                ani_action = 1;
                                animation_script.animation_play(spineAnimationState, 0, ani_fight, false, anim_speed[ani_action]);
                            }
                        }
                        break;
                    case 1:
                        if (currentEntry.TrackTime >= currentEntry.AnimationEnd)
                        {
                            ani_action = 0;
                            animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);
                            ani_time_now = ani_time;
                        }
                        break;
                    case 2:
                        if (currentEntry.TrackTime >= currentEntry.AnimationEnd)
                        {
                            ani_action = 3;
                            animation_script.animation_play(spineAnimationState, 0, ani_fear_idle, true, anim_speed[ani_action]);
                        }
                        break;
                    case 3:
                        if (!is_fear)
                        {
                            ani_action = 4;
                            animation_script.animation_play(spineAnimationState, 0, ani_fear_over, false, anim_speed[ani_action]);
                        }
                        break;
                    case 4:
                        if (currentEntry.TrackTime >= currentEntry.AnimationEnd)
                        {
                            ani_action = 0;
                            animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);
                        }
                        break;
                }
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
        //bool eventMatch = string.Equals(e.Data.Name, eventName, System.StringComparison.Ordinal); // Testing recommendation: String compare.
        bool eventMatch = (eventData == e.Data); // Performance recommendation: Match cached reference instead of string.
        if (eventMatch && now_speed > 0)
        {
            Play();
        }
    }
    private void Play()
    {
        GameWorld.sound_play(fight_sound);
        bullet_pool.create<Event_baozi>(obj_baozi, transform.position + new Vector3(0.3f,0,0), Quaternion.identity, item =>
        {
            item.moveSpeed = 3.6f;
            item.atk = atk;
            item.obj_self = this;
            item.dy = bullet_dy + main.localPosition.y;
        }, null);
    }
}

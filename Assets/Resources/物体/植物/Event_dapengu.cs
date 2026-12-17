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
public class Event_dapengu : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_pao_part;
    [SerializeField] private AudioClip[] fight_sound;
    [SerializeField] private AudioClip peng_sound;

    [SpineAnimation]
    public string ani_idle;

    [SpineAnimation]
    public string ani_fight;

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

        init(false);
        if (!global.fight_data.是否为夜晚)
            sleep = true;
        anim_speed = new float[] { UnityEngine.Random.Range(0.45f, 0.55f), 1f ,0.5f};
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
        ani_time_now = UnityEngine.Random.Range(0, ani_time);
        //动画变量
        if (sleep && !no_sleep)
        {
            sleeping.gameObject.SetActive(true);
            ani_action = 2;
            animation_script.animation_play(spineAnimationState, 0, ani_sleep, true, anim_speed[ani_action]);
        }
        else
        {
            sleeping.gameObject.SetActive(false);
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
        
        eventData = skeletonAnimation.Skeleton.Data.FindEvent(eventName);
        skeletonAnimation.AnimationState.Event += HandleAnimationStateEvent;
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
            if (ani_action != 2)
            {
                ani_action = 2;
                animation_script.animation_play(spineAnimationState, 0, ani_sleep, true, anim_speed[ani_action]);
            }
        }
        else
        {
            switch (ani_action)
            {
                case 0:
                    if (ani_time_now <= 0)
                    {
                        Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
                        Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0);
                        if (collision_script.scr_collision_line_justify(transform.position, transform.position + new Vector3(global.grass_dx * 4.5f, 0),false, _buffer, layer_mask, funcp, funcz, -2, gameObject)[0])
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
                case 2:
                    ani_action = 0;
                    animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);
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
        //bool eventMatch = string.Equals(e.Data.Name, eventName, System.StringComparison.Ordinal); // Testing recommendation: String compare.
        bool eventMatch = (eventData == e.Data); // Performance recommendation: Match cached reference instead of string.
        if (eventMatch && now_speed > 0)
        {
            Play();
        }
    }
    private void Play()
    {
        GameWorld.sound_play(peng_sound);
        Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
        Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0);
        var a = collision_script.scr_collision_line_justify(transform.position, transform.position + new Vector3(global.grass_dx * 4.5f, 0),false, _buffer, layer_mask, funcp, funcz, -2, gameObject, 
            c => p_and_z_script.scr_hurt_calculate(atk, c,this, 0,0,2), c => p_and_z_script.scr_hurt_calculate(atk, c,this, 0, 0, 2))[0];
        if (a)
        {
            GameWorld.sound_play(fight_sound[UnityEngine.Random.Range(0, fight_sound.Length)]);
        }
        global.instance_create<UnitScript>(obj_pao_part, main.position + new Vector3(0.05f, 0.46f), Quaternion.identity, null, o => { global.sorting_set(o, "layer_partical", 0); });
    }
}
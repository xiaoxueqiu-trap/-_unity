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
public class Event_diciwang : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private AudioClip[] fight_sound;
    [SerializeField] private AudioClip[] hit_sound;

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
    public float ani_time = 0.8f;
    
    
    private float ani_time_now;

    private float hp_rank1;
    private float hp_rank2;
    private int rank;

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

        //血量
        hp_rank1 = allhp / 3f * 2f;
        hp_rank2 = allhp / 3f;
        rank = 0;

        anim_speed = new float[] { UnityEngine.Random.Range(0.45f, 0.55f), 0.75f };

        //动画变量
        ani_action = 0;
        ani_time_now = UnityEngine.Random.Range(0, ani_time);

        animation_script.animation_play(spineAnimationState,0, ani_idle, true, anim_speed[0]);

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

        if (hp > hp_rank1 && rank != 0)
        {
            rank = 0;
            skeleton.FindSlot("Spikerock_bigspike3").A = 1;
            skeleton.FindSlot("Spikerock_bigspike2").A = 1;
        }
        else if (hp <= hp_rank1 && hp > hp_rank2 && rank != 1)
        {
            rank = 1;
            skeleton.FindSlot("Spikerock_bigspike3").A = 0;
            skeleton.FindSlot("Spikerock_bigspike2").A = 1;
        }
        else if (hp <= hp_rank2 && rank != 2)
        {
            rank = 2;
            skeleton.FindSlot("Spikerock_bigspike3").A = 0;
            skeleton.FindSlot("Spikerock_bigspike2").A = 0;
        }
        TrackEntry currentEntry = spineAnimationState.GetCurrent(0);
        float animationTime = currentEntry.AnimationTime;

        currentEntry.TimeScale = now_speed * anim_speed[ani_action];
        Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
        Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0);
        if (collision_script.scr_collision_line_justify(transform.position - new Vector3(global.grass_dx * 0.2f, 0), transform.position + new Vector3(global.grass_dx * 0.2f, 0),false, _buffer, layer_mask, funcp, funcz, -2, gameObject)[0])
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

        if (currentEntry.IsComplete && ani_action == 1)
        {
            animation_script.animation_play(spineAnimationState,0, ani_idle, true, anim_speed[0]);
            ani_action = 0;
            ani_time_now = ani_time;
        }

        if (ani_time_now <= 0 && ani_action == 0)
        {
            animation_script.animation_play(spineAnimationState,0, ani_fight, false, anim_speed[1]);
            ani_action = 1;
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
        Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
        Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0);
        var a = collision_script.scr_collision_line_justify(transform.position - new Vector3(global.grass_dx * 0.2f, 0), transform.position + new Vector3(global.grass_dx * 0.2f, 0),false, _buffer, layer_mask, funcp, funcz, -2, gameObject,
            c => p_and_z_script.scr_hurt_calculate(atk, c,this, 0,0,1), c => p_and_z_script.scr_hurt_calculate(atk, c,this, 0,0,1))[0];
        if (a)
        {
            GameWorld.sound_play(hit_sound[UnityEngine.Random.Range(0, hit_sound.Length)]);
        }
    }
}
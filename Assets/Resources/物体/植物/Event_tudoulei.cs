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

public class Event_tudoulei : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_potato_boom;
    [SerializeField] private GameObject obj_dirt_rise;
    [SerializeField] private AudioClip chutu_sound;
    [SerializeField] private AudioClip fight_sound;

    [SpineAnimation]
    public string ani_idle;

    [SpineAnimation]
    public string ani_idle2;

    [SpineAnimation]
    public string ani_chutu;

    [SerializeField] SkeletonAnimation skeletonAnimation;
    
    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    public Spine.AnimationState spineAnimationState;
    public Spine.Skeleton skeleton;
    [SerializeField] private Renderer _renderer;
    
    private MaterialPropertyBlock _propBlock;
    

    private float[] anim_speed;
    private int ani_action;

    [Header("出土时间")]
    public float chutu_time = 15f;
    private float temp_time;

    [Header("伤害")]
    public float atk = 1800;
    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        _propBlock = new MaterialPropertyBlock();
        
        
        spineAnimationState = skeletonAnimation.AnimationState;
        skeleton = skeletonAnimation.Skeleton;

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

        anim_speed = new float[] { 0f, 0.5f, UnityEngine.Random.Range(0.45f, 0.55f) };

        //动画变量
        ani_action = 0;

        animation_script.animation_play(spineAnimationState,0, ani_idle, true, 0);

        temp_time = chutu_time;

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
        switch(ani_action)
        {
            case 0:
                temp_time -= Time.deltaTime * now_speed;
                if(temp_time <= 0)
                {
                    ani_action = 1;
                    animation_script.animation_play(spineAnimationState, 0, ani_chutu, false, anim_speed[ani_action]);
                    global.instance_create<UnitScript>(obj_dirt_rise, main.position, Quaternion.identity, null, o => { global.sorting_set(o, layer_id, -1); });
                    GameWorld.sound_play(chutu_sound);
                }
                break;
            case 1:
                if(currentEntry.IsComplete)
                {
                    ani_action = 2;
                    animation_script.animation_play(spineAnimationState, 0, ani_idle2,true, anim_speed[ani_action]);
                    unhit_rank = 2;
                }
                break;
            case 2:
                if(is_delete_this)
                    break;
                Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 2 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
                Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 2);
                if (collision_script.scr_collision_line_justify(transform.position - new Vector3(global.grass_dx / 2, 0), transform.position + new Vector3(global.grass_dx / 2, 0), false, _buffer, layer_mask, funcp, funcz, -2, gameObject)[0])
                {
                    Play();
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
    private void Play()
    {
        GameWorld.sound_play(fight_sound);
        Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 2 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
        Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 2);
        collision_script.scr_collision_area_justify(transform.position, new Vector3(global.grass_dx * 0.75f, global.grass_dy * 0.2f), _buffer, layer_mask, funcp, funcz, "",gameObject,
            c => p_and_z_script.scr_hurt_calculate(atk, c,this, 0, 2), c => p_and_z_script.scr_hurt_calculate(atk, c,this, 0, 2));

        global.main_camera.shake_camera(0.1f, new Vector4(0.04f, 0.07f, 0f, 0.02f));
        var _layer_id = "layer_fight_line_bullet_" + layer_num.ToString();
        global.instance_create<UnitScript>(obj_potato_boom, main.position, Quaternion.identity, null, o => { global.sorting_set(o, _layer_id, -1); });
        scr_die(is_fuhuo,is_toumin);
    }
}
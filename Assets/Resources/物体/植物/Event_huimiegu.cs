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

public class Event_huimiegu : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_danken;
    [SerializeField] private GameObject obj_huimieguexplosion;
    [SerializeField] private AudioClip launch_sound;
    [SerializeField] private AudioClip fight_sound;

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

    [Header("伤害")]
    public float atk;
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
            //动画变量
            if (sleep && !no_sleep)
            {
                sleeping.gameObject.SetActive(true);
                ani_action = 1;
                animation_script.animation_play(spineAnimationState, 0, ani_sleep, true, anim_speed[ani_action]);
            }
            else
            {
                GameWorld.sound_play(launch_sound);
                temp_unbeatable = true;
                unbeatable = true;
                sleeping.gameObject.SetActive(false);
                ani_action = 0;
                animation_script.animation_play(spineAnimationState, 0, ani_idle, false, anim_speed[ani_action]);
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

    protected override void On_Start_Init()
    {
        base.On_Start_Init();
        anim_speed = new float[] { 1f, 0.7f };

        //动画变量
        if (sleep && !no_sleep)
        {
            sleeping.gameObject.SetActive(true);
            ani_action = 1;
            animation_script.animation_play(spineAnimationState, 0, ani_sleep, true, anim_speed[ani_action]);
        }
        else
        {
            GameWorld.sound_play(launch_sound);
            temp_unbeatable = true;
            unbeatable = true;
            sleeping.gameObject.SetActive(false);
            ani_action = 0;
            animation_script.animation_play(spineAnimationState, 0, ani_idle, false, anim_speed[ani_action]);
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
                ani_action = 1;
                animation_script.animation_play(spineAnimationState, 0, ani_sleep, true, anim_speed[ani_action]);
            }
        }
        else
        {
            if (ani_action == 1)
            {
                GameWorld.sound_play(launch_sound);
                temp_unbeatable = true;
                unbeatable = true;
                ani_action = 0;
                animation_script.animation_play(spineAnimationState, 0, ani_idle, false, anim_speed[ani_action]);
            }
            else
            {
                main_reset_rank[0][3] = 2;
                //抖动
                var shake_x = UnityEngine.Random.Range(-0.01f, 0.01f);
                var shake_y = UnityEngine.Random.Range(-0.02f, 0.02f);
                main_reset_rank[3][1] = 2;
                main_pos[3][1] = new Vector3(shake_x, shake_y);
                if (currentEntry.IsComplete && now_speed > 0)
                {
                    Boom();
                    scr_die(is_fuhuo, is_toumin);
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
    private void Boom()
    {
        GameWorld.sound_play(fight_sound);
        global.main_camera.light_camera(1f, new Color(0.63f, 0.27f, 0.9f,1));
        global.instance_create<UnitScript>(obj_huimieguexplosion, view_pos, Quaternion.identity, null, o => { global.sorting_set(o, global.scr_layer_change_update(transform.position, "bullet"), -1); });
        global.instance_create<Event_danken>(obj_danken, self_transform.position, Quaternion.identity, null, o => { global.sorting_set(o, "layer_shadow", -2); });
        Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.unhit_rank <= 2 && !c.is_delete_this && !is_delete_this);
        Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.unhit_rank <= 2);
        collision_script.scr_collision_area_justify(transform.position, new Vector3(global.grass_dx, global.grass_dy) * 2.5f, _buffer, layer_mask, funcp, funcz,"", gameObject,
        c => c.kill = true, c => p_and_z_script.scr_hurt_calculate(atk, c,this, 0,1));
    }
}
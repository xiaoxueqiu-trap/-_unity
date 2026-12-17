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

public class Event_huobaolajiao : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_jala_fire;
    [SerializeField] private AudioClip launch_sound;
    [SerializeField] private AudioClip fight_sound;

    [SpineAnimation]
    public string ani_idle;

    [SerializeField] SkeletonAnimation skeletonAnimation;
    
    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    public Spine.AnimationState spineAnimationState;
    [SerializeField] private Renderer _renderer;
    
    private MaterialPropertyBlock _propBlock;

    private float anim_speed;

    [Header("伤害")]
    public float atk;
    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        _propBlock = new MaterialPropertyBlock();
        
        spineAnimationState = skeletonAnimation.AnimationState;

        init();
        unbeatable = true;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        if (carddata != null)
        {
            animation_script.animation_play(spineAnimationState,0, ani_idle, false, anim_speed);
            GameWorld.sound_play(launch_sound);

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
        anim_speed = 0.75f;

        //动画变量
        animation_script.animation_play(spineAnimationState,0, ani_idle, false, anim_speed);
        GameWorld.sound_play(launch_sound);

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

        //抖动
        var shake_x = UnityEngine.Random.Range(-0.01f, 0.01f);
        var shake_y = UnityEngine.Random.Range(-0.02f, 0.02f);
        main_reset_rank[3][1] = 2;
        main_pos[3][1] = new Vector3(shake_x, shake_y);

        TrackEntry currentEntry = spineAnimationState.GetCurrent(0);
        float animationTime = currentEntry.AnimationTime;

        currentEntry.TimeScale = now_speed * anim_speed;

        if (currentEntry.IsComplete && now_speed > 0)
        {
            Boom();
            scr_die(is_fuhuo,is_toumin);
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
        global.main_camera.shake_camera(0.1f, new Vector4(0.04f, 0.07f, 0f, 0.02f));
        global.instance_create<UnitScript>(obj_jala_fire, new Vector3(11f,transform.position.y), Quaternion.identity, null, o => { global.sorting_set(o, global.scr_layer_change_update(transform.position, "bullet"), 1); });
        Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.unhit_rank <= 2 && !c.is_delete_this && !is_delete_this);
        Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.unhit_rank <= 2);
        collision_script.scr_collision_line_justify(new Vector3(0f, transform.position.y), new Vector3(11f, transform.position.y),false, _buffer, layer_mask, funcp, funcz, -2,gameObject,
        c => c.kill = true, c => p_and_z_script.scr_hurt_calculate(atk, c,this, 0,1),null,null,false);
    }
}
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

public class Event_shuicao : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject 水草缠绕;
    [SerializeField] private AudioClip fight_sound;
    [SerializeField] private AudioClip inwater_sound;

    [SpineAnimation]
    public string ani_idle;

    [SerializeField] SkeletonAnimation skeletonAnimation;

    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    public Spine.AnimationState spineAnimationState;
    [SerializeField] private Renderer _renderer;

    private MaterialPropertyBlock _propBlock;

    private float anim_speed;

    private gongyuan_parent[] gongyuan = new gongyuan_parent[2];
    [Header("触发时间")]
    public float chanrao_time = 1;
    private float chanrao_temp_time;
    private bool is_chanrao = false;

    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        _propBlock = new MaterialPropertyBlock();

        spineAnimationState = skeletonAnimation.AnimationState;

        init();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        if (carddata != null)
        {
            chanrao_temp_time = chanrao_time;
            is_chanrao = false;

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

        anim_speed = UnityEngine.Random.Range(0.45f, 0.55f);

        //动画变量

        animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed);
        chanrao_temp_time = chanrao_time;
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

        currentEntry.TimeScale = now_speed * anim_speed;

        //绘制
        color_calculate();
        if (_renderer != null)
        {
            _renderer.GetPropertyBlock(_propBlock);
            draw_event(_propBlock);
            _renderer.SetPropertyBlock(_propBlock);
        }

        if (is_delete_this)
            return;

        if (!is_chanrao)
        {
            if (!gongyuan[0])
            {
                Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 2 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
                Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 2 && c is zombie_normal);
                gongyuan = collision_script.scr_collision_line_justify(transform.position - new Vector3(global.grass_dx / 2, 0), transform.position + new Vector3(global.grass_dx / 2, 0), false, _buffer, layer_mask, funcp, funcz, -2, gameObject);
            }

            if (gongyuan[0])
            {
                GameWorld.sound_play(fight_sound);
                global.instance_create<Event_shuicaochanrao>(水草缠绕, gongyuan[0].view_pos, Quaternion.identity, item =>
                {
                    item.layer_num = layer_num;
                    item.gongyuan = gongyuan[0];
                    item.time = chanrao_time;
                }, o => { o.transform.SetParent(gongyuan[0].Main); global.sorting_set(o, "layer_fight_line_bullet_" + grass_script.scr_grass_reversal(0, o.transform.position.y).y, 0); });
                is_chanrao = true;
            }
        }
        else
        {
            chanrao_temp_time -= Time.deltaTime;
            if(chanrao_temp_time <= 0 )
            {
                var str = "layer_fight_line_bullet_" + layer_num.ToString();
                global.instance_create<Event_partical>(global.obj_partical, view_pos, Quaternion.identity, item =>
                {
                    item.Play("水花");
                    item.transform.localScale = Vector3.one * 0.6f;
                }, o => { global.sorting_set(o, str, 0); });
                scr_die(is_fuhuo, is_toumin);
                GameWorld.sound_play(inwater_sound);
            }
        }
    }
}
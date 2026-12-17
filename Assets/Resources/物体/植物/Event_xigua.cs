using NUnit.Framework;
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

public class Event_xigua : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_melom;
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
    public float ani_time = 0.8f;
    
    
    private float ani_time_now;

    private float atk;
    private float scope_atk;

    private bool is_fight;

    private float phigh;

    private gongyuan_parent[] temp_object = new gongyuan_parent[2];

    private float bullet_dx;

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

        //伤害
        atk = 60;
        scope_atk = 20;
        is_fight = false;

        //自身高度
        phigh = 1f;

        bullet_dx = 0.05f;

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
                    Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 1 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
                    Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 1);
                    temp_object = collision_script.scr_collision_line_justify(transform.position, new Vector3(float.MaxValue, transform.position.y),false,_buffer, layer_mask, funcp, funcz, (int)Mathf.Sign(-main.localScale.x), gameObject);
                    if (temp_object[0] != null)
                    {
                        if (is_fight)
                        {
                            animation_script.animation_play(spineAnimationState, 0, ani_fight, false, anim_speed[1]);
                            ani_action = 1;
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
                    animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[0]);
                    ani_action = 0;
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
        bullet_pool.create<Event_melom>(obj_melom, transform.position + new Vector3(bullet_dx, 0), Quaternion.identity, item =>
        {
            item.obj_self = this;
            item.atk = atk;
            item.scope_atk = scope_atk;
            item.is_plant = is_plant;
                var bulletchild = item.main;

                var real_phigh = main.localPosition.y + phigh;
                var g = item.gravity;

                bulletchild.transform.position = transform.position + new Vector3(bullet_dx, real_phigh);

                if (temp_object[0] != null)
                {
                    var temp_zombie = temp_object[0];
                    item.zombie_layer_num = temp_zombie.layer_num;
                    var zsetting = temp_zombie.be_throw_setting;

                    var real_zhigh = temp_zombie.real_throw_vec.y + zsetting.y;

                    item.y_position_offset = - (Vector3)zsetting - temp_zombie.real_throw_vec;

                    var maxhigh = Mathf.Max(real_phigh + 1.6f, real_zhigh + 1.6f);
                    var vspeed = Mathf.Sqrt(Mathf.Abs(2 * g * (maxhigh - real_phigh)));

                    // 2. 计算总飞行时间
                    float discriminant = Mathf.Pow(vspeed, 2) - 2 * g * (real_zhigh - real_phigh);
                    var t_total = (vspeed + Mathf.Sqrt(Mathf.Abs(discriminant))) / g;

                    // 3. 计算初始水平速度
                    var hsp = (temp_zombie.transform.position.x - bullet_dx - transform.position.x + zsetting.x) / t_total - temp_zombie.normal_hsp;
                    item.vsp_shuiping = (temp_zombie.transform.position.y - transform.position.y) / t_total;
                    item.hsp = hsp;
                    item.vsp = vspeed;
                }
                else
                {
                    var real_zhigh = 0;

                    item.y_position_offset = Vector3.zero;

                    var maxhigh = Mathf.Max(real_phigh + 1.6f, real_zhigh + 1.6f);
                    var vspeed = Mathf.Sqrt(Mathf.Abs(2 * g * (maxhigh - real_phigh)));

                    // 2. 计算总飞行时间
                    float discriminant = Mathf.Pow(vspeed, 2) - 2 * g * (real_zhigh - real_phigh);
                    var t_total = (vspeed + Mathf.Sqrt(Mathf.Abs(discriminant))) / g;

                    // 3. 计算初始水平速度
                    var hsp = (global.grass_startx + global.grass_dx * 9 + bullet_dx - transform.position.x) / t_total;

                    item.hsp = hsp;
                    item.vsp = vspeed;
                }
        }, null);

    }
}

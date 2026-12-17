using Spine;
using Spine.Unity;
using Spine.Unity.Examples;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Cryptography;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;
public class Event_maoweicao : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_jianci_bullet;
    [SerializeField] private AudioClip[] fight_sound;

    [SpineAnimation]
    public string ani_idle;

    [SpineAnimation]
    public string ani_fight;

    SkeletonAnimation skeletonAnimation;

    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    
    public Spine.AnimationState spineAnimationState;
    public Spine.Skeleton skeleton;
    private Renderer _renderer;
    
    private MaterialPropertyBlock _propBlock;

    private float[] anim_speed;
    private int ani_action;
    [Header("攻击间隔")]
    public float ani_time = 0.8f;
    
    private float ani_time_now;

    private float atk;

    private bool is_fight;

    private int rank = 0;

    private gongyuan_parent gongyuan;

    Spine.EventData eventData;
    [SpineEvent(dataField: "skeletonAnimation", fallbackToTextField: true)]
    public string eventName;
    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        main = transform.GetChild(0);
        main_child = main.GetChild(0);
        sorting_group = main.GetComponent<SortingGroup>();
        _propBlock = new MaterialPropertyBlock();
        
        _renderer = main_child.GetComponent<MeshRenderer>();
        skeletonAnimation = main_child.GetComponent<SkeletonAnimation>();
        
        spineAnimationState = skeletonAnimation.AnimationState;
        skeleton = skeletonAnimation.Skeleton;

        eventData = skeletonAnimation.Skeleton.Data.FindEvent(eventName);
        skeletonAnimation.AnimationState.Event += HandleAnimationStateEvent;
        
        init();
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        anim_speed = new float[] { UnityEngine.Random.Range(0.45f, 0.55f), 1.2f };

        //动画变量
        ani_action = 0;
        ani_time_now = UnityEngine.Random.Range(0, ani_time);

        animation_script.animation_play(spineAnimationState,0, ani_idle, true, anim_speed[ani_action]);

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
                    if (!gongyuan)
                    {
                        Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.unhit_rank <= 0 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
                        Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.unhit_rank <= 0);
                        gongyuan = collision_script.scr_collision_all_justify(funcp, funcz, (int)Mathf.Sign(main.localScale.x), gameObject);
                    }
                    else
                    {
                        if (gongyuan.boxcollider == null)
                            gongyuan = null;
                        else if (!gongyuan.boxcollider.enabled)
                            gongyuan = null;
                    }

                    if (gongyuan)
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
                    if(rank < 1)
                    {
                        animation_script.animation_play(spineAnimationState, 0, ani_fight, false, anim_speed[ani_action]);
                        rank++;
                    }
                    else
                    {
                        ani_action = 0;
                        animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);
                        ani_time_now = ani_time;
                        rank = 0;
                    }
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
        GameWorld.Instance.sound_play(fight_sound[UnityEngine.Random.Range(0, fight_sound.Length)]);
        var bullet = global.instance_create(obj_jianci_bullet, transform.position + new Vector3(0.3f,0,0), Quaternion.identity, "layer_shadow", 0);
        var bulletmask = bullet.transform.GetComponent<Event_jianci_bullet>();
        bulletmask.is_track = true;
        bulletmask.target = gongyuan;
        bulletmask.is_fly_bullet = true;
        bulletmask.atk = atk;
        bulletmask.obj_self = this;
        bulletmask.dy = bullet_dy + main.localPosition.y;
        bulletmask.Start_Init();
    }
}

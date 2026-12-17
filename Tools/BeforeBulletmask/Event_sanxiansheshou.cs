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
public class Event_sanxiansheshou : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_bean;
    [SerializeField] private AudioClip[] fight_sound;

    [SpineAnimation]
    public string ani_idle;

    [SpineAnimation]
    public string[] ani_head_idle;

    [SpineAnimation]
    public string[] ani_fight;

    SkeletonAnimation skeletonAnimation;

    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    
    public Spine.AnimationState spineAnimationState;
    public Spine.Skeleton skeleton;
    private Renderer _renderer;
    
    private MaterialPropertyBlock _propBlock;

    private float[] anim_speed;
    private int ani_action;
    [Header("攻击间隔")]
    public float ani_time = 0.9f;
    
    public Vector2 random_ani_time = new Vector2(0.4f, 0.9f);

    private float ani_time_now = 0;

    private float atk;

    private bool is_fight;



    private Vector2 no_fight;

    Spine.EventData eventfight1Data;
    Spine.EventData eventfightata;
    Spine.EventData eventfight3Data;

    [SpineEvent(dataField: "skeletonAnimation", fallbackToTextField: true)]
    public string eventfight1Name;
    [SpineEvent(dataField: "skeletonAnimation", fallbackToTextField: true)]
    public string eventfight2Name;
    [SpineEvent(dataField: "skeletonAnimation", fallbackToTextField: true)]
    public string eventfight3Name;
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
        
        eventfight1Data = skeletonAnimation.Skeleton.Data.FindEvent(eventfight1Name);
        eventfightata = skeletonAnimation.Skeleton.Data.FindEvent(eventfight2Name);
        eventfight3Data = skeletonAnimation.Skeleton.Data.FindEvent(eventfight3Name);
        skeletonAnimation.AnimationState.Event += HandleAnimationStateEvent;

        init();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        
        //                    (idle,head_idle,head_idle2,head_idle3),(fight,fight2,fight3)
        anim_speed = new float[] { UnityEngine.Random.Range(0.55f, 0.65f), 1f };

        //动画变量
        ani_action = 0;

        ani_time_now = UnityEngine.Random.Range(0, ani_time);

        is_fight = false;

        animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);
        for (int i = 0; i < 3; i++)
        {
            animation_script.animation_play(spineAnimationState, i+1, ani_head_idle[i], true, anim_speed[ani_action]);
        }

        //伤害
        atk = 20;
        

        no_fight = new Vector2(grass_script.scr_grass(0,1).y, grass_script.scr_grass(0, 5+global.本关行数).y);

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
        TrackEntry[] currentEntry1 = new TrackEntry[3] { spineAnimationState.GetCurrent(1), spineAnimationState.GetCurrent(2) , spineAnimationState.GetCurrent(3) };
        float animationTime = currentEntry.AnimationTime;

        currentEntry.TimeScale = now_speed * anim_speed[0];
        for (int i = 0; i < 3; i++)
        {
            currentEntry1[i].TimeScale = now_speed * anim_speed[ani_action];
        }

        switch (ani_action)
        {
            case 0:
                if (ani_time_now <= 0)
                {
                    Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
                    Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0);
                    if (collision_script.scr_collision_line_justify(transform.position, new Vector3(float.MaxValue, transform.position.y), true,_buffer, layer_mask, funcp, funcz, -2, gameObject)[0]
                        || collision_script.scr_collision_line_justify(transform.position + new Vector3(0, global.grass_dy), new Vector3(11, transform.position.y + global.grass_dy), true, _buffer, layer_mask, funcp, funcz, -2, gameObject)[0]
                        || collision_script.scr_collision_line_justify(transform.position - new Vector3(0, global.grass_dy), new Vector3(11, transform.position.y - global.grass_dy), true, _buffer, layer_mask, funcp, funcz, -2, gameObject)[0])
                    {
                        if (is_fight)
                        {
                            for (int i = 0; i < 3; i++)
                            {
                                if ((i == 0 && transform.position.y == no_fight.x) || (i == 2 && transform.position.y == no_fight.y))
                                {
                                    continue;
                                }
                                animation_script.animation_play(spineAnimationState, i + 1, ani_fight[i], false, anim_speed[1]);
                            }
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
                if (currentEntry1[1].IsComplete)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        if ((i == 0 && transform.position.y == no_fight.x) || (i == 2 && transform.position.y == no_fight.y))
                        {
                            continue;
                        }
                        animation_script.animation_play(spineAnimationState, i + 1, ani_head_idle[i], true, anim_speed[0], animationTime);
                    }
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
        bool eventMatch;
        //bool eventMatch = string.Equals(e.Data.Name, eventName, System.StringComparison.Ordinal); // Testing recommendation: String compare.
        eventMatch = (eventfight1Data == e.Data); // Performance recommendation: Match cached reference instead of string.
        if (eventMatch && now_speed > 0)
        {
            Play();
        }

        eventMatch = (eventfightata == e.Data); // Performance recommendation: Match cached reference instead of string.
        if (eventMatch && now_speed > 0)
        {
            Play2();
        }

        eventMatch = (eventfight3Data == e.Data); // Performance recommendation: Match cached reference instead of string.
        if (eventMatch && now_speed > 0)
        {
            Play3();
        }
    }
    private void Play()
    {
        var pos = transform.position + new Vector3(0.3f, 0, 0) + new Vector3(0, global.grass_dy);
        var bullet = global.instance_create(obj_bean, pos, Quaternion.identity, "layer_shadow", 0);
        var bulletmask = bullet.transform.GetComponent<Event_bean>();
        bulletmask.moveSpeed = 3.6f;
        bulletmask.atk = atk;
        bulletmask.obj_self = this;
        bulletmask.dy = bullet_dy + main.localPosition.y;
        bulletmask.move_offset = new Vector3(0, -global.grass_dy, 0);
        bulletmask.move_speed = 2f;
        bulletmask.move_accelerate = 2f;
        bulletmask.move_dir = 1;
        bulletmask.Start_Init();
    }
    private void Play2()
    {
        var bullet = global.instance_create(obj_bean, transform.position + new Vector3(0.3f, 0, 0), Quaternion.identity, "layer_shadow", 0);
        var bulletmask = bullet.transform.GetComponent<Event_bean>();
        bulletmask.moveSpeed = 3.6f;
        bulletmask.atk = atk;
        bulletmask.obj_self = this;
        bulletmask.dy = bullet_dy + main.localPosition.y;
        bulletmask.Start_Init();
    }

    private void Play3()
    {
        GameWorld.Instance.sound_play(fight_sound[UnityEngine.Random.Range(0, fight_sound.Length)]);
        var pos = transform.position + new Vector3(0.3f, 0, 0) - new Vector3(0, global.grass_dy);
        var bullet = global.instance_create(obj_bean,pos , Quaternion.identity, "layer_shadow", 0);
        var bulletmask = bullet.transform.GetComponent<Event_bean>();
        bulletmask.moveSpeed = 3.6f;
        bulletmask.atk = atk;
        bulletmask.obj_self = this;
        bulletmask.dy = bullet_dy + main.localPosition.y;
        bulletmask.move_offset = new Vector3(0, global.grass_dy, 0);
        bulletmask.move_speed = 2f;
        bulletmask.move_accelerate = 2f;
        bulletmask.move_dir = -1;
        bulletmask.Start_Init();
    }
}

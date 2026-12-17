using Spine;
using Spine.Unity;
using System;
using UnityEngine;
using UnityEngine.Rendering;


public class Event_xianrenzhang : plantparent
{
    [Header("预制体引用")]
    public GameObject obj_jianci_bullet;
    [SerializeField] private AudioClip[] fight_sound;
    [SerializeField] private AudioClip grow_sound;

    [SpineAnimation]
    public string ani_idle;

    [SpineAnimation]
    public string ani_fight;

    [SpineAnimation]
    public string ani_rise;

    [SpineAnimation]
    public string ani_high_idle;

    [SpineAnimation]
    public string ani_high_fight;

    [SpineAnimation]
    public string ani_down;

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
    [Header("子弹偏移dy2")]
    public float bullet_dy2 = 1.2f;
    
    
    private float ani_time_now;

    private float atk;

    private bool is_fight;
    private int rank;
    private bool is_rise;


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

        //                         idle,fight,rise,rise_idle,rise_fight,down
        anim_speed = new float[] { UnityEngine.Random.Range(0.45f, 0.55f), 1f, 0.5f, UnityEngine.Random.Range(0.45f, 0.55f), 1f, 0.5f };

        //动画变量
        ani_action = 0;
        rank = 0;
        ani_time_now = UnityEngine.Random.Range(0, ani_time);

        animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[0]);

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

        TrackEntry currentEntry = spineAnimationState.GetCurrent(0);
        float animationTime = currentEntry.AnimationTime;

        currentEntry.TimeScale = now_speed * anim_speed[ani_action];

        switch (rank)
        {
            case 0:
                Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.unhit_rank <= 0 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
                Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.unhit_rank <= 0);
                Func<plantparent, bool> funcp2 = c => (c.is_fly > 0);
                Func<zombieparent, bool> funcz2 = c => (c.is_fly > 0);
                var b = collision_script.scr_collision_line_justify(transform.position, new Vector3(float.MaxValue, transform.position.y),true, _buffer, layer_mask, funcp, funcz, -2, gameObject,null,null,funcp2,funcz2);
                if (b[1])
                    is_rise= true;
                else
                    is_rise = false;
                    

                if (is_rise && ani_action == 0)
                {
                    rank = 1;
                    GameWorld.sound_play(grow_sound);
                    ani_action = 2;
                    animation_script.animation_play(spineAnimationState, 0, ani_rise, false, anim_speed[ani_action]);
                }
                else if (!is_rise && ani_action == 3)
                {
                    rank = 1;
                    ani_action = 5;
                    animation_script.animation_play(spineAnimationState, 0, ani_down, false, anim_speed[ani_action]);
                }
                else
                {
                    if (ani_time_now <= 0)
                    {
                        if (b[0])
                        {
                            if (is_fight)
                            {
                                rank = 1;
                                if (ani_action == 0)
                                {
                                    ani_action = 1;
                                    animation_script.animation_play(spineAnimationState, 0, ani_fight, false, anim_speed[ani_action]);
                                }
                                else if (ani_action == 3)
                                {
                                    ani_action = 4;
                                    animation_script.animation_play(spineAnimationState, 0, ani_high_fight, false, anim_speed[ani_action]);
                                }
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
                }
                break;
            case 1:
                if (currentEntry.TrackTime >= currentEntry.AnimationEnd)
                {
                    switch (ani_action)
                    {
                        case 1:
                            ani_action = 0;
                            animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);
                            ani_time_now = ani_time;
                            break;
                        case 2:
                            ani_action = 3;
                            animation_script.animation_play(spineAnimationState, 0, ani_high_idle, true, anim_speed[ani_action]);
                            break;
                        case 4:
                            ani_action = 3;
                            animation_script.animation_play(spineAnimationState, 0, ani_high_idle, true, anim_speed[ani_action]);
                            ani_time_now = ani_time;
                            break;
                        case 5:
                            ani_action = 0;
                            animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);
                            break;
                    }
                    rank = 0;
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
        bullet_pool.create<Event_jianci_bullet>(obj_jianci_bullet, transform.position + new Vector3(0.3f, 0, 0), Quaternion.identity, item =>
        {
            item.moveSpeed = 3.6f;
            item.atk = atk;
            item.obj_self = this;
            if (is_rise)
            {
                item.dy = bullet_dy2 + main.localPosition.y;
                item.is_fly = 1;
            }
            else
            {
                item.dy = bullet_dy + main.localPosition.y;
            }
        }, null);
    }
}

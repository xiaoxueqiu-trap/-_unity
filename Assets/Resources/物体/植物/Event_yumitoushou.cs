using Spine;
using Spine.Unity;
using Spine.Unity.Examples;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;
public class Event_yumitoushou : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_butter;
    [SerializeField] private GameObject obj_corn;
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

    [Header("玉米粒攻击力")]
    public float corn_atk = 20;
    [Header("黄油攻击力")]
    public float butter_atk = 40;

    private bool is_fight;

    private float phigh;

    private gongyuan_parent[] temp_object = new gongyuan_parent[2];

    private float bullet_dx;
    [Header("黄油概率")]
    [Range(0f, 1f)]
    public float bullet_random;
    private bool is_butter_bullet= false;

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
        is_fight = false;

        //自身高度
        phigh = 1.2f;

        bullet_dx = 0.08f;

        bullet_set(false);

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
                    temp_object = collision_script.scr_collision_line_justify(transform.position, new Vector3(float.MaxValue, transform.position.y), false,_buffer, layer_mask, funcp, funcz, (int)Mathf.Sign(-main.localScale.x), gameObject);
                    if (temp_object[0] != null)
                    {
                        if (is_fight)
                        {
                            animation_script.animation_play(spineAnimationState, 0, ani_fight, false, anim_speed[1]);
                            is_butter_bullet = UnityEngine.Random.Range(0f, 1f) <= bullet_random;
                            bullet_set(is_butter_bullet);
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
                    bullet_set(false);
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
        var bullet_prefab = is_butter_bullet ? obj_butter : obj_corn;
        var bullet_atk = is_butter_bullet ? butter_atk : corn_atk;

        bullet_pool.create<throwbulletparent>(bullet_prefab, transform.position + new Vector3(bullet_dx, 0), Quaternion.identity, item =>
        {
            item.atk = bullet_atk;
            item.obj_self = this;

            var bulletchild = item.main;
            var real_phigh = main.localPosition.y + phigh;
            var g = item.gravity;

            bulletchild.transform.position = transform.position + new Vector3(bullet_dx, real_phigh);

            item.is_plant = is_plant;

            if (temp_object[0] != null)
            {
                var temp_zombie = temp_object[0];
                item.zombie_layer_num = temp_zombie.layer_num;
                var zsetting = temp_zombie.be_throw_setting;

                var real_zhigh = temp_zombie.real_throw_vec.y + zsetting.y;

                item.y_position_offset = -(Vector3)zsetting - temp_zombie.real_throw_vec;

                var maxhigh = Mathf.Max(real_phigh + 1.6f, real_zhigh + 1.6f);
                var vspeed = Mathf.Sqrt(Mathf.Abs(2 * g * (maxhigh - real_phigh)));

                float discriminant = Mathf.Pow(vspeed, 2) - 2 * g * (real_zhigh - real_phigh);
                var t_total = (vspeed + Mathf.Sqrt(Mathf.Abs(discriminant))) / g;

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

                float discriminant = Mathf.Pow(vspeed, 2) - 2 * g * (real_zhigh - real_phigh);
                var t_total = (vspeed + Mathf.Sqrt(Mathf.Abs(discriminant))) / g;

                var hsp = (global.grass_startx + global.grass_dx * 9 + bullet_dx - transform.position.x) / t_total;

                item.hsp = hsp;
                item.vsp = vspeed;
            }
        }, null);

    }

    void bullet_set(bool is_butter_bullet)
    {
        if(is_butter_bullet)
        {
            skeleton.FindSlot("Cornpult_butter").A = 1;
            skeleton.FindSlot("Cornpult_kernal").A = 0;
        }
        else
        {
            skeleton.FindSlot("Cornpult_butter").A = 0;
            skeleton.FindSlot("Cornpult_kernal").A = 1;
        }
    }
}

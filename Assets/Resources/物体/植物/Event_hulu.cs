using Spine;
using Spine.Unity;
using Spine.Unity.Examples;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class Event_hulu : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_imitate_part;
    [SerializeField] private AudioClip[] fight_sound;

    [SpineAnimation]
    public string ani_idle;

    [SpineAnimation]
    public string ani_zhuan;

    [SerializeField] SkeletonAnimation skeletonAnimation;
    
    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    public Spine.AnimationState spineAnimationState;
    public Spine.Skeleton skeleton;
    [SerializeField] private Renderer _renderer;
    
    private MaterialPropertyBlock _propBlock;

    private float[] anim_speed;
    private int ani_action;

    public Zombie_data zombie_data;
    [Header("待机时间")]
    public float idle_time = 2;
    [Header("旋转时间")]
    public float zhuan_time = 2;
    private float temp_time;
    private bool is_part = false;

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
            //动画变量
            ani_action = 0;
            temp_time = idle_time;
            animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);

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
        anim_speed = new float[] { 0.5f, 0.5f };

        //动画变量
        ani_action = 0;
        temp_time = idle_time;
        animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);

        //绘制
        color_calculate();
        if (_renderer != null)
        {
            _renderer.GetPropertyBlock(_propBlock);
            draw_event(_propBlock);
            _renderer.SetPropertyBlock(_propBlock);
        }
    
        plant_self_card = zombie_data.僵尸卡图;
        plant_self_obj = zombie_data.僵尸实例;
        temp_unbeatable = now_speed != 0 && (unbeatable || unbeatable_time > 0);
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        TrackEntry currentEntry = spineAnimationState.GetCurrent(0);
        float animationTime = currentEntry.AnimationTime;

        currentEntry.TimeScale = now_speed * anim_speed[ani_action];

        if (is_delete_this)
            return;

        switch (ani_action)
        {
            case 0:
                temp_time -= Time.deltaTime;
                if (temp_time <= 0)
                {
                    ani_action = 1;
                    temp_time = zhuan_time;
                    animation_script.animation_play(spineAnimationState, 0, ani_zhuan, true, anim_speed[ani_action]);
                }
                break;
            case 1:
                temp_time -= Time.deltaTime;
                if(temp_time <= 0.1f && !is_part)
                {
                    is_part = true;
                    
                }
                if (temp_time <= 0)
                {
                    GameWorld.sound_play(fight_sound[UnityEngine.Random.Range(0, fight_sound.Length)]);
                    var str = "layer_fight_line_bullet_" + layer_num.ToString();
                    global.instance_create<UnitScript>(obj_imitate_part, main.position + new Vector3(0, 0.2f, 0), Quaternion.identity, null, o => { global.sorting_set(o, str, 1); });
                    p_and_z_script.scr_zombie_create(zombie_data, null, transform.position.x, layer_num,true,true,zombie_data.模仿灰色倍率);
                    scr_die(is_fuhuo,is_toumin);
                }
                break ;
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
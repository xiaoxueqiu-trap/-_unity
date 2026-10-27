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

public class Event_mofangzhe : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_imitate_part;
    [SerializeField] private AudioClip[] fight_sound;

    [SpineAnimation]
    public string ani_idle;

    [SpineAnimation]
    public string ani_zhuan;

    SkeletonAnimation skeletonAnimation;
    
    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    public Spine.AnimationState spineAnimationState;
    public Spine.Skeleton skeleton;
    private Renderer _renderer;
    
    private MaterialPropertyBlock _propBlock;

    public bool is_sleep = false;
    public bool use_sleep = false;
    private float[] anim_speed;
    private int ani_action;

    public Card_data card_data;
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
        main = transform.GetChild(0);
        main_child = main.GetChild(0);
        sorting_group = main.GetComponent<SortingGroup>();
        _propBlock = new MaterialPropertyBlock();
        
        _renderer = main_child.GetComponent<MeshRenderer>();
        skeletonAnimation = main_child.GetComponent<SkeletonAnimation>();
        
        spineAnimationState = skeletonAnimation.AnimationState;
        skeleton = skeletonAnimation.Skeleton;

        init();
    }
    protected override void Start()
    {
        base.Start();

        anim_speed = new float[] { 0.5f, 1f };

        //动画变量
        ani_action = 0;
        temp_time = idle_time;
        animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);

        plant_self_card = card_data.图案;
        plant_self_obj = card_data.对应实例;
        种类 = card_data.植物类型;
        名称 = "模仿者";
        水生 = card_data.水上植物;
        瓦片 = card_data.瓦片上植物;
        模仿灰色倍率 = card_data.模仿灰色倍率;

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
                    GameWorld.Instance.sound_play(fight_sound[UnityEngine.Random.Range(0, fight_sound.Length)]);
                    var str = "layer_fight_line_bullet_" + layer_num.ToString();
                    global.instance_create(obj_imitate_part, main.position + new Vector3(0, 0.2f, 0), Quaternion.identity, str, 1);
                    var a = Instantiate(plant_self_obj, transform.position, Quaternion.identity).GetComponent<plantparent>();
                    a.plant_self_card = card_data.图案;
                    a.plant_self_obj = card_data.对应实例;
                    a.种类 = card_data.植物类型;
                    a.名称 = card_data.植物名字;
                    a.水生 = card_data.水上植物;
                    a.瓦片 = card_data.瓦片上植物;
                    a.模仿灰色倍率 = card_data.模仿灰色倍率;
                    a.imitate = true;
                    if (use_sleep)
                        a.sleep = is_sleep;
                    Destroy(gameObject);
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
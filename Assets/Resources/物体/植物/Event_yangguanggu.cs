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

public class Event_yangguanggu : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_sun;
    [SerializeField] private AudioClip[] fight_sound;
    [SerializeField] private AudioClip grow_sound;

    [Header("生长时间")]
    public float grow_time = 20f;
    [SpineAnimation]
    public string ani_sleep;

    [SpineAnimation]
    public string ani_idle;

    [SpineAnimation]
    public string ani_grow;

    [SpineAnimation]
    public string ani_bigidle;

    [SpineAnimation]
    public string ani_bigsleep;

    [SerializeField] SkeletonAnimation skeletonAnimation;
    
    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    public Spine.AnimationState spineAnimationState;
    public Spine.Skeleton skeleton;
    [SerializeField] private Renderer _renderer;
    
    private MaterialPropertyBlock _propBlock;

    private float[] anim_speed;
    private int ani_action;

    //生产阳光
    private float create_alltime;
    private float create_time;
    private bool create_sun;
    private float create_sun_alpha_change;
    private float create_sun_alpha;
    private bool is_make_stuff;
    private int grow_rank;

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
        float random_num = UnityEngine.Random.Range(0.45f, 0.55f);
        //                        idle, sleep, grow, bigidle, bigsleep
        anim_speed = new float[] { random_num, 0.5f ,0.75f,random_num,0.5f};
        grow_rank = 0;
        //动画变量
        if (sleep && !no_sleep)
        {
            sleeping.gameObject.SetActive(true);
            if(grow_rank == 2)
            {
                ani_action = 4;
                animation_script.animation_play(spineAnimationState, 0, ani_bigsleep, true, anim_speed[ani_action]);
            }
            else
            {
                ani_action = 1;
                animation_script.animation_play(spineAnimationState, 0, ani_sleep, true, anim_speed[ani_action]);
            }
            
        }
        else
        {
            sleeping.gameObject.SetActive(false);
            if (grow_rank == 2)
            {
                ani_action = 3;
                animation_script.animation_play(spineAnimationState, 0, ani_bigidle, true, anim_speed[ani_action]);
            }
            else
            {
                ani_action = 0;
                animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);
            }
        }

        //生产阳光
        create_alltime = UnityEngine.Random.Range(15f, 18f);
        create_time = UnityEngine.Random.Range(4f, 12f);
        create_sun = false;
        create_sun_alpha_change = 0;
        create_sun_alpha = 0;
        if(global.fight_data.本关模式 == Fight_data.mood.传送带)
            is_make_stuff = false;
        else
            is_make_stuff = true;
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

        if (ani_action != 2)
        {
            //动画变量
            if (sleep && !no_sleep)
            {
                if (grow_rank == 2)
                {
                    if (ani_action != 4)
                    {
                        ani_action = 4;
                        animation_script.animation_play(spineAnimationState, 0, ani_bigsleep, true, anim_speed[ani_action]);
                        sleeping.gameObject.SetActive(true);
                    }
                }
                else
                {
                    if (ani_action != 1)
                    {
                        ani_action = 1;
                        animation_script.animation_play(spineAnimationState, 0, ani_sleep, true, anim_speed[ani_action]);
                        sleeping.gameObject.SetActive(true);
                    }
                }
            }
            else
            {
                if (grow_rank == 2)
                {
                    if (ani_action != 3)
                    {
                        ani_action = 3;
                        animation_script.animation_play(spineAnimationState, 0, ani_bigidle, true, anim_speed[ani_action]);
                        sleeping.gameObject.SetActive(false);
                    }
                }
                else
                {
                    if (ani_action != 0)
                    {
                        ani_action = 0;
                        animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);
                        sleeping.gameObject.SetActive(false);
                    }
                }
            }
        }

        if (now_speed > 0 && (!sleep || no_sleep))
        {
            if (grow_rank == 0)
                grow_time -= Time.deltaTime;
            //生产阳光
            if (create_sun)
            {
                if (is_make_stuff)
                {
                    if (create_sun_alpha_change == 1)
                    {
                        if (create_sun_alpha < 1)
                            create_sun_alpha += 1 * Time.deltaTime;
                        else
                        {
                            create_sun_alpha = 1;
                            create_sun_alpha_change = -1;
                            GameWorld.sound_play(fight_sound[UnityEngine.Random.Range(0, fight_sound.Length)]);
                            if (grow_rank == 2)
                                global.instance_create<Event_sun>(obj_sun, main.position + new Vector3(0, 0.2f), Quaternion.identity);
                            else
                            {
                                global.instance_create<Event_sun>(obj_sun, main.position + new Vector3(0, 0.1f), Quaternion.identity, item =>
                                {
                                    item.sun_count = 25;
                                    item.self_transform.localScale = Vector3.one * 0.3f;
                                });
                            }
                            
                        }
                    }

                    if (create_sun_alpha_change == -1)
                    {
                        if (create_sun_alpha > 0)
                            create_sun_alpha -= 1 * Time.deltaTime;
                        else
                        {
                            create_sun_alpha = 0;
                            create_sun_alpha_change = 0;
                            create_sun = false;
                            create_time = create_alltime;
                        }
                    }
                }
            }
            else
            {
                switch(grow_rank)
                {
                    case 0:
                        if (grow_time <= 0)
                        {
                            grow_rank = 1;
                            ani_action = 2;
                            animation_script.animation_play(spineAnimationState, 0, ani_grow, false, anim_speed[ani_action]);
                            GameWorld.sound_play(grow_sound);
                            return;
                        }
                        break;
                    case 1:
                        if (currentEntry.IsComplete)
                        {
                            grow_rank = 2;
                            ani_action = 3;
                            animation_script.animation_play(spineAnimationState, 0, ani_bigidle, true, anim_speed[ani_action]);
                        }
                        break;
                }
                
                if (is_make_stuff && grow_rank != 1)
                {
                    if (create_time <= 0)
                    {
                        create_sun = true;
                        create_sun_alpha_change = 1;
                    }
                    else
                        create_time -= Time.deltaTime * now_speed;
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
    protected override void draw_event(MaterialPropertyBlock _propBlock)
    {
        // 设置强度值
        _propBlock.SetFloat("Intensity", 1 + Mathf.Max(white_alpha, create_sun_alpha));

        _propBlock.SetFloat("RedMult", tempcolor.r);
        _propBlock.SetFloat("GreenMult", tempcolor.g);
        _propBlock.SetFloat("BlueMult", tempcolor.b);

        //时停：所有植物降饱和（灰度），优先级最高
        if (global.is_shiting > 0)
        {
            _propBlock.SetFloat("_isGray", 1);
            _propBlock.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));
            _propBlock.SetFloat("_Grayscale", 1);
            _propBlock.SetFloat("GrayIntensity", 1);
            _propBlock.SetFloat("_RValue", 0.299f);
            _propBlock.SetFloat("_GValue", 0.587f);
            _propBlock.SetFloat("_BValue", 0.114f);
        }
        //梦幻
        else if (imitate)
        {
            _propBlock.SetFloat("_isGray", 1);
            _propBlock.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));
            _propBlock.SetFloat("_Grayscale", carddata.模仿灰色倍率.x);
            _propBlock.SetFloat("GrayIntensity", carddata.模仿灰色倍率.y);
            _propBlock.SetFloat("_RValue", 0.7f);
            _propBlock.SetFloat("_GValue", 0.7f);
            _propBlock.SetFloat("_BValue", 0.2f);
        }
        else if (longqiujun_skill)
        {
            _propBlock.SetVector("_GrayColor", new Vector4(0.82f, 0.41f, 0.82f, 1));
            _propBlock.SetFloat("_isGray", 1);
            _propBlock.SetFloat("_Grayscale", 1);
            _propBlock.SetFloat("GrayIntensity", 1);
            _propBlock.SetFloat("_RValue", 0.7f);
            _propBlock.SetFloat("_GValue", 0.7f);
            _propBlock.SetFloat("_BValue", 0.2f);
        }
        else
            _propBlock.SetFloat("_isGray", 0);
        //半边绘制
        if (is_mask)
        {
            _propBlock.SetFloat("_EnableClip", 1);
            _propBlock.SetFloat("_ClipBottomY", shadow.position.y - mask_depth);
        }
        else
            _propBlock.SetFloat("_EnableClip", 0);
        _propBlock.SetFloat("_IsEnable", is_noyinxing);
    }
}
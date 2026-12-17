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

public class Event_shuangzixiangrikui : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_sun;
    [SerializeField] private AudioClip[] fight_sound;

    [SpineAnimation]
    public string ani_idle;

    SkeletonAnimation skeletonAnimation;
    
    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    public Spine.AnimationState spineAnimationState;
    public Spine.Skeleton skeleton;
    private Renderer _renderer;
    
    private MaterialPropertyBlock _propBlock;

    private float anim_speed;

    //生产阳光
    private float create_alltime;
    private float create_time;
    private bool create_sun;
    private float create_sun_alpha_change;
    private float create_sun_alpha;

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

    protected override void OnEnable()
    {
        base.OnEnable();

        anim_speed = UnityEngine.Random.Range(0.45f, 0.55f);

        animation_script.animation_play(spineAnimationState,0, ani_idle, true, anim_speed);

        //生产阳光
        create_alltime = UnityEngine.Random.Range(15f, 18f);
        create_time = UnityEngine.Random.Range(4f, 12f);
        create_sun = false;
        create_sun_alpha_change = 0;
        create_sun_alpha = 0;

        //绘制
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

        currentEntry.TimeScale = now_speed * anim_speed;
        //生产阳光
        if (create_sun && now_speed > 0)
        {
            if (create_sun_alpha_change == 1)
            {
                if (create_sun_alpha < 1)
                    create_sun_alpha += 1 * Time.deltaTime;
                else
                {
                    create_sun_alpha = 1;
                    create_sun_alpha_change = -1;
                    GameWorld.Instance.sound_play(fight_sound[UnityEngine.Random.Range(0, fight_sound.Length)]);
                    global.instance_create<UnitScript>(obj_sun, main.position + new Vector3(UnityEngine.Random.Range(0f,0.1f), UnityEngine.Random.Range(0.3f, 0.5f)), Quaternion.identity, null, o => { global.sorting_set(o, "layer_sun", 0); });
                    global.instance_create<UnitScript>(obj_sun, main.position + new Vector3(UnityEngine.Random.Range(-0.2f, 0f), UnityEngine.Random.Range(0.3f, 0.5f)), Quaternion.identity, null, o => { global.sorting_set(o, "layer_sun", 0); });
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
        else
        {

            if (create_time <= 0)
            {
                create_sun = true;
                create_sun_alpha_change = 1;
            }
            else
                create_time -= Time.deltaTime * now_speed;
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
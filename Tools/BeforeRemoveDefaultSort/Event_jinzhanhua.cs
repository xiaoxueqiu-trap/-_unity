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

public class Event_jinzhanhua : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_sun;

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
    private bool is_make_stuff;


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

        //动画变量

        animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed);

        //生产阳光
        create_alltime = UnityEngine.Random.Range(15f, 18f);
        //create_time = create_alltime - UnityEngine.Random.Range(9f, 12f);
        create_time = create_alltime - UnityEngine.Random.Range(15f, 18f);
        create_sun = false;
        create_sun_alpha_change = 0;
        create_sun_alpha = 0;
        if (global.fight_data.本关模式 == Fight_data.mood.传送带)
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
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        TrackEntry currentEntry = spineAnimationState.GetCurrent(0);
        float animationTime = currentEntry.AnimationTime;

        currentEntry.TimeScale = now_speed * anim_speed;
        //生产阳光
        if (is_make_stuff)
        {
            if (create_sun)
            {
                if (create_sun_alpha_change == 1)
                {
                    if (create_sun_alpha < 1)
                        create_sun_alpha += 1 * Time.deltaTime;
                    else
                    {
                        create_sun_alpha = 1;
                        create_sun_alpha_change = -1;
                        global.instance_create<UnitScript>(obj_sun, transform.position + new Vector3(0, 0.2f), Quaternion.identity, null, o => { global.sorting_set(o, "layer_sun", 0); });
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
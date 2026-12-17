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

public class Event_mubeitunshizhe : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_dirt;
    [SerializeField] private AudioClip fight_sound;

    [SpineAnimation]
    public string ani_land;

    [SpineAnimation]
    public string ani_idle;

    [SerializeField] SkeletonAnimation skeletonAnimation;
    
    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    public Spine.AnimationState spineAnimationState;
    public Spine.Skeleton skeleton;
    [SerializeField] private Renderer _renderer;
    
    private MaterialPropertyBlock _propBlock;

    private float[] anim_speed;
    private int ani_action;
    private GameObject part;

    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        _propBlock = new MaterialPropertyBlock();
        
        
        spineAnimationState = skeletonAnimation.AnimationState;
        skeleton = skeletonAnimation.Skeleton;

        init();
        part = main_child.Find("obj_rock_rise").gameObject;
        part.SetActive(false);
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
        anim_speed = new float[] { 0.5f, 0.5f };

        //动画变量
        ani_action = 0;

        animation_script.animation_play(spineAnimationState, 0, ani_land, false, anim_speed[ani_action]);

        main_pos[3][1] = new Vector3(0, 0.6f, 0);
        main_end_pos[3][1] = new Vector3(0, 0.6f, 0);
        //绘制
        color_calculate();
        if (_renderer != null)
        {
            _renderer.GetPropertyBlock(_propBlock);
            draw_event(_propBlock);
            _renderer.SetPropertyBlock(_propBlock);
        }
    
        main_pos[3][1] = new Vector3(0, 0.6f, 0);
        main_end_pos[3][1] = new Vector3(0, 0.6f, 0);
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
                if (currentEntry.IsComplete)
                {
                    ani_action = 1;
                    part.SetActive(true);
                    animation_script.animation_play(spineAnimationState, 0, ani_idle, true, anim_speed[ani_action]);
                    main_end_pos[3][1] = new Vector3(0, 0.35f);
                    main_change_pos_speed[3][1] = -3f;
                    GameWorld.sound_play(fight_sound);
                }
                break;
            case 1:
                if (main_pos[3][1] == main_end_pos[3][1])
                {
                    var count = Physics.OverlapSphereNonAlloc(transform.position, 0.1f, _buffer, LayerMask.GetMask("obstancle"));
                    for (var i = 0; i < count; i++)
                    {
                        if (collision_script.obstancle_all.TryGetValue(_buffer[i], out var component))
                        {
                            if (component is Event_tombstone)
                            {
                                Destroy(component.gameObject);
                            }
                        }
                    }
                    global.instance_create<UnitScript>(obj_dirt, view_pos, Quaternion.identity, null, o => { global.sorting_set(o, layer_id, zhanwei_nowid + 1); });
                    Destroy(gameObject);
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
}
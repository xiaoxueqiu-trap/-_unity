using Spine;
using Spine.Unity;
using Spine.Unity.Examples;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Cryptography;
using Unity.Burst.CompilerServices;
using Unity.Entities.UniversalDelegates;
using Unity.Transforms;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;
public class Event_languatou : plantparent
{
    [SpineAnimation]
    public string ani_idle;

    [SerializeField] SkeletonAnimation skeletonAnimation;
    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    [SerializeField] private Spine.AnimationState spineAnimationState;
    [SerializeField] private Spine.Skeleton skeleton;
    [SerializeField] private SortingGroup sorting_group2;
    [SerializeField] private SpriteRenderer ladder_re;
    [SerializeField] private Renderer _renderer;
    private MaterialPropertyBlock _propBlock;
    [SerializeField] private Event_ladder _ladder;

    private float anim_speed;
    
    private float hp_rank1;
    private float hp_rank2;
    private int rank;

    [Header("栈位第二个调用序号")]
    public int zhanwei_tempselect = 0;
    private int zhanwei_nowtempid = 0;
    private int zhanwei_tempid = 0;
    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        zhanwei_tempid = global.zhanwei_add(zhanwei_tempselect);
        _propBlock = new MaterialPropertyBlock();
        spineAnimationState = skeletonAnimation.AnimationState;
        skeleton = skeletonAnimation.Skeleton;

        if (ladder)
        {
            ladder.position = transform.position;
            _ladder.plant = this;
            ladder.gameObject.SetActive(false);
        }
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
        
        sorting_group2.sortingLayerName = layer_id;
        anim_speed = UnityEngine.Random.Range(0.45f, 0.55f);
        
        //血量
        hp_rank1 = allhp / 3f * 2f;
        hp_rank2 = allhp / 3f;

        animation_script.animation_play(spineAnimationState,0,ani_idle, true, anim_speed);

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
        
        sorting_group2.sortingLayerName = layer_id;
        if (hp > hp_rank1 && rank != 0)
        {
            rank = 0;
            skeleton.SetAttachment("Pumpkin_front", "Pumpkin_front");
        }
        else if (hp <= hp_rank1 && hp > hp_rank2 && rank != 1)
        {
            rank = 1;
            skeleton.SetAttachment("Pumpkin_front", "pumpkin_damage1");
        }
        else if (hp <= hp_rank2 && rank != 2)
        {
            rank = 2;
            skeleton.SetAttachment("Pumpkin_front", "Pumpkin_damage3");
        }

        TrackEntry currentEntry = spineAnimationState.GetCurrent(0);
        float animationTime = currentEntry.AnimationTime;

        currentEntry.TimeScale = now_speed * anim_speed;

        //绘制
        color_calculate();
        if (_renderer != null)
        {
            _renderer.GetPropertyBlock(_propBlock);
            draw_event(_propBlock);
            _renderer.SetPropertyBlock(_propBlock);
        }
    }
    protected override void LateUpdate()
    {
        zhanwei_nowid = global.zhanwei_calculate(zhanwei_select, zhanwei_id);
        zhanwei_nowtempid = global.zhanwei_calculate(zhanwei_tempselect, zhanwei_tempid);
        if (sorting_group)
        {
            sorting_group.sortingLayerName = layer_id;
            sorting_group2.sortingLayerName = layer_id;
            sorting_group.sortingOrder = zhanwei_nowid;
            sorting_group2.sortingOrder = zhanwei_nowtempid;
            ladder_re.sortingLayerName = layer_id;
            ladder_re.sortingOrder = zhanwei_nowid;
        }

        terrain = global.terrian_set(self_transform.position);
        view_pos = transform.position + terrain;
    }
    protected override void OnDestroy()
    {
        base.OnDestroy();
        global.zhanwei_remove(zhanwei_tempselect, zhanwei_tempid);
    }
}
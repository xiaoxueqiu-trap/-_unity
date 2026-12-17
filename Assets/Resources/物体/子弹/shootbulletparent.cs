using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class shootbulletparent : bulletparent
{
    [SerializeField] protected shoot_bullet_prefab_use shoot_Bullet_Prefab_Use;
    
    [SerializeField] protected Transform main;
    [SerializeField] protected Transform shadow_transform;
    [HideInInspector] public gongyuan_parent obj_self;
    [HideInInspector] public float terrian;
    [HideInInspector] public bool is_plant = true;
    protected bool is_left_move = false;
    protected bool is_fu = false;

    [Header("是否为飞行子弹")]
    public int is_fly = 0;
    //视野范围外消失宽度
    protected float view_disappear_w = 0.2f;

    //子弹上下位移
    [HideInInspector] public Vector3 move_offset = Vector3.zero;
    [HideInInspector] public float move_speed = 0;
    [HideInInspector] public float move_accelerate = 0;
    [HideInInspector] public int move_dir = 1;
    [Header("默认伤害")]
    public float atk = 20;
    public float scope_atk = 10;

    [Header("穿透数")]
    public int penetrate = 0;

    [Header("子弹向上偏移高度")]
    public float dy = 0.2f;
    [Header("是否为追踪子弹")]
    public bool is_track = false;
    [Header("是否能攻击飞行单位")]
    public bool is_fly_bullet = false;
    [Header("rotation_rank=2时的旋转速度")]
    public float image_angle_speed;

    [HideInInspector] public float moveSpeed = 3.6f;
    [HideInInspector] public Vector3 moveRotation = new Vector3(1,0);

    [Header("追踪子弹设置")]
    public float rotateSpeed = 5f;  // 追踪灵敏度

    [SerializeField] protected SpriteRenderer spriteRenderer;
    protected float new_angle;

    [HideInInspector] public gongyuan_parent target;
    private Vector3 currentVelocity;  // 当前移动方向

    protected override void On_Start_Init()
    {
        layer_id = global.scr_layer_change_update(transform.position, "bullet");
        sorting_group.sortingLayerName = layer_id;

        var terrain = global.terrian_set(transform.position);
        shadow_transform.localPosition = move_offset + terrain;
        main.localPosition = move_offset + new Vector3(0, dy);
        if (shadow_transform.localPosition.y >= main.localPosition.y)
        {
            Despawn();
            return;
        }

        layer_mask_set();
        if (is_plant)
            layer_mask = zombie_mask;
        else
            layer_mask = plant_mask;

        // 保存初始速度方向
        currentVelocity = moveRotation * moveSpeed;

        if (is_track)
        {
            if (target == null)
            {
                Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && (c.is_fly == is_fly || is_fly_bullet) && c.unhit_rank <= 0 && !c.is_delete_this && !c.tuopan_xuwu);
                Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && (c.is_fly == is_fly || is_fly_bullet) && c.unhit_rank <= 0);
                target = collision_script.scr_collision_all_justify(funcp, funcz, (int)Mathf.Sign(main.localScale.x), gameObject);
            }
            else
            {
                if (target.boxcollider == null)
                    target = null;
                else if (!target.boxcollider.enabled)
                    target = null;
            }

            if (target)
            {
                // 计算朝向目标的方向
                Vector2 directionToTarget = (target.self_transform.position - transform.position).normalized;

                // 平滑插值当前移动方向朝向目标
                currentVelocity = Vector2.Lerp(currentVelocity.normalized, directionToTarget, rotateSpeed * Time.deltaTime) * moveSpeed;
            }
        }

        is_left_move = currentVelocity.x < 0;
    }

    //时停：植物子弹降饱和（配合 mat_hunse 的 _isGray）
    private MaterialPropertyBlock _shiting_block;
    [SerializeField] private SpriteRenderer[] _shiting_srs;
    [SerializeField] private Animator[] _shiting_animators;
    [SerializeField] private ParticleSystem[] _shiting_ps;
    //时停：冻结瞬间的位置快照，防止任何东西在时停中把子弹挪走
    private bool _shiting_pos_cached = false;
    private Vector3 _shiting_main_pos;
    private Vector3 _shiting_root_pos;
    protected void shiting_gray_update()
    {
        //时停：粒子动画一并暂停（列表在 prefab 里拖好，不再 GetComponentsInChildren）
        if (_shiting_ps != null)
        {
            for (int i = 0; i < _shiting_ps.Length; i++)
            {
                if (_shiting_ps[i] == null)
                    continue;
                if (global.is_shiting > 0)
                {
                    if (_shiting_ps[i].isPlaying)
                        _shiting_ps[i].Pause();
                }
                else if (_shiting_ps[i].isPaused)
                    _shiting_ps[i].Play();
            }
        }
        //时停：有 Animator 的子弹暂停动画
        if (_shiting_animators != null)
        {
            for (int i = 0; i < _shiting_animators.Length; i++)
            {
                if (_shiting_animators[i] != null)
                    _shiting_animators[i].speed = global.is_shiting > 0 ? 0f : 1f;
            }
        }
        if (_shiting_block == null)
            _shiting_block = new MaterialPropertyBlock();
        if (_shiting_srs != null)
        {
            bool gray = global.is_shiting > 0 && is_plant;
            for (int i = 0; i < _shiting_srs.Length; i++)
            {
                var sr = _shiting_srs[i];
                if (sr == null)
                    continue;
                sr.GetPropertyBlock(_shiting_block);
                _shiting_block.SetFloat("_isGray", gray ? 1f : 0f);
                if (gray)
                {
                    _shiting_block.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));
                    _shiting_block.SetFloat("_Grayscale", 1f);
                    _shiting_block.SetFloat("GrayIntensity", 1f);
                    _shiting_block.SetFloat("_RValue", 0.299f);
                    _shiting_block.SetFloat("_GValue", 0.587f);
                    _shiting_block.SetFloat("_BValue", 0.114f);
                }
                sr.SetPropertyBlock(_shiting_block);
            }
        }
    }

    protected virtual void Update()
    {
        shiting_gray_update();
        if (global.is_shiting > 0)
        {
            if (!_shiting_pos_cached)
            {
                _shiting_pos_cached = true;
                _shiting_main_pos = main.localPosition;
                _shiting_root_pos = transform.position;
            }
            main.localPosition = _shiting_main_pos;
            transform.position = _shiting_root_pos;
            return;   //时停：位置/旋转/动画冻结，碰撞在子类里照常
        }
        _shiting_pos_cached = false;
        var terrain = global.terrian_set(transform.position);
        //三线子弹
        if (move_accelerate != 0)
        {
            move_speed -= Mathf.Abs(move_accelerate) * Time.deltaTime;
            move_offset += new Vector3(0, Mathf.Abs(move_speed) * Time.deltaTime * Mathf.Sign(move_dir));
            if (move_speed <= 0)
                move_accelerate = 0;
        }
        shadow_transform.localPosition = move_offset + terrain;
        main.localPosition = move_offset + new Vector3(0, dy);

        if (is_plant)
            layer_mask = zombie_mask;
        else
            layer_mask = plant_mask;

        layer_id = global.scr_layer_change_update(transform.position, "bullet");
        sorting_group.sortingLayerName = layer_id;

        global.out_view_to_pool(this, view_disappear_w);

        if (is_track)
        {
            if (target == null)
            {
                Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && (c.is_fly == is_fly || is_fly_bullet) && c.unhit_rank <= 0 && !c.is_delete_this && !c.tuopan_xuwu);
                Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && (c.is_fly == is_fly || is_fly_bullet) && c.unhit_rank <= 0);
                target = collision_script.scr_collision_all_justify(funcp, funcz, (int)Mathf.Sign(main.localScale.x), gameObject);
            }
            else
            {
                if (target.boxcollider == null)
                    target = null;
                else if (!target.boxcollider.enabled)
                    target = null;
            }

            if (target)
            {
                // 计算朝向目标的方向
                Vector2 directionToTarget = (target.self_transform.position - transform.position).normalized;

                // 平滑插值当前移动方向朝向目标
                currentVelocity = Vector2.Lerp(currentVelocity.normalized, directionToTarget, rotateSpeed * Time.deltaTime) * moveSpeed;
            }
        }
        
        is_left_move = currentVelocity.x < 0;
        transform.position += currentVelocity * Time.deltaTime;
    }
    
    protected float rotation_set(int rotation_rank)
    {
        if (global.is_shiting > 0) return transform.eulerAngles.z;   //时停不旋转
        //0不转，1移动方向=旋转方向，2一定速度旋转
        switch (rotation_rank)
        {
            case 1:
                return Mathf.Atan2(currentVelocity.y, currentVelocity.x) * Mathf.Rad2Deg;
            case 2:
                new_angle += image_angle_speed * Time.deltaTime;
                return 0;
            default:
                return 0;
        }
    }

    protected void hurt_cal(float atk,gongyuan_parent component,int is_sound_play, Action<gongyuan_parent> buff_function = null)
    {
        if (is_left_move)
            (is_def, is_no_sound) = p_and_z_script.scr_hurt_calculate(atk, component, obj_self, is_sound_play, 0, 1,false,true,buff_function);
        else
            (is_def, is_no_sound) = p_and_z_script.scr_hurt_calculate(atk, component, obj_self, is_sound_play, 0, 0, false, true, buff_function);
    }
}

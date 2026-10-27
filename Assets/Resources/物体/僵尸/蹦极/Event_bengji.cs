using Spine.Unity.Examples;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Spine;
using Unity.Entities.UniversalDelegates;
using System;
public class Event_bengji : zombie_normal
{
    [Header("预制体引用")]
    [SerializeField] private AudioClip[] phy_throw_sound;
    [SerializeField] private AudioClip[] phy_down_sound;

    private Spine.AnimationState spineAnimationState;
    private Spine.Skeleton skeleton;
    private Renderer _renderer;
    private MaterialPropertyBlock _propBlock;
    private SkeletonAnimation skeletonAnimation2;
    private SortingGroup sorting_group2;
    private SpriteRenderer mubiao_spr;

    private string anim_drop;
    private string anim_grab;
    private string anim_hold;
    private string anim_idle;
    private string anim_raise;
    private float[] anim_speed;

    private int ani_action;
    private Transform mubiao;
    private bool is_time = false;

    [Header("目标掉落速度")]
    public float mubiao_speed = 1;
    [Header("掉落后空降时间")]
    public float down_time = 1;
    [Header("待机时间")]
    public float idle_time = 1;
    [Header("栈位第二个调用序号")]
    public int zhanwei_tempselect = 0;
    private int zhanwei_nowtempid = 0;
    private int zhanwei_tempid = 0;
    private string layer_id2;
    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        zhanwei_tempid = global.zhanwei_add(zhanwei_tempselect);
        main = transform.GetChild(0);
        main_child = main.GetChild(0);
        sorting_group = main_child.GetChild(1).GetComponent<SortingGroup>();
        sorting_group2 = main_child.GetChild(0).GetComponent<SortingGroup>();
        _propBlock = new MaterialPropertyBlock();
        _renderer = main_child.GetComponent<MeshRenderer>();
        skeletonAnimation = main_child.GetComponent<SkeletonAnimation>();
        spineAnimationState = skeletonAnimation.AnimationState;
        skeleton = skeletonAnimation.Skeleton;
        layer_set_id = "plant";

        var main_child2 = main_child.GetChild(1);
        butter_hat = main_child2.Find("Cornpult_butter_splat");
        ice_shadow = main_child2.Find("icetrap");
        mubiao = transform.Find("mubiao");
        mubiao_spr = mubiao.GetComponent<SpriteRenderer>();

        butter_hat.gameObject.SetActive(false);
        ice_shadow.gameObject.SetActive(false);
    }
    protected override void Start()
    {
        base.Start();
        mubiao_spr.sortingLayerName = "layer_fight_line_bullet_" + layer_num.ToString();

        anim_drop = "anim_drop";
        anim_grab = "anim_grab";
        anim_hold = "anim_hold";
        anim_idle = "anim_idle";
        anim_raise = "anim_raise";
        //                                    下，抱，抱走，idle,降人
        anim_speed = new float[] { 0.5f, 0.8f, 0.8f,UnityEngine.Random.Range(0.5f, 0.7f), 0.7f };

        //动画变量
        ani_action = 0;
        animation_script.animation_play(spineAnimationState, 0, anim_drop, true, anim_speed[ani_action]);
        boxcollider.enabled = false;
        mubiao.transform.position = new Vector3(transform.position.x, 0);
        main_pos[0][3] = new Vector3(main_pos[0][3].x, 1-transform.position.y);
        main_reset_rank[0][3] = 2;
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
        mubiao_spr.sortingLayerName = "layer_fight_line_bullet_" + layer_num.ToString();

        TrackEntry currentEntry = spineAnimationState.GetCurrent(0);
        float animationTime = currentEntry.AnimationTime;

        //被灰烬炸死
        if (byboom)
        {
            if (is_noyinxing == 1)
            {
                var b = global.instance_create(zombie_prefab_use.obj_zombieboom, main_child.position, Quaternion.identity, layer_id, zhanwei_nowid).GetComponent<Event_zombieboom>();
                b.gameObject.transform.localScale = main_child.lossyScale * 0.5f;
                b.zhanwei_select = zhanwei_select;
                b.zhanwei_id = zhanwei_id;
                b.anim_name = "普僵";
                b.draw_event(is_mask, view_pos.y - mask_depth);
                is_recycle_zhanwei = false;
            }
            Destroy(gameObject);
            return;
        }
        if (kill == 2)
            return;

        //控制特效
        if (ice > 0)
        {
            if (!is_ice)
            {
                ice_shadow.gameObject.SetActive(true);
                ice_shadow.transform.position = shadow.position;
                is_ice = true;
            }
        }
        else if (is_ice)
        {
            ice_shadow.gameObject.SetActive(false);
            global.instance_create(zombie_prefab_use.obj_ice_break, shadow.position + new Vector3(0,0.5f), Quaternion.identity, layer_id, zhanwei_nowid);
            is_ice = false;
        }

        if (butter > 0)
        {
            if (!is_butter)
            {
                butter_hat.gameObject.SetActive(true);
                Spine.Bone butter_bone = skeleton.FindSlot("Zombie_bungi_head").Bone;
                Vector3 butter_wpos = skeletonAnimation.transform.TransformPoint(new Vector3(butter_bone.WorldX, butter_bone.WorldY));
                butter_hat.transform.position = butter_wpos + butter_offset;
                is_butter = true;
            }
        }
        else if (is_butter)
        {
            butter_hat.gameObject.SetActive(false);
            is_butter = false;
        }

        //死亡前才会进行的进程
        currentEntry.TimeScale = anim_speed[ani_action] * now_speed;
        if (hete_Entry != null)
            hete_Entry.TimeScale = now_speed * hete_data.动画速度;

        color_calculate();

        if (now_speed > 0)
        {
            switch (ani_action)
            {
                case 0:
                    if (!is_time)
                    {
                        if (mubiao.localPosition.y > terrain.y)
                            mubiao.localPosition -= new Vector3(0, mubiao_speed) * Time.deltaTime;
                        else
                        {
                            mubiao.localPosition = terrain;
                            is_time = true;
                        }
                    }
                    else
                    {
                        down_time -= Time.deltaTime;
                        if (down_time < 0)
                        {
                            if (main_reset_rank[0][3] != 0)
                            {
                                main_reset_rank[0][3] = 0;
                                main_change_pos_speed[0][3] = mubiao_speed;
                            }
                            if (main_pos[0][3] == main_end_pos[0][3])
                            {
                                boxcollider.enabled = true;
                                ani_action = 3;
                                animation_script.animation_play(spineAnimationState, 0, anim_idle, true, anim_speed[ani_action]);
                            }
                        }
                    }
                    break;
                case 3:
                    idle_time -= Time.deltaTime;
                    if (idle_time < 0)
                    {
                        ani_action = 1;
                        animation_script.animation_play(spineAnimationState, 0, anim_grab, false, anim_speed[ani_action]);
                    }
                    break;
                case 1:
                    if (currentEntry.IsComplete)
                    {
                        ani_action = 2;
                        animation_script.animation_play(spineAnimationState, 0, anim_hold, true, anim_speed[ani_action]);
                        main_end_pos[0][3] = new Vector3(main_end_pos[0][3].x, 1 - transform.position.y);
                        boxcollider.enabled = false;

                        Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
                        Func<zombieparent, bool> funcz = _ => false;
                        if (collision_script.scr_collision_point_justify(transform.position, _buffer, layer_mask, funcp, funcz, 0, gameObject) is plantparent p)
                        {
                            p.delete_this();
                            p.is_delete_nospeed = true;
                            global.zhanwei_remove(p.zhanwei_select, p.zhanwei_id);
                            p.transform.SetParent(main);
                            if (p.boxcollider)
                                Destroy(p.boxcollider);
                        }
                    }
                    break;
                case 2:
                    if (main_pos[0][3] == main_end_pos[0][3])
                    {
                        Destroy(gameObject);
                    }
                    break;
            }
        }

        //血量展示僵尸形态
        if (phy_hp <= 0)
        {
            Destroy(gameObject);
        }
        //绘制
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

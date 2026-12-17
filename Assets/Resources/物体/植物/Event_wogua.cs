using Spine;
using Spine.Unity;
using Spine.Unity.Examples;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;
public class Event_wogua : plantparent
{
    [Header("预制体引用")]
    [SerializeField] private AudioClip[] fight_sound;
    [SerializeField] private AudioClip[] squash_sound;
    [SpineAnimation]
    public string ani_idle;

    [SpineAnimation]
    public string ani_look_left;

    [SpineAnimation]
    public string ani_look_right;

    [SpineAnimation]
    public string ani_jump;

    [SpineAnimation]
    public string ani_jump_over;

    [SerializeField] SkeletonAnimation skeletonAnimation;

    // Spine.AnimationState and Spine.Skeleton are not Unity-serialized objects. You will not see them as fields in the inspector.
    
    public Spine.AnimationState spineAnimationState;
    [SerializeField] private Renderer _renderer;
    
    private MaterialPropertyBlock _propBlock;

    private float[] anim_speed;
    private int ani_action;
    [Header("反应时间")]
    public float ani_time = 0.8f;
    [Header("在空中时间")]
    public float fly_time = 0.2f;
    [Header("压时间")]
    public float over_time = 1f;
    [Header("空中高度")]
    public float height = 1f;
    [Header("下砸高度")]
    public float depth = 0.05f;
    private float ani_time_now;

    [Header("伤害")]
    public float atk;

    private int rank=0;
    private Vector3 shadow_pos;

    private gongyuan_parent[] temp_object = new gongyuan_parent[2];
    private Vector3 temp_object_pos = new Vector2(0,0);
    private float temp_object_speed = 0;
    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        _propBlock = new MaterialPropertyBlock();
        
        
        spineAnimationState = skeletonAnimation.AnimationState;
        
        init();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        if (carddata != null)
        {
            ani_action = 0;
            rank = 0;
            animation_script.animation_play(spineAnimationState,0, ani_idle, true, anim_speed[ani_action]);
            shadow.gameObject.SetActive(true);
            boxcollider.enabled = true;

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
        //                         idle,lookleft,lookright,jump,jumpover
        anim_speed = new float[] { UnityEngine.Random.Range(0.45f, 0.55f), 1f,1f,2f,8f };
        
        //动画变量
        ani_action = 0;
        rank = 0;
        animation_script.animation_play(spineAnimationState,0, ani_idle, true, anim_speed[ani_action]);
        shadow.gameObject.SetActive(true);
        boxcollider.enabled = true;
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

        if (now_speed > 0)
        {
            switch (rank)
            {
                case 0:
                    Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
                    Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0);
                    temp_object = collision_script.scr_collision_line_justify(transform.position - new Vector3(global.grass_dx * 1.5f, 0), transform.position + new Vector3(global.grass_dx * 1.5f, 0), false, _buffer, layer_mask, funcp, funcz, -2, gameObject);
                    if (temp_object[0] != null)
                    {
                        temp_object_pos = temp_object[0].transform.position;
                        temp_object_speed = temp_object[0].normal_hsp;
                        if (temp_object[0].transform.position.x < transform.position.x)
                        {
                            GameWorld.sound_play(fight_sound[UnityEngine.Random.Range(0, fight_sound.Length)]);
                            ani_action = 1;
                            animation_script.animation_play(spineAnimationState, 0, ani_look_left, false, anim_speed[ani_action]);
                            temp_unbeatable = true;
                            unbeatable = true;

                        }
                        else
                        {
                            GameWorld.sound_play(fight_sound[UnityEngine.Random.Range(0, fight_sound.Length)]);
                            ani_action = 2;
                            animation_script.animation_play(spineAnimationState, 0, ani_look_right, false, anim_speed[ani_action]);
                            temp_unbeatable = true;
                            unbeatable = true;
                        }
                        ani_time_now = ani_time;
                        rank = 1;
                    }
                    break;
                case 1:
                    ani_time_now -= Time.deltaTime * now_speed;
                    if (ani_time_now < 0)
                    {
                        ani_action = 3;
                        animation_script.animation_play(spineAnimationState, 0, ani_jump, false, anim_speed[ani_action]);
                        rank = 2;
                    }
                    break;
                case 2:
                    if (currentEntry.IsComplete)
                    {
                        unhit_rank = 2;
                        delete_this();
                        global.zhanwei_remove(zhanwei_select, zhanwei_id);

                        //移动
                        no_move = true;
                        change_pos_alltime = 0.1f;
                        start_pos = transform.position;
                        ani_time_now = fly_time;
                        if (temp_object[0] != null)
                        {
                            temp_object_pos = temp_object[0].transform.position;
                            end_pos = temp_object_pos + new Vector3(-temp_object[0].normal_hsp * (change_pos_alltime + fly_time), height);
                        }
                        else
                        {
                            end_pos = temp_object_pos + new Vector3(-temp_object_speed * (change_pos_alltime + fly_time), height);
                        }
                        change_pos_time = 0;
                        rank = 3;
                    }
                    break;
                case 3:
                    float t = Mathf.Clamp01(change_pos_time / change_pos_alltime);
                    change_pos_time += Time.deltaTime * now_speed;
                    transform.position = Vector3.Lerp(start_pos, end_pos, t);
                    if(shadow.gameObject.activeSelf)
                        shadow.position = Vector3.Lerp(start_pos, end_pos - new Vector3(0,height), t) + terrain;
                    if (t == 1)
                    {
                        ani_time_now -= Time.deltaTime * now_speed;
                        if (ani_time_now < 0)
                        {
                            ani_action = 4;
                            animation_script.animation_play(spineAnimationState, 0, ani_jump_over, false, anim_speed[ani_action]);
                            rank = 4;
                            ani_time_now = over_time;

                            //移动
                            change_pos_alltime = 0.05f;
                            start_pos = transform.position;
                            shadow_pos = shadow.position;
                            end_pos = new Vector3(end_pos.x, temp_object_pos.y - global.zombie_first_dy - delete_main_pos.y);
                            Play();
                            end_pos -= new Vector3(0, depth);
                            change_pos_time = 0;
                        }
                    }
                    break;
                case 4:
                    float t2 = Mathf.Clamp01(change_pos_time / change_pos_alltime);
                    change_pos_time += Time.deltaTime * now_speed;
                    transform.position = Vector3.Lerp(start_pos, end_pos, t2);
                    if (shadow.gameObject.activeSelf)
                        shadow.position = shadow_pos;
                    if (t2 == 1)
                    {
                        rank = 5;
                        if (shadow.gameObject.activeSelf)
                            shadow.gameObject.SetActive(false);
                        if (boxcollider.enabled)
                        {
                            boxcollider.enabled = false;
                            global.main_camera.shake_camera(0.1f, new Vector4(0.04f, -0.05f, 0f, 0.02f));
                        }
                            
                        if (temp_grasspos.x >= 1 && temp_grasspos.x <= 9 && temp_grasspos.y >= 1 && temp_grasspos.y <= global.本关行数)
                        {
                            if (global.terrain.terrain_infos[temp_grasspos.y - 1].terrain[temp_grasspos.x - 1] == Event_terrain.mood.水)
                            {
                                GameWorld.sound_play(squash_sound[1]);
                                var str = "layer_fight_line_bullet_" + layer_num.ToString();
                                global.instance_create<Event_partical>(global.obj_partical, end_pos + terrain, Quaternion.identity, item =>
                                {
                                    item.Play("水花");
                                    item.transform.localScale = Vector3.one * 0.6f;
                                }, o => { global.sorting_set(o, str, 0); });
                                scr_die(is_fuhuo, is_toumin);
                                return;
                            }
                        }
                        GameWorld.sound_play(squash_sound[0]);
                    }
                    break;
                case 5:
                    ani_time_now -= Time.deltaTime * now_speed;
                    if (ani_time_now < 0)
                    {
                        scr_die(is_fuhuo, is_toumin);
                    }
                    break;
            }

        }

        currentEntry.TimeScale = now_speed * anim_speed[ani_action];

        //绘制
        color_calculate();
        if (_renderer != null)
        {
            _renderer.GetPropertyBlock(_propBlock);
            draw_event(_propBlock);
            _renderer.SetPropertyBlock(_propBlock);
        }
    }
    private void Play()
    {
        Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0 && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
        Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 0);
        collision_script.scr_collision_line_justify(temp_object_pos - new Vector3(global.grass_dx * 0.75f, 0), temp_object_pos + new Vector3(global.grass_dx * 0.75f,0), false,_buffer, layer_mask, funcp, funcz, -2, gameObject,
           c => p_and_z_script.scr_hurt_calculate(atk, c,this, 0, 2), c => p_and_z_script.scr_hurt_calculate(atk, c,this, 0, 2));
    }

    public override void zhanwei_set()
    {
        zhanwei_nowid = global.zhanwei_calculate(zhanwei_select, zhanwei_id);
        if (rank <= 2)
            sorting_group.sortingLayerName = layer_id;
        else
            sorting_group.sortingLayerName = global.scr_layer_change_update(temp_object_pos, "bullet");
        sorting_group.sortingOrder = zhanwei_nowid;
    }
}

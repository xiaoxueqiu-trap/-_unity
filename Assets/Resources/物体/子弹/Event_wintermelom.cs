using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_wintermelom : throwbulletparent
{
    //打中的目标：命中特效按目标的图层/排序显示在目标前面
    private gongyuan_parent hit_obj;
    [Header("预制体引用")]
    [SerializeField] private  GameObject obj_melom_part;
    [SerializeField] private AudioClip[] snd_splat;
    [SerializeField] private AudioClip snd_frozen;

    [Header("范围伤害")]
    public float scope_atk;

    [Header("子弹旋转速度范围")]
    [SerializeField] private Vector2 image_angle_speed = new Vector2(90f, 150f);
    private float image_angle_real_speed;

    private float new_angle;

    // Start is called before the first frame update
    protected override void Awake()
    {

        base.Awake();
    }
    protected override void On_Start_Init()
    {
        base.On_Start_Init();
        hit_obj = null;
        image_angle_real_speed = UnityEngine.Random.Range(image_angle_speed.x, image_angle_speed.y);
        new_angle = main.rotation.z;
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();


        //时停：只冻结旋转，碰撞/伤害照常
        if (global.is_shiting <= 0)
        {
            new_angle -= image_angle_real_speed * Time.deltaTime;
            main.rotation = Quaternion.Euler(new Vector3(0, 0, new_angle));
        }

        if (is_tankai)
        {
            if (tankai_time <= 0)
            {
                if (global.is_shiting <= 0)   //时停：淡出动画暂停
                    main_sprite.color -= new Color(0, 0, 0, 2f) * Time.deltaTime;
                if (main_sprite.color.a < 0)
                    Despawn();
            }
            else if (global.is_shiting <= 0)
                tankai_time -= Time.deltaTime;
        }
        else
        {
            int temp_num = layer_num;
            if(zombie_layer_num != -1)
                temp_num = zombie_layer_num;
            Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 1 && !c.is_delete_this && !c.tuopan_xuwu && temp_num == c.layer_num);
            Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 1 && temp_num == c.layer_num);
            var obj = collision_script.scr_collision_area_justify(main.transform.position + y_position_offset, new Vector3(0.2f, 0.4f, 0), _buffer, layer_mask, funcp, funcz, "栈位", gameObject);
            if (obj != null)
            {
                int count = Physics.OverlapBoxNonAlloc(obj.self_transform.position, new Vector3(global.grass_dx, global.grass_dy) * 1.5f, _buffer, Quaternion.identity, LayerMask.GetMask("baohusan", "z_baohusan"));
                if (count > 0)
                {
                    for (int i = 0; i < count; i++)
                    {
                        if (collision_script.collision_all.TryGetValue(_buffer[i], out var component))
                        {
                            if (component is Event_yezibaohusan y && is_plant != component.is_plant)
                            {
                                y.Play();
                                sorting_group.sortingLayerName = "layer_partical";
                                sorting_group.sortingOrder = 10;
                                is_tankai = true;
                                shadow_transform.gameObject.SetActive(false);
                                vsp = 5f;
                                hsp /= 2;
                                gravity *= 1.2f;
                                return;
                            }
                        }
                    }

                }
                p_and_z_script.scr_hurt_calculate(atk, obj, obj_self, 2, 0, 1);
                hit_obj = obj;
                Despawn();
            }
        }
    }
    protected override void On_Despawn()
    {
        if (!gameObject.scene.isLoaded || global.process != 6 || is_tankai)
            return;

        var cool = false;
        GameWorld.sound_play(snd_splat[UnityEngine.Random.Range(0, snd_splat.Length)]);
        Func<plantparent, bool> funcp = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 1 && !c.is_delete_this && !c.tuopan_xuwu);
        Func<zombieparent, bool> funcz = c => (c.is_plant != is_plant && c.is_fly == is_fly && c.unhit_rank <= 1);
        collision_script.scr_collision_area_justify(transform.position, new Vector3(global.grass_dx, global.grass_dy) * 1.5f, _buffer, layer_mask, funcp, funcz, "", gameObject,
            c => p_and_z_script.scr_hurt_calculate(scope_atk, c, obj_self, 0, 0, 2,false,true, c => 
            {
                if (c.cool <= 0)
                    cool = true;
                c.cool = 8;
            }),c => p_and_z_script.scr_hurt_calculate(scope_atk, c, obj_self, 0, 0, 2, false, true, c => {
                if (c.cool <= 0)
                    cool = true;
                c.cool = 8;
            }));
        if(cool)
            GameWorld.sound_play(snd_frozen);
        var _layer_id = layer_id;
        var _layer_num = 0;
        if (hit_obj != null)
        {
            _layer_id = hit_obj.layer_id;
            _layer_num = hit_obj.zhanwei_nowid + 1;
        }
        global.instance_create<UnitScript>(obj_melom_part, transform.GetChild(0).position, Quaternion.identity, null, o => { global.sorting_set(o, _layer_id, _layer_num); });
    }

    private void OnDestroy()
    {
        // 对象池：归还时已由 Despawn 触发过表现，这里只在被真正销毁（清场）时兜底
        if (in_pool)
            return;
        On_Despawn();
    }
}

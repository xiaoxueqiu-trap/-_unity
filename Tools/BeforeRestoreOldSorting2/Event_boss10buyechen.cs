using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Event_boss10buyechen : MonoBehaviour
{
    [Header("预制体引用")]
    public GameObject obj_cardfight_conveyor_belt;
    public Card_data card_data;
    [Header("4个钟表")]
    public Transform[] sprite;
    [Header("旋转速度")]
    public float image_angle_speed;
    private float new_angle;
    private Animator animator;
    private bool is_idle = false;

    [Header("掉卡片间隔")]
    public Vector2 alltime = new Vector2(1.75f, 2f);
    private float temp_time = 1f;
    
    private bool is_big = true;
    private float change_big_alltime = 0.5f;
    private float change_big_time = 0;
    private Vector3 main_scale = Vector3.zero;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        animator.Play("start");
        global.longcard.is_down = true;
        Func<plantparent, bool> funcp = c => (c.is_plant && !c.is_delete_this);
        Func<zombieparent, bool> funcz = _ => false;
        collision_script.scr_collision_all_justify(funcp, funcz, -2, gameObject,
            p => p.kill = true);
    }

    // Update is called once per frame
    void Update()
    {
        new_angle += image_angle_speed * Time.deltaTime;
        //巨大
        if (is_big)
        {
            if (main_scale != Vector3.one)
            {
                float t = Mathf.Clamp01(change_big_time / change_big_alltime);
                change_big_time += Time.deltaTime;
                main_scale = Vector3.Lerp(Vector3.zero, Vector3.one, t);
            }
            else
            {
                is_big = false;
            }
        }
        for (var i = 0; i < sprite.Length; i++)
        {
            sprite[i].rotation = Quaternion.Euler(new Vector3(0, 0, new_angle));
            sprite[i].localScale = main_scale;
        }

        if(!is_idle)
        {
            if(animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
            {
                animator.Play("idle");
                is_idle = true;
            }
        }
        else
        {
            temp_time -= Time.deltaTime;
            if (temp_time <= 0)
            {
                temp_time = Random.Range(alltime.x,alltime.y);
                global.instance_create<Event_cardfight_down>(obj_cardfight_conveyor_belt, global.main_camera_pos + new Vector3(Random.Range(-3f, 3f), Random.Range(2.2f, 2.6f),10), Quaternion.identity, item =>
                {
                    item.card_data = card_data;
                }, o => { global.sorting_set(o, "layer_sun", 2); });
            }
        }
    }
}

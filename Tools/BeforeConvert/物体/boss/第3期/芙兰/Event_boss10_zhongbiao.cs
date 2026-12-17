using Spine;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using Unity.VisualScripting;
using UnityEngine;

public class Event_boss10_zhongbiao : MonoBehaviour
{
    [SerializeField] private AudioClip bui;
    private Transform obstancle;
    private Transform sprite;
    private int rank = 0;
    private int real_rank = 0;
    private float temp_time;
    [Header("待机时间")]
    public float wait_time = 10f;

    //移动
    private Vector3 main_pos;
    public Vector3 end_pos;
    private Vector3 start_pos;
    private bool is_change_pos;
    private float change_pos_time;
    private float change_pos_alltime;
    [Header("移动速度")]
    public float change_pos_speed = 2f;
    private float new_angle = 0;
    [Header("旋转速度")]
    public float image_angle_speed;
    //变大
    private bool is_big = true;
    private float change_big_alltime = 0.5f;
    private float change_big_time = 0;
    private Vector3 main_scale = Vector3.zero;
    private void Awake()
    {
        sprite = transform.GetChild(0);
        obstancle = transform.GetChild(1);
        sprite.localScale = Vector3.zero;
        end_pos = transform.position;
        var terrain = global.terrian_set(transform.position);
        sprite.localPosition = terrain;
    }

    // Update is called once per frame
    void Update()
    {
        var terrain = global.terrian_set(transform.position);
        sprite.localPosition = terrain;
        
        new_angle += image_angle_speed * Time.deltaTime;
        sprite.rotation = Quaternion.Euler(new Vector3(0, 0, new_angle));

        if(real_rank == 0)
        { 
            wait_time -= Time.deltaTime;
            if(wait_time <=0)
            {
                GameWorld.Instance.sound_play(bui);
                end_pos = transform.position - new Vector3(global.grass_dx * 3,0,0);
                real_rank = 1;
            }
        }

        if (end_pos != transform.position)
        {
            if (!is_change_pos)
            {
                is_change_pos = true;
                start_pos = transform.position;
                change_pos_time = 0;
                change_pos_alltime = Vector3.Distance(end_pos, transform.position) / change_pos_speed;
            }
            else
            {
                float t = Mathf.Clamp01(change_pos_time / change_pos_alltime);
                change_pos_time += Time.deltaTime;
                transform.position = Vector3.Lerp(start_pos, end_pos, t);
            }
        }
        else
        {
            if (is_change_pos)
            {
                is_change_pos = false;
                switch (real_rank)
                {
                    case 1:
                        end_pos = transform.position + new Vector3(global.grass_dx * 6, 0, 0);
                        real_rank = 2;
                        break;
                    case 2:
                        GameWorld.Instance.sound_play(bui);
                        end_pos = transform.position - new Vector3(global.grass_dx * 3, 0, 0);
                        real_rank = 3;
                        break;
                    case 3:
                        is_big = false;
                        real_rank = 4;
                        break;
                }
            }
        }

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
                change_big_time = change_big_alltime;
            }
        }
        else
        {
            if (main_scale != Vector3.zero)
            {
                float t = Mathf.Clamp01(change_big_time / change_big_alltime);
                change_big_time -= Time.deltaTime;
                main_scale = Vector3.Lerp(Vector3.zero, Vector3.one, t);
            }
            else
            {
                change_big_time = 0;
                if (real_rank == 4)
                    Destroy(gameObject);
            }
        }
        sprite.localScale = main_scale;
        if(main_scale.x > 0.5f)
        {
            if(rank == 0)
            {
                if(is_big)
                    GameWorld.Instance.sound_play(bui);
                rank = 1;
                obstancle.localScale = new Vector3(2.7f, 3f, 1f);
            }
        }
        else
        {
            if (rank == 1)
            {
                rank = 0;
                obstancle.localScale = new Vector3(1f, 1f, 1f);
            }
        }

        var pos = grass_script.scr_grass_setup(transform.position.x, transform.position.y);
        switch (rank)
        {
            case 0:
                boss_script.plant_kill(pos, pos);
                break;
            case 1:
                //九宫格：行号与世界 y 反向，第一个点取左上角（x 小、世界 y 大），否则 y 循环起止颠倒
                boss_script.plant_kill(pos + new Vector3(-global.grass_dx, global.grass_dy), pos + new Vector3(global.grass_dx, -global.grass_dy));
                break;
        }
    }
}

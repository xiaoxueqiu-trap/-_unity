using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Event_boss7 : bossparent
{
    [Header("预制体引用")]
    public GameObject obj_boss7ball;
    public GameObject obj_boss7fenying;
    public GameObject obj_boss7jumpball;
    

    [Header("换行加速时间")]
    public float make_speedup_alltime = 3;
    [Header("变大时间")]
    public float make_healthup_alltime = 3;
    private float make_speedup_time;
    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        if (boss_now_rank == 2)
        {
            if (spriteRenderer.color.a > 0)
                spriteRenderer.color -= new Color(0, 0, 0, 2 * Time.deltaTime);
            else
                Destroy(gameObject);
        }
        if (boss_now_rank != 1)
            return;

        if (!is_make_skill)
        {
            if (skill_time > 0)
                skill_time -= Time.deltaTime;
            else
            {
                is_make_skill=true;
                skill = 6;//UnityEngine.Random.Range(0,2);
                skill_rank = 0;
                switch (skill)
                {
                    case 0: skill_time = 3; break;
                    case 1: skill_time = 3; break;
                    case 2: skill_time = 3; break;
                    case 3: skill_time = 3; break;
                    case 4: skill_time = 3; break;
                    case 5: skill_time = 3; break;
                    case 6: skill_time = 3; break;
                }
            }
        }
        else
        {
            switch(skill)
            {
                //移动球
                case 0:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                                skill_rank = 1;
                            break;
                        case 1:
                            animator.Play("3");
                            skill_rank = 2;
                            break;
                        case 2:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //跳球
                case 1:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                                skill_rank = 1;
                            break;
                        case 1:
                            animator.Play("4");
                            skill_rank = 2;
                            break;
                        case 2:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //换位加速
                case 3:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                                skill_rank = 1;
                            break;
                        case 1:
                            animator.Play("5");
                            skill_rank = 2;
                            break;
                        case 2:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                change_line();
                                make_speedup_time = make_speedup_alltime;
                                global.boss_speedup += 1;
                                skill_rank = 3;
                            }
                            break;
                        case 3:
                            make_speedup_time -= Time.deltaTime;
                            if (make_speedup_time <= 0)
                            {
                                change_line();
                                global.boss_speedup = Mathf.Max(global.boss_speedup - 1, 0);;
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //变大
                case 4:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                                skill_rank = 1;
                            break;
                        case 1:
                            animator.Play("5");
                            skill_rank = 2;
                            break;
                        case 2:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                make_speedup_time = make_healthup_alltime;
                                global.boss_healthup += 1;
                                skill_rank = 3;
                            }
                            break;
                        case 3:
                            make_speedup_time -= Time.deltaTime;
                            if (make_speedup_time <= 0)
                            {
                                is_make_skill = false;
                                global.boss_healthup = Mathf.Max(global.boss_healthup - 1, 0);
                            }
                            break;
                    }
                    break;
                //封印
                case 5:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                                skill_rank = 1;
                            break;
                        case 1:
                            animator.Play("6");
                            skill_rank = 2;
                            break;
                        case 2:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //全体植物向前
                case 6:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                                skill_rank = 1;
                            break;
                        case 1:
                            animator.Play("7");
                            skill_rank = 2;
                            break;
                        case 2:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
            }
        }
    }
    public void anim_event(int _event)
    {
        switch(_event) 
        {
            case 0:
                var list = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.本关行数), 1, 2)[0];
                boss_script.plant_kill(list, list);
                global.instance_create(obj_boss7ball, list, Quaternion.identity, global.scr_layer_change_update(list, "boss"), 0);
                break;
            case 1:
                var _temp_pos = new Vector3(transform.position.x, boss_script.boss_grassrow_get(new int[] { 1, 2, 3, 4, 5 }, new Vector2Int(1, 9), 1)[0], 0);

                Func<plantparent, bool> funcp = c => (c.is_plant && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
                Func<zombieparent, bool> funcz = _ => false;
                var temp_object = collision_script.scr_collision_line_justify(_temp_pos, new Vector3(0, _temp_pos.y),false, _buffer, LayerMask.GetMask("plant", "plant2"), funcp,funcz,-1, gameObject);
                if (temp_object != null)
                {
                    var a = global.instance_create(obj_boss7jumpball, temp_object[0].transform.position, Quaternion.identity, global.scr_layer_change_update(temp_object[0].transform.position, "boss"), 0).GetComponent<Event_boss7jumpball>();
                    a.part_posx = temp_object[0].transform.position.x - global.grass_dx * 2;
                    boss_script.plant_kill(temp_object[0].transform.position, temp_object[0].transform.position);
                    var part = global.instance_create(global.obj_partical, temp_object[0].transform.position, Quaternion.Euler(new Vector3(0, 0, 90)), "layer_partical", 0).GetComponent<Event_partical>();
                    part.anim_name = "魔理沙星星";
                }
                break;
            case 2:
                var pos1 = boss_script.boss_grass_get(new Vector2Int(2, 2), new Vector2Int(8, global.本关行数 - 1), 1)[0];

                for (int x = -1; x <= 1; x++)
                {
                    for (int y = -1; y <= 1; y++)
                    {
                        global.instance_create(obj_boss7fenying, pos1 + new Vector3(global.grass_dx * x , global.grass_dy * y), Quaternion.identity, "layer_boss", 0);
                    }
                }
                break;
            case 3:
                plantparent[] plant = FindObjectsOfType<plantparent>();
                foreach (plantparent plantparent in plant)
                {
                    plantparent.end_pos += new Vector3(global.grass_dx, 0, 0);
                }
                break;

        }
    }

    private void change_line()
    {
        zombie_normal[] a = FindObjectsOfType<zombie_normal>();
        foreach(zombie_normal b in a)
        {
            b.change_line_set();
        }
    }
}

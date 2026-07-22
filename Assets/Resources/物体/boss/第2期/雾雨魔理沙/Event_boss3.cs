using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss3 : bossparent
{
    [Header("预制体引用")]
    public GameObject obj_boss3bottle;
    public GameObject obj_boss3star;
    public GameObject obj_mopao;
    

    [Header("飞的参数")]
    public float fly_speed = 10;
    public float wait_alltime = 2;
    public int fly_cishu = 2;
    private float wait_time;
    private int fly_now_cishu = 0;
    private bool fly_rot = false;
    private Rigidbody rb;
    private Vector2 fly_pos;
    private Vector3 part_pos;
    
    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        rb = GetComponent<Rigidbody>();
        fly_pos = new Vector2(global.main_camera_pos.x - 5, global.main_camera_pos.x + 5);
    }

    // Update is called once per frame
    protected override void Update()
    {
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
                skill = UnityEngine.Random.Range(3, 4);
                skill_rank = 0;
                switch (skill)
                {
                    case 3:skill_time = 3; break;
                    default: skill_time = 3; break;
                }
            }
        }
        else
        {
            switch(skill)
            {
                //发射星星
                case 0:
                    switch (skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            animator.Play("发射星星");
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //扔瓶子
                case 1:
                    switch(skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            animator.Play("发射瓶子");
                            break;
                        case 1:
                            if(animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                            }      
                            break;
                    }
                    break;
                //魔炮
                case 2:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                                skill_rank = 1;
                            break;
                        case 1:
                            skill_rank = 2;
                            animator.Play("发射魔炮");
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
                //飞起来
                case 3:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                                skill_rank = 1;
                            break;
                        case 1:
                            skill_rank = 2;
                            temp_pos = new Vector3(transform.position.x, boss_script.boss_grassrow_get(new int[] { 1, 2, 3, 4, 5 }, new Vector2Int(1, 9), 1)[0], 0);
                            break;
                        case 2:
                            if (base.scr_change_pos(1.2f, temp_pos))
                            {
                                animator.Play("冲1");
                                skill_rank = 3;
                            }
                            break;
                        case 3:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("冲2");
                                skill_rank = 4;
                            }
                            break;
                        case 4:
                            var pos = grass_script.scr_grass_setup(transform.position.x, transform.position.y);
                            if(part_pos != pos)
                            {
                                part_pos = pos;
                                boss_script.plant_kill(pos,pos);
                                var part = global.instance_create(global.obj_partical, pos, Quaternion.Euler(new Vector3(0, 0, 90)), "layer_partical", 0).GetComponent<Event_partical>();
                                part.anim_name = "魔理沙星星";
                            }
                            if(wait_time < 0)
                            {
                                if(fly_now_cishu < fly_cishu)
                                {
                                    if (fly_rot)
                                    {
                                        fly_rot = false;
                                        rb.velocity = new Vector2(fly_speed, 0);
                                        if (fly_now_cishu != 0)
                                            transform.position = new Vector3(fly_pos.x, boss_script.boss_grassrow_get(new int[] { 1, 2, 3, 4, 5 }, new Vector2Int(1, 9), 1)[0]);
                                        transform.localScale = new Vector3(-1, 1, 1);
                                        wait_time = wait_alltime;
                                    }
                                    else
                                    {
                                        fly_rot = true;
                                        rb.velocity = new Vector2(-fly_speed, 0);
                                        if (fly_now_cishu != 0)
                                            transform.position = new Vector3(fly_pos.y, boss_script.boss_grassrow_get(new int[] { 1, 2, 3, 4, 5 }, new Vector2Int(1, 9), 1)[0]);
                                        transform.localScale = new Vector3(1, 1, 1);
                                        wait_time = wait_alltime;
                                    }
                                    fly_now_cishu += 1;
                                }
                                else
                                {
                                    fly_now_cishu = 0;
                                    rb.velocity = new Vector2(-fly_speed, 0);
                                    transform.position = new Vector3(fly_pos.y, main_pos.y);
                                    transform.localScale = new Vector3(1, 1, 1);
                                    skill_rank = 5;
                                }
                                    
                            }
                            else
                                wait_time -= Time.deltaTime;
                            break;
                        case 5:
                            if(transform.position.x < main_pos.x)
                            {
                                animator.Play("冲3");
                                skill_rank = 6;
                            }
                            break;
                        case 6:
                            if (rb.velocity.x <= 0)
                            {
                                rb.velocity += new Vector3(fly_speed * Time.deltaTime * 4, 0);
                            }
                            else
                            {
                                rb.velocity = Vector2.zero;
                                skill_rank = 7;
                            }
                            break;
                        case 7:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                skill_rank = 8;
                            }
                            break;
                        case 8:
                            if (base.scr_change_pos(1.2f, main_pos))
                                is_make_skill = false;
                            break;

                    }
                    break;

            }
        }
    }
    public void anim_event(int _event)
    {
        switch (_event)
        {
            case 0:
                List<Vector3> pos = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.本关行数), 2);

                for (int i = 0; i < pos.Count; i++)
                { 
                    var a = global.instance_create(obj_boss3star, transform.position + new Vector3(-0.3f, 0.3f), Quaternion.identity, "layer_boss", 0).GetComponent<Event_boss3star>();
                    a.goal_pos = pos[i];
                    a.change_pos_speed = 10f;
                    a.style = 0;
                }
                break;
            case 1:
                var pos1 = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.本关行数), 1)[0];
                
                var a1 = global.instance_create(obj_boss3bottle, transform.position + new Vector3(-0.3f,0.3f), Quaternion.identity, "layer_boss", 0).GetComponent<Event_boss3bottle>();
                a1.goal_pos = pos1;
                a1.change_pos_speed = 0.98f * 4f;
                a1.style = 1;
                break;
            case 2:
                var camera_min_pos = global.main_camera_pos + new Vector3(-4, 3);
                var camera_max_pos = global.main_camera_pos + new Vector3(4, -3);
                List<float> pos2 = boss_script.boss_grasscolumn_get(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 },new Vector2Int(1,9),2);
                Vector3[]posarray = new Vector3[]{ new Vector3(pos2[0], camera_min_pos.y), new Vector3(pos2[1], camera_max_pos.y)};
                for (int i = 0; i < pos2.Count; i++)
                {
                    var a2 = global.instance_create(obj_mopao, posarray[i], Quaternion.Euler(new Vector3(0, 0,90 - 180 * i)), "layer_boss", 0);
                }
                break;
        }
    }
}

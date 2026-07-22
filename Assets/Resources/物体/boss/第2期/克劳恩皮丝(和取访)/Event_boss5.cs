using Spine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss5 : MonoBehaviour
{
    [Header("预制体引用")]
    public GameObject obj_boss_image;
    public GameObject obj_boss5huan;
    

    public bool wash_the_fire = false;
    public bool fight = false;
    private int skill_rank = 0;
    public float wash_wait_alltime = 1;
    private float wash_wait_time;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    //立绘放出
    public Sprite[] boss_picture_spr;
    private GameObject boss_picture_obj;
    private bool is_picture_create = false;

    //消失与出现
    private int boss_now_rank = 0;
    public int flag_persistent = -1;
    public float time_persistent = -1;
    private bool infinity_time = false;
    private bool infinity_hp = false;

    //分身
    public Event_boss4 main;
    private SpriteRenderer[] clone_spr = new SpriteRenderer[5];
    private Vector3[] clone_pos;
    [Header("立绘间隔")]
    public float fight_wait_alltime = 0.1f;
    private int clone_nowtime = 0;
    private Transform clone_allobj;
    //移动
    protected float change_pos_time;
    [Header("分身时间")]
    public float change_pos_alltime = 0.25f;
    private bool is_fight_end = false;
    private float smootht;
    // Start is called before the first frame update
    void Start()
    {
        animator = transform.GetComponent<Animator>();
        spriteRenderer = transform.GetComponent<SpriteRenderer>();
        spriteRenderer.color = new Color(1, 1, 1, 0);
        clone_allobj = transform.GetChild(0);
        clone_pos = new Vector3[5]{new Vector3(0.5f,0.6f,0f),new Vector3(0.5f, -0.6f, 0f),new Vector3(1f, 1.4f, 0f),new Vector3(1f, -1.4f, 0f),new Vector3(1.2f, 0f, 0f) };
        for(int i = 0; i < clone_spr.Length; i++)
        {
            clone_spr[i] = clone_allobj.GetChild(i).GetComponent<SpriteRenderer>();
        }
        clone_allobj.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        switch (boss_now_rank)
        {
            case 0:
                if (spriteRenderer.color.a < 1)
                    spriteRenderer.color += new Color(0, 0, 0, 2 * Time.deltaTime);
                else
                {
                    spriteRenderer.color = Color.white;
                    boss_now_rank = 1;
                }
                break;
            case 1:
                if(fight)
                {
                    switch (skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            clone_nowtime = 0;
                            wash_wait_time = 0;
                            break;
                        case 1:
                            if(wash_wait_time <= 0)
                            {
                                if (clone_nowtime < clone_spr.Length - 1)
                                {
                                    scr_boss_picture_create_no_bool(0);
                                    wash_wait_time = fight_wait_alltime;
                                    clone_nowtime += 1;
                                }
                                else
                                {
                                    if (scr_boss_picture_create(0))
                                    {
                                        change_pos_time = 0;
                                        skill_rank = 2;
                                        is_fight_end = false;
                                        animator.Play("取访攻击");
                                    }
                                }
                            }
                            else
                                wash_wait_time -= Time.deltaTime;
                            break;
                        case 3:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1 && !is_fight_end)
                            {
                                is_fight_end = true;
                                change_pos_time = Mathf.Min(change_pos_time, change_pos_alltime);
                            }

                            if(is_fight_end)
                            {
                                if(change_pos_time <= 0)
                                {
                                    fight = false;
                                    is_fight_end = false;
                                    clone_allobj.gameObject.SetActive(false);
                                    animator.Play("取访idle");
                                    skill_rank = 0;
                                }
                                else
                                    change_pos_time -= Time.deltaTime * 2;
                            }
                            else
                                change_pos_time += Time.deltaTime;
                            smootht = Mathf.Clamp01(change_pos_time / change_pos_alltime);
                            for (int i = 0; i < clone_spr.Length; i++)
                            {
                                var pos = clone_pos[i];
                                clone_spr[i].gameObject.transform.position = Vector3.Lerp(transform.position, transform.position + pos, smootht);
                                clone_spr[i].sprite = spriteRenderer.sprite;
                            }
                            break;
                    }
                }
                else if (wash_the_fire)
                {
                    switch (skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            wash_wait_time = wash_wait_alltime;
                            break;
                        case 1:
                            if (wash_wait_time <= 0)
                            {
                                skill_rank = 2;
                                animator.Play("取访蹲起");
                            }
                            else
                                wash_wait_time -= Time.deltaTime;
                            break;
                        case 2:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                wash_the_fire = false;
                                animator.Play("取访idle");
                                skill_rank = 0;
                            }
                            break;
                    }
                }
                break;
            case 2:
                if (spriteRenderer.color.a > 0)
                    spriteRenderer.color -= new Color(0, 0, 0, 2 * Time.deltaTime);
                else
                    Destroy(gameObject);
                break;
        }

        
    }

    public void anim_event(int _event)
    {
        switch (_event)
        {
            case 0:
                Event_boss4huomiao[] huomiaos = GameObject.FindObjectsOfType<Event_boss4huomiao>();
                foreach (Event_boss4huomiao huomiao in huomiaos)
                {
                    var part = global.instance_create(global.obj_partical, huomiao.transform.position, Quaternion.identity, huomiao.GetComponent<SpriteRenderer>().sortingLayerName, 0).GetComponent<Event_partical>();
                    part.anim_name = "水柱";
                    Destroy(huomiao.gameObject);
                }
                break;
            case 1:
                clone_allobj.gameObject.SetActive(true);
                skill_rank = 3;
                break;
            case 2:
                if (main != null)
                {
                    for (int i = 0; i < clone_spr.Length; i++)
                    {
                        var a = global.instance_create(obj_boss5huan, clone_spr[i].transform.position + new Vector3(0, 0.3f), Quaternion.identity, "layer_boss", 0).GetComponent<Event_boss4huan>();
                        a.goal_pos = main.transform.position + new Vector3(0, 0.3f);
                        a.change_pos_speed = 20f;
                        a.style = 0;
                        a.main = main;
                    }

                }
                break;
        }
    }
    private bool scr_boss_picture_create(int pic_num)
    {
        if (!is_picture_create)
        {
            if (boss_picture_obj == null)
            {
                is_picture_create = true;
                boss_picture_obj = global.instance_create(obj_boss_image, new Vector2(global.main_camera_pos.x - 5, transform.position.y), Quaternion.identity, "layer_boss", 0);
                boss_picture_obj.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num];
                boss_picture_obj.GetComponent<Event_boss_image>().is_left = false;
            }
        }
        else if (boss_picture_obj == null)
        {
            is_picture_create = false;
            return true;
        }
        return false;
    }

    private void scr_boss_picture_create_no_bool(int pic_num)
    {
        var obj = global.instance_create(obj_boss_image, new Vector2(global.main_camera_pos.x - 5, transform.position.y), Quaternion.identity, "layer_boss", 0);
        obj.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num];
        obj.GetComponent<Event_boss_image>().is_left = false;
    }
}

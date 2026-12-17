using Spine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Event_boss4qufang : MonoBehaviour
{
    [Header("预制体引用")]
    public GameObject obj_boss_font;
    public Sprite spr_坊子应战;
    public GameObject obj_boss_image;
    public GameObject obj_boss5huan;
    public GameObject obj_shuizhu;
    public GameObject obj_shuiliu_line;
    public GameObject obj_spark_obj;
    [SerializeField] private AudioClip shuiliu_sou;
    [SerializeField] private AudioClip chuxian;
    [SerializeField] private AudioClip fashe;
    [SerializeField] private AudioClip dazhao;
    
    public int event_num = 0;
    public int event_num2 = 0;
    public bool wash_the_fire = false;
    public bool fight = false;
    private int skill_rank = 0;
    public float wash_wait_alltime = 1;
    private float wash_wait_time;
    public bool is_bigfire;
    public Event_boss4bigfire bigfire;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    //立绘放出
    public Sprite[] boss_picture_spr;
    private GameObject boss_picture_obj;
    private bool is_picture_create = false;

    //消失与出现
    public int boss_now_rank = 0;

    //分身
    public Event_boss4 main;
    private Transform main_child;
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
    public Vector3 terrain;
    public Vector3 throw_moon_pos;
    public Vector2Int[] chuchang_pos;
    public float[] chuchang_time;
    public bool is_sanyueliang = false;
    public int style = 0;
    private void Awake()
    {
        main_child = transform.GetChild(0);
        terrain = global.terrian_set(transform.position);
        main_child.localPosition = terrain;
        animator = main_child.GetComponent<Animator>();
        spriteRenderer = main_child.GetComponent<SpriteRenderer>();
        spriteRenderer.color = new Color(1, 1, 1, 0);
        clone_allobj = main_child.GetChild(0);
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
        terrain = global.terrian_set(transform.position);
        main_child.localPosition = terrain;
        if (main)
        {
            if (main.boss_now_rank == 2)
                boss_now_rank = 2;
        }
        else
        {
            boss_now_rank = 2;
        }
        switch (boss_now_rank)
        {
            case 0:
                change_pos_time -= Time.deltaTime;
                if (change_pos_time <= 0)
                {
                    if (skill_rank < 12)
                    {
                        var grass = grass_script.scr_grass(chuchang_pos[skill_rank].x, chuchang_pos[skill_rank].y);
                        shuizhu_part(grass);
                        skill_rank++;
                        change_pos_time = chuchang_time[skill_rank];
                    }
                    else if(skill_rank < chuchang_pos.Length)
                    {
                        if(skill_rank == 16)
                                shuiliu_line_set();
                        if(skill_rank == 23)
                            for (var i = 0; i < 4; i++)
                            {
                                shuiliu_line_set();
                            }
                        change_pos_time = chuchang_time[skill_rank];
                        shuiliu_line_set();
                    }
                    else if(skill_rank == chuchang_pos.Length)
                    {
                        GameWorld.Instance.sound_play(chuxian);
                        var part = global.instance_create_t<UnitScript>(global.obj_partical, main_child.position,
                            Quaternion.identity, "layer_boss", 12);
                        part.GetComponent<Event_partical>().Play("水柱");
                        part.transform.localScale = Vector3.one * 1.5f;
                        skill_rank++;
                        global.instance_create<Event_boss_font>(obj_boss_font, global.main_camera_pos + new Vector3(0, 0, 10), Quaternion.identity, item =>
                        {
                            item.spriteRenderer.sprite = spr_坊子应战;
                        }, o => { global.sorting_set(o, "layer_ui", 0); });
                    }
                }

                if (skill_rank > chuchang_pos.Length)
                {
                    if (spriteRenderer.color.a < 1)
                        spriteRenderer.color += new Color(0, 0, 0, 2 * Time.deltaTime);
                    else
                    {
                        spriteRenderer.color = Color.white;
                        boss_now_rank = 1;
                        skill_rank = 0;
                        change_pos_time = 0;
                        main.is_make_skill_qufang = false;
                    }
                }
                break;
            case 1:
                if(fight)
                {
                    switch (skill_rank)
                    {
                        case 0:
                            spark_create("神具「泄矢的铁轮」", -1, -1);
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
                                        if(style == 2)
                                            main.is_make_skill_qufang = true;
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
                                    animator.Play("取访idle");
                                    clone_allobj.gameObject.SetActive(false);
                                    if (is_sanyueliang)
                                    {
                                        is_sanyueliang = false;
                                        fight = false;
                                        is_fight_end = false;
                                        skill_rank = 0;
                                    }
                                    else if (style == 2)
                                    {
                                        skill_rank = 4;
                                        style = 0;
                                    }
                                    else
                                    {
                                        fight = false;
                                        is_fight_end = false;
                                        skill_rank = 0;
                                        style = style == 0 || style == 2 ? 1 : 2;
                                    }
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
                                clone_spr[i].gameObject.transform.position = Vector3.Lerp(main_child.position, main_child.position + pos, smootht);
                                clone_spr[i].sprite = spriteRenderer.sprite;
                            }
                            break;
                        case 4:
                            change_pos_time = 0;
                            skill_rank = 2;
                            is_fight_end = false;
                            animator.Play("取访攻击");
                            break;
                    }
                }
                else if (wash_the_fire)
                {
                    switch(event_num)
                    {
                        case 0:
                            switch (skill_rank)
                            {
                                case 0:
                                    spark_create("源符「诹访清水」", -1, -1);
                                    event_num2 = 0;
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
                                        event_num = 0;
                                        main.is_make_skill_qufang = false;
                                    }

                                    break;
                            }

                            break;
                        case 1:
                            switch (skill_rank)
                            {
                                case 0:
                                    if (scr_boss_picture_create(0))
                                    {
                                        spark_create("源符「诹访清水」", -1, -1);
                                        skill_rank = 1;
                                        event_num2 = 0;
                                        animator.Play("取访蹲起");
                                    }
                                    break;
                                case 1:
                                    if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                                    {
                                        wash_the_fire = false;
                                        animator.Play("取访idle");
                                        skill_rank = 0;
                                        event_num = 0;
                                        main.is_make_skill_qufang = false;
                                    }

                                    break;
                            }
                            break;
                    }
                }
                else if (is_bigfire)
                {
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                            {
                                spark_create("神祭「扩展御柱」", -1, -1);
                                event_num2 = 3;
                                skill_rank = 1;
                                wash_wait_time = 4f;
                                clone_nowtime = 1;
                                smootht = 0.5f;
                            }

                            break;
                        case 1:
                            if (clone_nowtime == 1)
                            {
                                smootht -=  Time.deltaTime;
                                if (smootht <= 0)
                                {
                                    smootht = 0;
                                    clone_nowtime = 0;
                                    var part = global.instance_create_t<UnitScript>(global.obj_partical, transform.position + terrain,
                                        Quaternion.identity, "layer_boss", 10);
                                    part.GetComponent<Event_partical>().Play("水柱");
                                    part.transform.localScale = Vector3.one * 1.5f;
                                }
                            }
                            if (wash_wait_time <= 0)
                            {
                                if (scr_boss_picture_create(0))
                                {
                                    skill_rank = 2;
                                    if (bigfire)
                                    {
                                        var _part = global.instance_create_t<UnitScript>(obj_shuizhu, bigfire.transform.position,
                                            Quaternion.identity,
                                            "layer_boss", 12);
                                        _part.transform.GetChild(0).GetComponent<Event_boss4shuiliu>().huomiao =
                                            bigfire.gameObject;
                                        _part.transform.localScale = Vector3.one * 1.5f;
                                    }
                                }
                            }
                            else
                            {
                                if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                                {
                                    animator.Play("取访蹲起",0,0);
                                }
                                wash_wait_time -= Time.deltaTime;
                            }
                            break;
                        case 2:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("取访蹲起",0,0);
                                skill_rank++;
                            }

                            break;
                        case 3:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                wash_the_fire = true;
                                animator.Play("取访idle");
                                event_num2 = 0;
                                event_num = 0;
                                skill_rank = 1;
                                wash_wait_time = 0;
                                is_bigfire = false;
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

    public void anim_event()
    {
        switch (event_num2)
        {
            case 0:
                GameWorld.Instance.sound_play(shuiliu_sou);
                switch (event_num)
                {
                    case 0:
                        foreach (var component in collision_script.obstancle_all.Values)
                        {
                            if (component is Event_boss4huomiao huomiao)
                            {
                                global.instance_create_t<UnitScript>(obj_shuizhu, huomiao.transform.position,
                                    Quaternion.identity,
                                    global.scr_layer_change_update(huomiao.transform.position, "boss"), 12);
                            }
                        }
                        break;
                    case 1:
                        var part = global.instance_create_t<UnitScript>(global.obj_partical, throw_moon_pos + global.terrian_set(throw_moon_pos),
                            Quaternion.identity, global.scr_layer_change_update(throw_moon_pos, "boss"), 12);
                        part.GetComponent<Event_partical>().Play("水柱");
                        part.transform.localScale = Vector3.one * 1.2f;
                        break;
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
                        var (a, _) = global.instance_create<Event_boss4huan>(obj_boss5huan, clone_spr[i].transform.position + new Vector3(0, 0.3f), Quaternion.identity, item =>
                        {
                            item.goal_pos = main.transform.position + new Vector3(0, 0.3f);
                            item.change_pos_speed = 20f;
                        }, o => { global.sorting_set(o, "layer_boss", 0); });
                        if (is_sanyueliang)
                            a.style = 0;
                        else
                            a._style = style == 2 ? 1 : style;
                        if (i == 0)
                            a.boss5 = this;
                        a.main = main;
                        a.Start_Init();
                    }
                    GameWorld.Instance.sound_play(fashe);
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
                GameWorld.Instance.sound_play(dazhao);
                is_picture_create = true;
                boss_picture_obj = global.instance_create_t<UnitScript>(obj_boss_image, new Vector2(global.main_camera_pos.x - 5, transform.position.y), Quaternion.identity, "layer_boss", 0);
                boss_picture_obj.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num];
                boss_picture_obj.GetComponent<Event_boss_image>().is_right = false;
boss_picture_obj.GetComponent<Event_boss_image>().Start_Init();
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
        GameWorld.Instance.sound_play(dazhao);
        var obj = global.instance_create_t<UnitScript>(obj_boss_image, new Vector2(global.main_camera_pos.x - 5, transform.position.y), Quaternion.identity, "layer_boss", 0, null, item =>
        {
            item.GetComponent<SpriteRenderer>().sprite = boss_picture_spr[pic_num];
            item.GetComponent<Event_boss_image>().is_right = false;
item.GetComponent<Event_boss_image>().Start_Init();
        });
    }

    private void shuizhu_part(Vector3 pos)
    {
        global.instance_create_t<UnitScript>(obj_shuizhu, pos,
            Quaternion.identity,
            global.scr_layer_change_update(pos, "boss"), 12);
    }

    private void shuiliu_line_set()
    {
        var _x = 1;
        if (chuchang_pos[skill_rank].x == -1)
            _x = 9;
        var a = Instantiate(obj_shuiliu_line,Vector3.zero, Quaternion.identity).GetComponent<Event_boss4shuizhu_line>();
        a.pos = new Vector2Int(_x,chuchang_pos[skill_rank].y);
        a.fangxiang = chuchang_pos[skill_rank].x;
        skill_rank++;
    }
    private void spark_create(string spark_str,int shang, int you)
    {
        var a=  Instantiate(obj_spark_obj,transform.position,Quaternion.identity).GetComponent<Event_boss_spark>();
        a.tmp.text =  spark_str;
        a.set_pos(shang,you);
    }
}

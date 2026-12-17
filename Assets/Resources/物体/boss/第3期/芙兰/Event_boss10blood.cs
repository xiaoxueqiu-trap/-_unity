using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Event_boss10blood : boss_blood_parent
{
    [Header("预制体引用")]
    public GameObject boss;
    public Sprite font_spr;
    [SerializeField] private GameObject 白屏;
    private float appear_time = 4f;
    private GameObject jieduan;
    private Transform gunzi;
    private Event_boss10 fulan;
    
    public SpriteRenderer huawen_sr;
    public SpriteRenderer chibang_sr;
    private Animator animator;
    private Event_whitescreen white;

    private bool is_default = false;
    private bool is_xuekuang_appear = false;
    private bool is_no_music = false;

    private float alpha = 0;
    private bool is_alpha = false;
    [Header("不夜城")]
    public int is_buyechen = 0;
    private int buyechen_rank = 0;
    [Header("白条追赶")]
    public float white_speed = 0.45f;      //白条每秒减少的比例（1 = 满条）

    protected override void Awake()
    {
        base.Awake();
        var main = transform.Find("main");
        jieduan = main.Find("jieduan").gameObject;
        gunzi = jieduan.transform.Find("gunzi");

        animator = GetComponent<Animator>();

        scr_alpha_change(alpha);
        
        xuekuang_sr.color = new Color(1, 1, 1, 0);
    }

    // Update is called once per frame
    void Update()
    {
        if (!is_default)
        {
            appear_time -= Time.deltaTime;
            if (appear_time <= 0)
            {
                global.infinity_flag = 1;
                var a = create_boss(boss, new Vector2(4.3f,3), font_spr,0);
                if (a is Event_boss10 df)
                {
                    fulan = df;
                    df.blood = this;
                }
                a.temp_sortingOrder = 0;
                
                var stage = fulan.allstage;
                switch (stage)
                {
                    case 0:
                        Destroy(gunzi.gameObject);
                        break;
                    case 1:
                        gunzi.localPosition = new UnityEngine.Vector3(0f, 0f);
                        break;
                    default:
                        for (var i = 1; i < stage; i++)
                        {
                            global.instance_create<UnitScript>(gunzi.gameObject, jieduan.transform.position + new UnityEngine.Vector3(-2.49f + 4.98f / stage * i, 0), UnityEngine.Quaternion.identity, null,
                                o => { o.transform.SetParent(jieduan.transform); });
                        }
                        Destroy(gunzi.gameObject);
                        break;
                }
                animator.Play("翅膀");
                is_default = true;
            }
        }
        else
        {
            if(!is_alpha)
            {
                if (alpha < 1)
                {
                    alpha += Time.deltaTime * 3f;
                }
                else
                {
                    alpha = 1;
                    is_alpha = true;
                }
                scr_alpha_change(alpha);
            }
        }
        
        if (is_get_main_boss)
        {
            if (main_boss == null)
            {
                Destroy(gameObject);
                return;
            }
            var allhp = main_boss.hp;
            var now_progress = allhp / hp;
            //黄条瞬间到位
            mask.localScale = new Vector3(now_progress, 2, 1);

            //白条：掉血后停顿一下，再慢慢缩到黄条的位置；回血/初始化时直接对齐
            if (white_mask != null)
            {
                if (is_buyechen == 0)
                {
                    var ws = white_mask.localScale;
                    if (ws.x > now_progress + 0.0001f)
                    {
                        ws.x = Mathf.MoveTowards(ws.x, now_progress, white_speed * Time.deltaTime);
                    }
                    else if (ws.x < now_progress)
                        ws.x = now_progress;

                    white_mask.localScale = new Vector3(ws.x, ws.y, ws.z);
                }
                else
                {
                    var ws = white_mask.localScale;
                    switch (buyechen_rank)
                    {
                        case 0:
                            if (ws.x < 1)
                            {
                                ws.x = Mathf.MoveTowards(ws.x, 1, 3 * Time.deltaTime);
                            }
                            else
                            {
                                buyechen_rank++;
                                ws.x = 1;
                            }
                            break;
                        case 1:
                            if (is_buyechen == 2)
                            {
                                if (ws.x > 0)
                                {
                                    ws.x = Mathf.MoveTowards(ws.x, 0, 1f / 30f * Time.deltaTime);
                                }
                                else
                                {
                                    buyechen_rank++;
                                    white = global.instance_create<Event_whitescreen>(白屏, global.main_camera_pos + new Vector3(-5.5f, 3f, 2),
                                        Quaternion.identity, null , o => global.sorting_set(o, "layer_win", 0)).return_obj
                                        .GetComponent<Event_whitescreen>();
                                    white.d_alpha = 0.2f;
                                    ws.x = 0;
                                }
                            }
                            break;
                        case 2:
                            if (white)
                            {
                                if (!is_no_music)
                                {
                                    if (GameWorld.Instance.music_volume_change(4, -1))
                                    {
                                        is_no_music = true;
                                    }
                                }
                                if (white.white_is_ok)
                                {
                                    SceneManager.LoadScene(global.fight_data.next_room);
                                }
                            }
                            break;
                    }
                    
                    white_mask.localScale = new Vector3(ws.x, ws.y, ws.z);
                }
            }
        }

        if (!is_xuekuang_appear)
        {
            if (xuekuang_sr.color.a < 1)
                xuekuang_sr.color += new Color(0, 0, 0, 2 * Time.deltaTime);
            else
            {
                xuekuang_sr.color = Color.white;
                is_xuekuang_appear = true;
            }
        }
    }

    void scr_alpha_change(float alpha)
    {
        if (alpha > 0f)
            jieduan.SetActive(true);
        else
            jieduan.SetActive(false);
        xuetiao_sr.color = new Color(1, 1, 1, alpha);
        white_xuetiao_sr.color = new Color(1, 1, 1, alpha);
        huawen_sr.color = new Color(1, 1, 1, alpha);
        chibang_sr.color = new Color(1, 1, 1, alpha);
    }
}

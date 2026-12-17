using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss7blood : boss_blood_parent
{
    public GameObject[] boss;
    public Sprite[] font;
    public Vector2[] boss_pos;

    private List<bossparent> boss_parent = new List<bossparent>();
    public Event_boss7blood_bianse xuetiao_event;
    public Event_boss7blood_bianse xuetiaokuang_event;

    private bool is_xuekuang_appear = false;
    private int bgm_rank = 0;
    public int rank = 0;
    public bool is_ok = true;
    private float alpha = 0;
    private float bgm_time = 0;
    [Header("白条追赶")]
    public float white_speed = 0.45f;      //白条每秒减少的比例（1 = 满条）
    public float white_delay_time = 0.35f; //掉血后白条停顿时间
    private float white_delay = 0f;
    private float last_progress = 1f;
    private SpriteRenderer white_sr;
    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        global.infinity_flag = 1;
        var _white_t = transform.Find("main/white_xuetiao");
        if (_white_t != null)
            white_sr = _white_t.GetComponent<SpriteRenderer>();
        xuetiao_sr.color = new Color(1, 1, 1, alpha);
        if (white_sr != null)
            white_sr.color = new Color(1, 1, 1, alpha);
        xuekuang_sr.color = new Color(1, 1, 1, 0);
    }

    // Update is called once per frame
    void Update()
    {
        float[] _time = new float[] { 7.4f , 13.5f , 52.4f , 77f};
        if (bgm_rank < _time.Length)
        {
            if (is_bgm_change)
            {
                if (GameWorld.Instance.bgm_point_set_event(_time[bgm_rank]))
                {
                    bgm_rank++;
                }
            }
            else
            {
                bgm_time += Time.deltaTime;
                if (bgm_time >= _time[bgm_rank])
                {
                    bgm_rank++;
                }
            }
        }

        if (bgm_rank != rank && is_ok)
        {
            int num = 0;
            switch (rank)
            {
                case 0:
                    if (alpha < 1)
                    {
                        alpha += Time.deltaTime * 3f;
                    }
                    else
                    {
                        alpha = 1;
                        rank++;
                    }
                    xuetiao_sr.color = new Color(1, 1, 1, alpha);
                    if (white_sr != null)
                        white_sr.color = new Color(1, 1, 1, alpha);
                    break;
                case 1:
                    bianse();
                    num = 0;
                    boss_parent.Add(create_boss(boss[num], boss_pos[num], font[num]));
                    is_ok = false;
                    break;
                case 2:
                    bianse();
                    num = 1;
                    boss_parent.Add(create_boss(boss[num], boss_pos[num], font[num],1,true));
                    is_ok = false;
                    break;
                case 3:
                    bianse();
                    num = 2;
                    boss_parent.Add(create_boss(boss[num], boss_pos[num], font[num],-1,true));
                    is_ok = false;
                    break;
                case 4:
                    bianse();
                    num = 3;
                    boss_parent.Add(create_boss(boss[num], boss_pos[num], font[num],0,false,true));
                    is_ok = false;
                    break;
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
            if (allhp <= 0)
            {
                Destroy(gameObject);
                return;
            }
            else
            {
                var now_progress = allhp / hp;
                mask.localScale = new Vector3(now_progress, 2, 1);
                //白条：掉血后停顿一下，再慢慢缩到黄条的位置；回血时直接对齐
                if (white_mask != null)
                {
                    if (now_progress < last_progress)
                        white_delay = white_delay_time;
                    last_progress = now_progress;

                    var ws = white_mask.localScale;
                    if (ws.x > now_progress + 0.0001f)
                    {
                        if (white_delay > 0f)
                            white_delay -= Time.deltaTime;
                        else
                            ws.x = Mathf.MoveTowards(ws.x, now_progress, white_speed * Time.deltaTime);
                    }
                    else if (ws.x < now_progress)
                        ws.x = now_progress;
                    white_mask.localScale = new Vector3(ws.x, 2, 1);
                }
                if(now_progress <= 0.5f && bgm_rank != 5)
                {
                    
                    bgm_rank = 5;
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
    void bianse()
    {
        xuetiaokuang_event.waitT = true;
        xuetiao_event.waitT = true;
    }
}

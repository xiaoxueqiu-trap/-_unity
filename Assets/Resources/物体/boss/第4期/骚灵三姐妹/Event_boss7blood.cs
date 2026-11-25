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
    // Start is called before the first frame update
    void Start()
    {
        global.infinity_flag = 1;
        xuetiao_sr.color = new Color(1, 1, 1, alpha);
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

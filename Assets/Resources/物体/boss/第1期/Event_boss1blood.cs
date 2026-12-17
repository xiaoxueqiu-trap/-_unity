using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss1blood : boss_blood_parent
{
    public GameObject boss;
    private bool is_default = false;
    private bool is_xuekuang_appear = false;

    private float alpha = 0;
    private bool is_alpha = false;

    private float appear_time = 2f;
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
        if (!is_default)
        {
            appear_time -= Time.deltaTime;
            if (appear_time <= 0)
            {
                var a = create_boss(boss, new Vector2(4.3f,4), null,1);
                a.temp_sortingOrder = 1;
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
                xuetiao_sr.color = new Color(1, 1, 1, alpha);
                if (white_sr != null)
                    white_sr.color = new Color(1, 1, 1, alpha);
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
                    white_mask.localScale = new Vector3(ws.x, mask.localScale.y, ws.z);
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
}

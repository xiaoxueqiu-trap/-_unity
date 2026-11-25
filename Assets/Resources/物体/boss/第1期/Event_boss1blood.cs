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

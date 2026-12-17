using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_boss7_2changdi : UnitScript
{
    private bool is_ok = false;
    public int style = 0;
    private SpriteRenderer re;

    [Header("换行加速时间")]
    public float make_speedup_alltime = 3;
    [Header("变大时间")]
    public float make_healthup_alltime = 3;
    private float make_speedup_time;

    private void Awake()
    {
        re = GetComponent<SpriteRenderer>();
    }

    protected override void On_Start_Init()
    {

        if (style == 0)
        {
            change_line();
            make_speedup_time = make_speedup_alltime;
            global.boss_speedup += 1;
        }
        else
        {
            make_speedup_time = make_healthup_alltime;
            global.boss_healthup += 1;
        }
    
    }


    private void Update()
    {
        make_speedup_time -= Time.deltaTime;
        if (!is_ok)
        {
            if (make_speedup_time <= 0)
            {

                is_ok = true;
                if (style == 0)
                {
                    change_line();
                    global.boss_speedup = Mathf.Max(global.boss_speedup - 1, 0);
                }
                else
                {
                    global.boss_healthup = Mathf.Max(global.boss_healthup - 1, 0);
                }
            }
        }
        else
        {
            if(re.color.a > 0)
                re.color -= new Color(0, 0, 0, 1) * Time.deltaTime;
            else
                Destroy(gameObject);
        }
    }
    private void change_line()
    {
        var c = zombie_normal.zombie_all;
        foreach (var z in c)
        {
            z.change_line_set();
        }
    }
}

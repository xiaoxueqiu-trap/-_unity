using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_scene_windowsblack_change : UnitScript
{
    [Header("是否出现")]
    public bool is_appear = true;
    [Header("是否消失")]
    public bool is_disappear = true;
    [Header("第几波出现,0为关卡末尾出,-1直接出")]
    public int flag;
    [Header("达到该波后多少秒后消失")]
    public float disaappear_time;
    [Header("达到该波后多少秒后出现")]
    public float appear_time;
    [Header("多少波出现，-1无限")]
    public int flag_persistent = -1;
    [Header("过程进行时间")]
    public float change_pos_alltime = 1;
    private float change_pos_time;
    private float change_pos_time2;

    private bool is_black = false;
    private bool is_unblack = false;
    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        change_pos_time = change_pos_alltime;
        change_pos_time2 = 0;
    }
    // Update is called once per frame
    void Update()
    {
        if (global.process != 6)
            return;

        if (is_disappear && !is_black)
        {
            if ((flag <= global.flag && flag > 0) || (flag == 0 && global.is_win > 0) || flag == -1)
            {
                disaappear_time -= Time.deltaTime;
                if (disaappear_time <= 0)
                {
                    if (change_pos_time > 0)
                    {
                        float t = Mathf.Clamp01(change_pos_time / change_pos_alltime);
                        change_pos_time -= Time.deltaTime;
                        global.ui.windows_black_alpha_set(t);
                    }
                    else
                    {
                        is_black = true;
                        global.ui.windows_black_alpha_set(0);
                        global.is_windowblack_none = true;
                    }
                }
            }
        }
        else
            is_black = true;

        if(is_appear && !is_unblack && flag_persistent != -1)
        {
            if ((flag + flag_persistent <= global.flag && flag > 0) || (flag <= 0 && global.is_win > 0) || flag == -1)
            {
                appear_time -= Time.deltaTime;
                if (appear_time <= 0)
                {
                    if (change_pos_time2 < change_pos_alltime)
                    {
                        float t = Mathf.Clamp01(change_pos_time2 / change_pos_alltime);
                        change_pos_time2 += Time.deltaTime;
                        global.ui.windows_black_alpha_set(t);
                    }
                    else
                    {
                        global.ui.windows_black_alpha_set(1);
                        global.is_windowblack_none = false;
                        is_unblack = true;
                    }
                }
            }
        }
        else
            is_unblack = true;

        if (is_black && is_unblack)
        {
            Destroy(gameObject);
        }
    }
}

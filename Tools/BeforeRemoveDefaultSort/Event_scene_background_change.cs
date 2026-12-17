using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Event_scene_background_change : UnitScript
{
    [Header("预制体引用")]
    public GameObject obj_boss_font;

    [Header("消失背景")]
    public SpriteRenderer[] disappear_spr;
    [Header("出现背景")]
    public SpriteRenderer[] appear_spr;
    [Header("第几波出现,0为关卡末尾出,-1直接出")]
    public int flag;
    [Header("出现时字体精灵")]
    public Sprite Font_sprite;
    [Header("字体精灵大小")]
    public Vector3 Font_size = Vector3.one;
    [Header("字体持续时间")]
    public float Font_time = 2f;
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
    private bool is_font = false;

    private bool is_active = false;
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

        if (disappear_spr.Length > 0 && !is_black)
        {
            if ((flag <= global.flag && flag > 0) || (flag <= 0 && global.is_win > 0) || flag == -1)
            {
                disaappear_time -= Time.deltaTime;
                if (disaappear_time <= 0)
                {

                    if (change_pos_time > 0 && change_pos_alltime > 0)
                    {
                        float t = Mathf.Clamp01(change_pos_time / change_pos_alltime);
                        change_pos_time -= Time.deltaTime;
                        for (var i = 0; i < disappear_spr.Length; i++)
                            disappear_spr[i].color = new Color(1, 1, 1, t);
                    }
                    else
                    {
                        is_black = true;
                        for (var i = 0; i < disappear_spr.Length; i++)
                        {
                            disappear_spr[i].color = new Color(1, 1, 1, 0);
                            disappear_spr[i].gameObject.SetActive(false);
                        }
                    }
                }
            }
        }
        else
            is_black = true;

        if (appear_spr.Length > 0 && !is_unblack && flag_persistent != -1)
        {
            if ((flag + flag_persistent <= global.flag && flag > 0) || (flag <= 0 && global.is_win > 0) || flag == -1)
            {
                appear_time -= Time.deltaTime;
                if (appear_time <= 0)
                {
                    if (Font_sprite != null)
                    {
                        if (!is_font)
                        {
                            is_font = true;
                            global.instance_create<Event_boss_font>(obj_boss_font, global.main_camera_pos + new Vector3(0, 0, 10), Quaternion.identity, item =>
                            {
                                item.spriteRenderer.sprite = Font_sprite;
                                item._time = Font_time;
                                item.transform.localScale = Font_size;
                            }, o => { global.sorting_set(o, "layer_ui", 0); });
                        }
                    }

                    if (!is_active)
                    {
                        is_active = true;
                        for (var i = 0; i < appear_spr.Length; i++)
                            appear_spr[i].gameObject.SetActive(true);
                    }
                    
                    if (change_pos_time2 < change_pos_alltime && change_pos_alltime > 0)
                    {
                        float t = Mathf.Clamp01(change_pos_time2 / change_pos_alltime);
                        change_pos_time2 += Time.deltaTime;
                        for (var i = 0; i < appear_spr.Length; i++)
                        {
                            appear_spr[i].color = new Color(1, 1, 1, t);
                        }
                    }
                    else
                    {
                        for (var i = 0; i < appear_spr.Length; i++)
                            appear_spr[i].color = Color.white;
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

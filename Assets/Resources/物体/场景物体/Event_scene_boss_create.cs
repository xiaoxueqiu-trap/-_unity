using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Event_scene_boss_create : MonoBehaviour
{
    [Header("预制体引用")]
    public GameObject obj_boss_font;

    [Header("第几波出现,0为关卡末尾出")]
    public int flag;
    [Header("达到该波后多少秒后出现")]
    public float appear_time;
    [Header("boss是谁")]
    public GameObject boss_obj;
    [Header("字体精灵")]
    public Sprite Font_sprite;
    [Header("boss距离camera位置")]
    public Vector2 boss_des_pos = new Vector2(5-0.7f,0);
    [Header("持续多少波消失，-1无限")]
    public int flag_persistent = -1;
    [Header("多少秒后消失，-1无限")]
    public float time_persistent = -1;
    [Header("血量，-1无血且无判定体积")]
    public float hp = -1;
    [Header("假血条物体")]
    public GameObject blood;
    [Header("需要传递的场景windows_bla")]
    public GameObject obj_scene_window_bla;
    [Header("需要传递的场景背景")]
    public GameObject obj_scene_bac;

    private boss_blood_parent blood_obj;
    void Start()
    {
        if (blood != null)
            global.no_win += 1;
    }
    // Update is called once per frame
    void Update()
    {
        if (global.process != 6)
            return;

        if ((flag <= global.flag && flag > 0) || (flag <= 0 && global.is_win > 0))
        {
            if (blood && blood_obj == null)
                blood_obj = global.instance_create(blood, global.main_camera_pos + new Vector3(0, -2.95f, 10), Quaternion.identity, "layer_ui", 0).GetComponent<boss_blood_parent>();
            appear_time -= Time.deltaTime;
            if(appear_time <= 0 )
            {
                var boss = global.instance_create(boss_obj, global.main_camera_pos + new Vector3( boss_des_pos.x, boss_des_pos.y,10), Quaternion.identity, "layer_boss", 0).GetComponent<bossparent>();
                if (flag_persistent <= -1)
                    boss.flag_persistent = -1;
                else
                    boss.flag_persistent = flag_persistent + flag;
                boss.time_persistent = time_persistent;
                boss.hp = hp;
                boss.allhp = hp;
                boss.flag = flag;
                if(obj_scene_bac)
                    boss.obj_scene_bac = obj_scene_bac;
                if(obj_scene_window_bla)
                    boss.obj_scene_windowbla = obj_scene_window_bla;
                if(Font_sprite != null)
                    global.instance_create(obj_boss_font, global.main_camera_pos + new Vector3(0,0,10), Quaternion.identity, "layer_ui", 0).GetComponent<Event_boss_font>().sprite = Font_sprite;
                if (blood_obj != null)
                {
                    blood_obj.boss = boss;
                    global.infinity_flag = 1;
                }
                Destroy(gameObject);
            }
        }
    }
}

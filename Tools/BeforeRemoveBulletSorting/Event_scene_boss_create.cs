using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Event_scene_boss_create : UnitScript
{
    [Header("预制体引用")]
    public GameObject obj_boss_font;
    [Header("第几波出现,0为关卡末尾出")]
    public int flag;
    [Header("达到该波后多少秒后出现")]
    public float appear_time;
    [Header("boss或血条物体")]
    public GameObject boss_obj;
    [Header("boss是否占两行")]
    public bool is_two_lines = false;
    [Header("是否有血条")]
    public bool is_blood;
    [Header("字体精灵")]
    public Sprite Font_sprite;
    [Header("boss实际距相机dx和草地y")]
    public Vector2 boss_des_pos = new Vector2(4.12f,3);
    [Header("持续多少波消失，-1无限")]
    public int flag_persistent = -1;
    [Header("多少秒后消失，-1无限")]
    public float time_persistent = -1;
    [Header("血量，-1无血且无判定体积")]
    public float hp = -1;
    [Header("需要传递的场景windows_bla")]
    public GameObject[] obj_scene_window_bla;
    [Header("需要传递的场景背景")]
    public GameObject[] obj_scene_bac;
    [Header("需要传递的音乐")]
    public GameObject[] obj_scene_mus;
    [Header("曲子在此波是否更换")]
    public bool is_bgm_change;
    protected override void On_Start_Init()
    {
        if (is_blood)
            global.no_win += 1;
    }
    // Update is called once per frame
    void Update()
    {
        if (global.process != 6)
            return;

        if ((flag <= global.flag && flag > 0) || (flag <= 0 && global.is_win > 0))
        {
            appear_time -= Time.deltaTime;
            if (appear_time <= 0)
            {
                if (is_blood)
                {
                    global.instance_create<boss_blood_parent>(boss_obj, global.main_camera_pos + new Vector3(0, -2.95f, 10), Quaternion.identity, item =>
                    {
                        item.hp = hp;
                        item.obj_scene_bac = obj_scene_bac;
                        item.obj_scene_window_bla = obj_scene_window_bla;
                        item.obj_scene_mus = obj_scene_mus;
                        item.obj_boss_font = obj_boss_font;
                        item.is_bgm_change = is_bgm_change;
                    }, o => { global.sorting_set(o, "layer_ui", 0); });
                }
                else
                {
                    global.instance_create<bossparent>(boss_obj, new Vector3(global.main_camera_pos.x + boss_des_pos.x, grass_script.scr_grass(0, boss_des_pos.y).y), Quaternion.identity, item =>
                    {
                        if (flag_persistent <= -1)
                            item.flag_persistent = -1;
                        else
                            item.flag_persistent = flag_persistent + flag;
                        item.time_persistent = time_persistent;
                        item.hp = hp;
                        item.allhp = hp;
                        item.flag = flag;
                        if (obj_scene_bac.Length>0)
                            item.obj_scene_bac = obj_scene_bac;
                        if (obj_scene_window_bla.Length>0)
                            item.obj_scene_windowbla = obj_scene_window_bla;
                        if (obj_scene_mus.Length>0)
                            item.obj_scene_mus = obj_scene_mus;
                        item.is_two_line = is_two_lines;
                    }, o => { global.sorting_set(o, "layer_boss", 0); });
                    if (Font_sprite != null)
                        global.instance_create<Event_boss_font>(obj_boss_font, global.main_camera_pos + new Vector3(0, 0, 10), Quaternion.identity, item =>
                        {
                            item.spriteRenderer.sprite = Font_sprite;
                        }, o => { global.sorting_set(o, "layer_ui", 0); });
                }
                Destroy(gameObject);
            }
        }
    }
}

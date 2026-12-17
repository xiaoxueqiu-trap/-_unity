using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class boss_blood_parent : UnitScript
{
    [HideInInspector] public GameObject obj_boss_font;
    [HideInInspector] public float hp = 1000f;
    [HideInInspector] public GameObject[] obj_scene_bac;
    [HideInInspector] public GameObject[] obj_scene_window_bla;
    [HideInInspector] public GameObject[] obj_scene_mus;
    [HideInInspector] public bool is_bgm_change;
    public static bool blood_is_appear;
    protected bossparent main_boss;//±¾Ìå
    protected bool is_get_main_boss = false;
    public Transform mask;
    public Transform white_mask;
    public SpriteRenderer xuetiao_sr;
    public SpriteRenderer white_xuetiao_sr;
    public SpriteRenderer xuekuang_sr;

    protected virtual void Awake()
    {
        blood_is_appear = true;
    }

    protected bossparent create_boss(GameObject boss_obj, Vector2 boss_des_pos, Sprite Font_sprite,int depth = 0,bool is_two_lines = false,bool is_fanmian = false)
    {
        var (boss, _) = global.instance_create<bossparent>(boss_obj, new Vector3(global.main_camera_pos.x + boss_des_pos.x, grass_script.scr_grass(0, boss_des_pos.y).y), Quaternion.identity, item =>
        {
            item.hp = hp;
            item.allhp = hp;
            if (obj_scene_bac.Length > 0)
                item.obj_scene_bac = obj_scene_bac;
            if (obj_scene_window_bla.Length > 0)
                item.obj_scene_windowbla = obj_scene_window_bla;
            if (obj_scene_mus.Length > 0)
                item.obj_scene_mus = obj_scene_mus;
            item.is_two_line = is_two_lines;
            if (main_boss)
                item.other_gongyuan = main_boss;
            else
            {
                main_boss = item;
                is_get_main_boss = true;
            }
        }, o => { if (is_fanmian)
                o.transform.localScale = Vector3.Scale(o.transform.localScale, new Vector3(-1, 1, 1));; global.sorting_set(o, "layer_boss", depth); });
        if (Font_sprite != null)
            global.instance_create<Event_boss_font>(obj_boss_font, global.main_camera_pos + new Vector3(0, 0, 10), Quaternion.identity, item =>
            {
                item.spriteRenderer.sprite = Font_sprite;
            }, o => { global.sorting_set(o, "layer_ui", 0); });
        return boss;
    }

    private void OnDestroy()
    {
        blood_is_appear = false;
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss7_1zidan : boss_bullet_paret
{
    [Header("子特效")]
    public GameObject obj_texiao;

    [Header("音符贴图")]
    public Sprite[] sprites;

    [Header("结束动画时间")]
    public float end_time;
    
    [Header("图偏移")]
    public Vector3 pic_offset = new Vector3(0, 0.27f, 0);
    private float temp_time;
    private int spr_num;

    public Event_boss7_1fashe fashe;
    public GameObject all;
    private Transform visual;
    public SpriteRenderer re;

    private float new_angle = 0;
    public float image_angle_speed = -180;
    private int jump = 0;


    private void Awake()
    {
        visual = transform.GetChild(0);
        re = visual.GetComponent<SpriteRenderer>();
        spr_num = UnityEngine.Random.Range(0, sprites.Length);
        re.sprite = sprites[spr_num];
        transform.position = all.transform.position + new Vector3(global.grass_dx, 1);
        visual.localPosition = global.terrian_set(transform.position) + pic_offset;

        goal_pos = all.transform.position;
        change_pos_speed = 10f; // 重力
        top = 0;
        style = 1;
    }
    
    protected override void Update()
    {
        base.Update();
        visual.localPosition = global.terrian_set(transform.position) + pic_offset;

        new_angle -= image_angle_speed * Time.deltaTime;
        visual.rotation = Quaternion.Euler(new Vector3(0, 0, new_angle));

        switch (jump)
        {
            case 0:
                if (is_throw)
                    land();
                break;
            case 1:
                temp_time -= Time.deltaTime;
                if (temp_time <= end_time)
                {
                    re.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                    fashe.is_ok = 2;
                    fashe.transform.position = new Vector3(goal_pos.x + global.grass_dx, all.transform.position.y + top + global.terrian_set(transform.position).y) + fashe.pic_offset;
                    fashe.transform.localScale = Vector3.Scale(fashe.transform.localScale, new Vector3(-1, 1, 1));
                    fashe.gameObject.SetActive(true);
                    jump = 2;
                }
                break;
        }
    }

    private void land()
    {
        is_throw = false;
        boss_script.plant_kill(goal_pos, goal_pos);
        var (part, _) = global.instance_create<Event_partical>(obj_texiao, goal_pos + global.terrian_set(goal_pos), Quaternion.identity, item =>
        {
        }, o => { global.sorting_set(o, "layer_partical", 0); });
        if (part != null)
            part.Play("击中");
        spr_num = spr_num == 1 ? 0 : 1;
        re.sprite = sprites[spr_num];

        goal_pos += new Vector3(-global.grass_dx * 2, 0);
        top = 1f;
        phy_calculate();
        if (goal_pos.x < grass_script.scr_grass(0.5f, 0, false).x)
        {
            temp_time = change_pos_alltime / 2;
            jump += 1;
        }
    }
}

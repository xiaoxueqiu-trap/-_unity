using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_boss4movemoon : boss_bullet_paret 
{
    public int rank = 0;
    [Header("月球移动等待时间")]
    private float allt = 2f;
    [Header("图偏移")]
    public Vector3 pic_offset = new Vector3(0, 0.3f, 0);
    private float t = 0f;
    private Vector3[] move_pos;

    private float new_angle = 0;
    public float image_angle_speed = 180;

    private Vector3 part_pos;
    private SortingGroup sortingGroup;
    public int flag_persistent;
    private Transform main;

    public SpriteRenderer re;
    // Start is called before the first frame update
    private void Awake()
    {
        sortingGroup = GetComponent<SortingGroup>();
        main = transform.GetChild(0);
        var layer_id = global.scr_layer_change_update(transform.position, "boss");
        sortingGroup.sortingLayerName = layer_id;
        var terrian = global.terrian_set(transform.position);
        main.localPosition = terrian + pic_offset;
    }

    protected override void On_Start_Init()
    {
        base.On_Start_Init();
        move_pos = new Vector3[] { grass_script.scr_grass(1, global.fight_data.行数), grass_script.scr_grass(1, 1) , grass_script.scr_grass(9, 1), grass_script.scr_grass(9, global.fight_data.行数) };
        t = allt;
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        var layer_id = global.scr_layer_change_update(transform.position, "boss");
        sortingGroup.sortingLayerName = layer_id;
        var terrian = global.terrian_set(transform.position);
        main.localPosition = terrian + pic_offset;
        if (flag_persistent <= global.flag)
        {
            if(re.color.a > 0)
                re.color -= new Color(0, 0, 0, 2) * Time.deltaTime;
            else
                Destroy(gameObject);
        }
        if (is_throw)
        {
            if (t < 0)
            {
                t = allt;
                rank += 1;

                if (rank >= move_pos.Length)
                    rank = 0;

                goal_pos = move_pos[rank];
                change_pos_time_ = 1f;
                style = 0;
                is_throw = false;
            }
            else
            {
                t -= Time.deltaTime;
            }
        }
        else
        {
            if (rank < 2)
                new_angle -= image_angle_speed * Time.deltaTime;
            else
                new_angle += image_angle_speed * Time.deltaTime;
            main.rotation = Quaternion.Euler(new Vector3(0, 0, new_angle));

            var pos = grass_script.scr_grass_setup(transform.position.x, transform.position.y);
            if (part_pos != pos)
            {
                part_pos = pos;
                boss_script.plant_kill(pos, pos);
            }
        }
    }
}

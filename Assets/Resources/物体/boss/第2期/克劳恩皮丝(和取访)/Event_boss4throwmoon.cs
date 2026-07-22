using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss4throwmoon : boss_bullet_paret
{
    [Header("预制体引用")]
    public GameObject obj_boss4huomiao;

    private float new_angle = 0;
    public float image_angle_speed = -180;
    private int jump = 0;
    private bool is_move = false;
    public float move_speed = 2;
    private Vector3 temp_pos;
    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        new_angle -= image_angle_speed * Time.deltaTime;
        transform.GetChild(0).rotation = Quaternion.Euler(new Vector3(0, 0, new_angle));
        if(jump > 1)
        {
            var pos = grass_script.scr_grass_setup(transform.position.x, goal_pos.y);
            if (temp_pos != pos)
            {
                temp_pos = pos;
                global.instance_create(obj_boss4huomiao, pos, Quaternion.identity, global.scr_layer_change_update(goal_pos, "boss"), 0);
            }
        }
        
        if (is_throw)
        {
            switch (jump)
            {
                case 0:
                    is_throw = false;
                    global.instance_create(obj_boss4huomiao, goal_pos, Quaternion.identity, global.scr_layer_change_update(goal_pos, "boss"), 0);
                    goal_pos += new Vector3(-global.grass_dx * 2, 0);
                    change_pos_speed = 0.98f * 2f;
                    top = 1f;
                    jump += 1;
                    phy_calculate();
                    break;
                case 1:
                    is_throw = false;
                    goal_pos += new Vector3(-global.grass_dx * 2, 0);
                    change_pos_speed = 0.98f * 2f;
                    top = 0.5f;
                    jump += 1;
                    phy_calculate();
                    break;
                case 2:
                    is_throw = false;
                    goal_pos += new Vector3(-global.grass_dx * 2, 0);
                    change_pos_speed = 0.98f * 2f;
                    top = 0.25f;
                    jump += 1;
                    phy_calculate();
                    break;
                case 3:
                    Destroy(gameObject);
                    break;
            }
        }
    }
}

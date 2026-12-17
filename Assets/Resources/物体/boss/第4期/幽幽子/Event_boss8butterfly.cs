using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss8butterfly : boss_bullet_paret
{
    private float new_angle = 0;
    public float image_angle_speed = 360;

    private int is_pink = 0;
    public Zombie_data zombie_data;

    protected Collider[] _buffer = new Collider[1000]; // ‘§∑÷≈‰ª∫≥Â«¯
    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        base.On_Start_Init();
        is_pink = UnityEngine.Random.Range(0, 2);
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        new_angle -= image_angle_speed * Time.deltaTime;
        transform.GetChild(0).rotation = Quaternion.Euler(new Vector3(0, 0, new_angle));
        if(is_throw)
        {
            if (is_pink == 0)
            {
                boss_script.plant_kill(goal_pos, goal_pos);
                global.instance_create<Event_partical>(global.obj_partical, goal_pos, Quaternion.Euler(new Vector3(0, 0, 90)), item =>
                {
                    item.Play("ƒß¿Ì…≥–«–«");
                }, o => { global.sorting_set(o, "layer_partical", 0); });
                Destroy(gameObject);
            }
            else
            {
                var a = grass_script.scr_grass_reversal(0, goal_pos.y).y;
                p_and_z_script.scr_zombie_create(zombie_data, null, goal_pos.x,a);
                Destroy(gameObject);
            }
        }
    }
}

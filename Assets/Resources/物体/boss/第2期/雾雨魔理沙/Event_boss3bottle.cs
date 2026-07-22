using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss3bottle : boss_bullet_paret
{
    [Header("预制体引用")]
    

    protected Collider[] _buffer = new Collider[1000]; // 预分配缓冲区
    private float new_angle = 0;
    public float image_angle_speed = 360;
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
        if(is_throw)
        {
            Vector3[] vector3s = { goal_pos, goal_pos + new Vector3(-global.grass_dx, 0), goal_pos + new Vector3(global.grass_dx, 0), goal_pos + new Vector3(0, -global.grass_dy), goal_pos + new Vector3(0, global.grass_dy) };
            for (int i = 0; i < vector3s.Length; i++)
            {
                boss_script.plant_kill(vector3s[i], vector3s[i]);
                var part = global.instance_create(global.obj_partical, vector3s[i], Quaternion.Euler(new Vector3(0, 0, 90)), "layer_partical", 0).GetComponent<Event_partical>();
                part.anim_name = "魔理沙星星";
            }

            var a = global.instance_create(global.obj_partical, goal_pos, Quaternion.identity, "layer_partical", 0).GetComponent<Event_partical>();
            a.anim_name = "瓶子爆裂";
            Destroy(gameObject);
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss4chahuo : boss_bullet_paret
{
    [Header("预制体引用")]
    public GameObject obj_boss4huomiao;
    

    private float new_angle = 0;

    protected Collider[] _buffer = new Collider[1000]; // 预分配缓冲区
    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        if (rb.velocity != Vector2.zero)
        {
            float angle = Mathf.Atan2(rb.velocity.y, rb.velocity.x) * Mathf.Rad2Deg;
            transform.GetChild(0).rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
        if (is_throw)
        {
            Vector3[] vector3s = { goal_pos, goal_pos + new Vector3(-global.grass_dx, -global.grass_dy), goal_pos + new Vector3(global.grass_dx, global.grass_dy), goal_pos + new Vector3(global.grass_dx, -global.grass_dy), goal_pos + new Vector3(-global.grass_dx, global.grass_dy) };
            for (int i = 0; i < vector3s.Length; i++)
            {
                boss_script.plant_kill(vector3s[i], vector3s[i]);
                global.instance_create(obj_boss4huomiao, vector3s[i], Quaternion.identity, global.scr_layer_change_update(goal_pos, "boss"), 0);
            }

            var a = global.instance_create(global.obj_partical, goal_pos, Quaternion.identity, "layer_partical", 0).GetComponent<Event_partical>();
            a.anim_name = "叉字火";
            a.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
            Destroy(gameObject);
        }
    }
}

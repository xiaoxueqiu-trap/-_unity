using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss4huodan : boss_bullet_paret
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
        if(is_throw)
        {
            boss_script.plant_kill(goal_pos, goal_pos);
            global.instance_create(obj_boss4huomiao, goal_pos, Quaternion.identity, global.scr_layer_change_update(goal_pos, "boss"), 0);
            Destroy(gameObject);
        }
    }
}

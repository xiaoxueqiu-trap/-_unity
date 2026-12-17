using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss8qiehoupai : UnitScript
{
    [Header("预制体引用")]
    

    public float angle = 0;
    private Rigidbody2D rb;

    protected Collider[] _buffer = new Collider[1000]; // 预分配缓冲区
    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        rb = GetComponent<Rigidbody2D>();
        var angle2 = angle * Mathf.Deg2Rad;
        //rigid2d.velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 3.6f;
        rb.velocity = new Vector2(Mathf.Cos(angle2), Mathf.Sin(angle2)) * 3.6f;
    
    }


    // Update is called once per frame
    void Update()
    {
        if (rb.velocity != Vector2.zero)
        {
            float angle = Mathf.Atan2(rb.velocity.y, rb.velocity.x) * Mathf.Rad2Deg;
            transform.GetChild(0).rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }

        var pos = grass_script.scr_grass_setup(transform.position.x, transform.position.y);
        if (boss_script.plant_kill(pos, pos))
        {
            global.instance_create<Event_partical>(global.obj_partical, pos, Quaternion.Euler(new Vector3(0, 0, 90)), item =>
            {
                item.Play("魔理沙星星");
            }, o => { global.sorting_set(o, "layer_partical", 0); });
            Destroy(gameObject);
        }

        global.out_view_to_destroy(gameObject);
    }
}

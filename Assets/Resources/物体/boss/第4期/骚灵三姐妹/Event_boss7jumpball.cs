using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss7jumpball : MonoBehaviour
{
    [Header("预制体引用")]
    

    public float part_posx;
    private Rigidbody2D rb;

    protected Collider[] _buffer = new Collider[1000]; // 预分配缓冲区
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        //rigid2d.velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 3.6f;
        rb.velocity = new Vector2(-1,0) * 3.6f;
    }

    // Update is called once per frame
    void Update()
    {

        var pos = grass_script.scr_grass_setup(transform.position.x, transform.position.y);
        if (part_posx >= pos.x)
        {
            boss_script.plant_kill(pos, pos);
            part_posx -= global.grass_dx * 2;
            var part = global.instance_create(global.obj_partical, pos, Quaternion.Euler(new Vector3(0, 0, 90)), "layer_partical", 0).GetComponent<Event_partical>();
            part.anim_name = "魔理沙星星";
        }

        global.out_view_to_destroy(gameObject);
    }
}

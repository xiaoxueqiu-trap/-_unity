using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss2star : MonoBehaviour
{
    [Header("预制体引用")]
    

    protected Collider[] _buffer = new Collider[1000]; // 预分配缓冲区
    private Rigidbody2D Rigidbody;
    // Start is called before the first frame update
    void Start()
    {
        Rigidbody = GetComponent<Rigidbody2D>();
        Rigidbody.velocity = new Vector3(-6f,0,0);
    }

    // Update is called once per frame
    void Update()
    {
        var pos = grass_script.scr_grass_setup(transform.position.x, transform.position.y);
        if (boss_script.plant_kill(pos, pos + new Vector3(0, global.grass_dy)))
        {
            var a = global.instance_create(global.obj_partical, transform.position + new Vector3(0,0.5f), Quaternion.Euler(new Vector3(0, 0, 180)), "layer_partical", 0).GetComponent<Event_partical>();
            a.anim_name = "魔理沙星星";
            a.transform.localScale = Vector3.one * 2;
            Destroy(gameObject);
        }
        global.out_view_to_destroy(gameObject);
    }
}

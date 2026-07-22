using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss7ball : MonoBehaviour
{
    [Header("预制体引用")]
    

    private int times;
    private Vector3 part_pos;
    private Rigidbody2D rb;

    protected Collider[] _buffer = new Collider[1000]; // 预分配缓冲区
    // Start is called before the first frame update
    void Start()
    {
        float[] move = new float[4] { 0, 90, 180, 270 };
        rb = GetComponent<Rigidbody2D>();
        var angle = move[UnityEngine.Random.Range(0,move.Length)] * Mathf.Deg2Rad;
        //rigid2d.velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 3.6f;
        rb.velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 3.6f;
        times = UnityEngine.Random.Range(1,4);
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
        var pos1 = grass_script.scr_grass(1, 1);
        var pos2 = grass_script.scr_grass(9, global.本关行数);
        if (part_pos != pos && (boss_script.plant_kill(pos, pos) || transform.position.x >= pos2.x || transform.position.x <= pos1.x || transform.position.y >= pos1.y || transform.position.y <= pos2.y))
        {
            part_pos = pos;
            var part = global.instance_create(global.obj_partical, pos, Quaternion.Euler(new Vector3(0, 0, 90)), "layer_partical", 0).GetComponent<Event_partical>();
            part.anim_name = "魔理沙星星";
            rb.velocity *= -1;
            if (times <= 0)
            {
                Destroy(gameObject);
            }
            else
                times -= 1;
        }
    }
}

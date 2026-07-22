using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class boss10_leimi_qiang : MonoBehaviour
{
    [Header("预制体引用")]
    public GameObject obj_boss10huomiao;

    private Rigidbody2D rb;
    [Header("枪高度")]
    public float height = 0.5f;
    [Header("枪速度")]
    public float speed = 10f;
    private Vector3 part_pos;

    protected Collider[] _buffer = new Collider[1000]; // 预分配缓冲区
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        transform.GetChild(0).localPosition = new Vector3(0, height, 0);
        rb.velocity = new Vector2( -speed * Mathf.Sign(transform.localScale.x), 0);
    }

    // Update is called once per frame
    void Update()
    {
        var pos = grass_script.scr_grass_setup(transform.position.x, transform.position.y);
        if (part_pos != pos)
        {
            part_pos = pos;
            boss_script.plant_kill(pos, pos);
            global.instance_create(obj_boss10huomiao, pos, Quaternion.identity, global.scr_layer_change_update(pos, "boss"), 0);
        }

        if(transform.position.x < -1 || transform.position.x > 11)
        {
            Destroy(gameObject);
        }
    }
}

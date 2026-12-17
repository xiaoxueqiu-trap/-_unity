using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class boss10_leimi_qiang : MonoBehaviour
{
    [Header("预制体引用")]
    public GameObject obj_boss10huomiao;

    private Transform main;
    [Header("枪高度")]
    public float height = 0.5f;
    [Header("枪速度")]
    public float speed = 10f;
    private Vector3 part_pos;
    
    // Start is called before the first frame update
    private bool is_inited;

    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）
    public void Event_Init_Set()
    {
        if (is_inited)
            return;
        is_inited = true;

        main = transform.GetChild(0);
        var terrian = global.terrian_set(transform.position);
        main.localPosition = new Vector3(0, height, 0) + terrian;
    
    }

    void Start()
    {
        Event_Init_Set();
    }

    // Update is called once per frame
    void Update()
    {
        var terrian = global.terrian_set(transform.position);
        main.localPosition = new Vector3(0, height, 0) + terrian;
        transform.position -= new Vector3(speed * Time.deltaTime * Mathf.Sign(transform.localScale.x),0);
        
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

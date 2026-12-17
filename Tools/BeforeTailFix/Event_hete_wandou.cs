using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_hete_wandou : heterotacticparent
{
    [Header("预制体引用")]
    public GameObject obj_bean;

    public float atk = 20;
    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(is_fight)
        {
            is_fight = false;
            var bulletmask = global.instance_create_t<Event_bean>(obj_bean, transform.position - new Vector3(0.4f, 0, 0), Quaternion.identity, "layer_shadow", 0, item =>
            {
                var rigid2d = item.GetComponent<Rigidbody2D>();
                //rigid2d.velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 3.6f;
                rigid2d.velocity = new Vector2(-1, 0) * 3.6f;
                item.atk = atk;
                //item.obj_self = this;
                item.is_plant = false;
                item.dy = main.shoot_height;
            });
        }
    }
}

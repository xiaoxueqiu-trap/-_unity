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
            var bullet = global.instance_create(obj_bean, transform.position - new Vector3(0.4f, 0, 0), Quaternion.identity, "layer_shadow", 0);
            var bulletmask = bullet.transform.GetComponent<Event_bean>();
            var rigid2d = bullet.GetComponent<Rigidbody2D>();
            //rigid2d.velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 3.6f;
            rigid2d.velocity = new Vector2(-1, 0) * 3.6f;
            bulletmask.atk = atk;
            //bullet.obj_self = this;
            bulletmask.is_plant = false;
            bulletmask.dy = main.shoot_height;
            bulletmask.Start_Init();
        }
    }
}

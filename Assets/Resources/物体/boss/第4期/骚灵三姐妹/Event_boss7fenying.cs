using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss7fenying : MonoBehaviour
{
    public float fenying_time = 5;
    // Start is called before the first frame update
    protected Collider[] _buffer = new Collider[1000]; // ‘§∑÷≈‰ª∫≥Â«¯

    // Update is called once per frame
    void Update()
    {
        Func<plantparent, bool> funcp = c => (c.is_plant && !c.is_delete_this && !c.tuopan_xuwu);
        Func<zombieparent, bool> funcz = _ => false;
        collision_script.scr_collision_point_justify(transform.position,_buffer, LayerMask.GetMask("plant","plant2"),funcp,funcz,-2,gameObject,
            c=>
            {
                if (fenying_time > 0)
                {
                    c.is_fenying = true;
                }
                else
                {
                    c.is_fenying = false;
                }
            });
        if (fenying_time > 0)
        {
            fenying_time -= Time.deltaTime;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_portal_create : MonoBehaviour
{
    [Header("预制体引用")]
    public GameObject portal_obj;

    public Vector2Int pos;
    public Vector2Int pos2;

    public Event_portal.mood style;
    // Update is called once per frame
    void Update()
    {
        var post = grass_script.scr_grass(pos.x,pos.y,false);
        var post2 = grass_script.scr_grass(pos2.x, pos2.y,false);
        global.instance_create<Event_portal>(portal_obj, post - new Vector3(global.grass_dx / 2,0), Quaternion.identity,
            a =>
            {
                a.other_portal = global.instance_create<Event_portal>(portal_obj, post2 - new Vector3(global.grass_dx / 2, 0), Quaternion.identity,
                    o =>
                    {
                        o.other_portal = a;
                        o.portal_style = style;
                    }).return_t;
                a.portal_style = style;
            });

        Destroy(gameObject);
    }
}

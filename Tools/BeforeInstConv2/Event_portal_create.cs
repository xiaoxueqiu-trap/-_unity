using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_portal_create : MonoBehaviour
{
    public Event_portal obj;
    public Event_portal obj2;

    public Vector2Int pos;
    public Vector2Int pos2;

    public Event_portal.mood style;
    // Update is called once per frame
    void Update()
    {
        var post = grass_script.scr_grass(pos.x,pos.y,false);
        var post2 = grass_script.scr_grass(pos2.x, pos2.y,false);
        var a = Instantiate(obj, post - new Vector3(global.grass_dx / 2,0), Quaternion.identity);
        var b = Instantiate(obj, post2 - new Vector3(global.grass_dx / 2, 0), Quaternion.identity);
        b.other_portal = a;
        a.other_portal = b;
        a.portal_style = style;
        b.portal_style = style;
        a.Start_Init();
        b.Start_Init();
        Destroy(gameObject);
    }
}

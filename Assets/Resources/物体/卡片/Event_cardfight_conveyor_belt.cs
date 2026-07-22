using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Event_cardfight_conveyor_belt : cardfightparent
{
    private Event_cardfight_conveyor_belt temp_object;
    public Event_conveyorbelt main;
    // Start is called before the first frame update
    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        /*
        Func<Event_cardfight_conveyor_belt, bool> func = _ => true;
        List<Event_cardfight_conveyor_belt> list = collision_script.scr_collision_line_justify(transform.position + new Vector3(0,-0.1f), Vector2.left, Mathf.Infinity,LayerMask.GetMask("plant","plant2","zombie"), func,gameObject);
        
        temp_object = collision_script.scr_select_object(list, transform.position + new Vector3(0, -0.1f), "½ü");
        if (temp_object != null)
            end_pos = temp_object.transform.position.x + 0.5f;
        else
            end_pos = main.transform.position.x + 0.075f;

        if (transform.position.x <= end_pos)
            transform.position = new Vector3(end_pos, transform.position.y, 0);
        else
            transform.position -= new Vector3(Time.deltaTime * 1f, 0);
        */
    }
}

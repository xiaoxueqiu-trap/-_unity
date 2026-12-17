using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Event_cardfight_conveyor_belt : cardfightparent
{
    public Event_conveyorbelt main;
    // Start is called before the first frame update
    // Update is called once per frame
    protected override void Awake()
    {
        base.Awake();
        is_longcard_card = true;
    }
    protected override void Update()
    {
        base.Update();
        end_pos = main.transform.position.x + 0.075f + 0.5f * serial_choose_num;

        if (transform.position.x <= end_pos)
            transform.position = new Vector3(end_pos, transform.position.y, 0);
        else
            transform.position -= new Vector3(Time.deltaTime * 1f, 0);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        main.Cardfight_Conveyor_Belts.Remove(this);
        global.choose_nownum -= 1;
        for(var i=0; i < main.Cardfight_Conveyor_Belts.Count; i++)
        {
            if (main.Cardfight_Conveyor_Belts[i].serial_choose_num > serial_choose_num)
                main.Cardfight_Conveyor_Belts[i].serial_choose_num -= 1;
        }
    }
}

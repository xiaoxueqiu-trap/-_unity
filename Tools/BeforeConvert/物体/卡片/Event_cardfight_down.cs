using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Event_cardfight_down : cardfightparent
{
    [Header("落下速度")] public float down_speed = 1f;
    [Header("消失时间")] public float alltime = 5f;
    private bool is_xiaoshi = false;
    protected override void Update()
    {
        base.Update();
        
        if (transform.position.y <= global.main_camera_pos.y - 2)
        {
            if (is_xiaoshi == false)
            {
                is_xiaoshi = true;
                disappear_time = alltime;
            }
        }
        else
        {
            transform.position -= new Vector3(0,down_speed) * Time.deltaTime;
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_fog : UnitScript
{
    //移动
    public Vector3 main_pos;
    protected Vector3 start_pos;
    protected bool is_change_pos;
    protected float change_pos_time;
    protected float change_pos_alltime;
    public float change_pos_speed = 2;
    public Vector3 end_pos;
    public Event_fog_tilemap tilemap;
    public bool is_smooth = true;
    [Header("吹时间")]
    public float blow_alltime = 1;
    public float blow_time;
    public bool is_blow = false;
    public int blow_rank = 0;
    void Awake()
    {
        tilemap = GetComponentInChildren<Event_fog_tilemap>();
    }
    // Start is called before the first frame update
    protected override void On_Start_Init()
    {

        end_pos = transform.position;
    
    }


    // Update is called once per frame
    void Update()
    {
        var now_pos = transform.position;
        if (is_blow && global.process == 6)
        {
            switch (blow_rank)
            {
                case 0:
                    end_pos = new Vector3(13.5f, -6f, 0);
                    change_pos_speed = 8;
                    blow_rank++;
                    break;
                case 1:
                    if (end_pos == now_pos)
                    {
                        blow_rank++;
                        blow_time = blow_alltime;
                    }
                    break;
                case 2:
                    if (blow_time > 0)
                    {
                        blow_time -= Time.deltaTime;
                    }
                    else
                    {
                        end_pos = main_pos;
                        change_pos_speed = 2;
                        blow_rank++;
                    }
                    break;
                case 3:
                    if (end_pos == now_pos)
                    {
                        blow_rank = 0;
                        is_blow = false;
                        blow_time = blow_alltime;
                    }
                    break;

            }
        }
        //位移
        
        if (end_pos != now_pos)
        {
            if (!is_change_pos)
            {
                is_change_pos = true;
                start_pos = now_pos;
                change_pos_time = 0;
                change_pos_alltime = Vector3.Distance(end_pos, now_pos) / change_pos_speed;
            }
            else
            {
                float t = Mathf.Clamp01(change_pos_time / change_pos_alltime);
                if(is_smooth)
                    t = Mathf.SmoothStep(0, 1, t);
                change_pos_time += Time.deltaTime;
                transform.position = Vector3.Lerp(start_pos, end_pos, t);
            }
        }
        else
        {
            is_change_pos = false;
        }
    }
}

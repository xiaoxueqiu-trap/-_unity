using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss4huan : boss_bullet_paret
{
    public Event_boss4 main;
    public Event_boss4qufang boss5;
    public int _style;
    private bool is_ok = false;
    [SerializeField] private AudioClip yun;
    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        if(!is_ok)
            if (change_pos_time >= change_pos_alltime/2)
            {
                is_ok = true;
                if (boss5)
                {
                    if (_style == 1)
                    {
                        main.skill_rank = 5;
                    }
                }
            }
        if(is_throw)
        {
            if (boss5)
            {
                if (_style == 0)
                {
                    main.skill_rank = 2;
                    main.skill = 6;
                    GameWorld.Instance.sound_play(yun);
                }
            }
            if(_style == 0)
                Destroy(gameObject);
            else
            {
                transform.position += velocity * Time.deltaTime;
                if(transform.position.x > 12)
                    Destroy(gameObject);
            }
        }
    }
}

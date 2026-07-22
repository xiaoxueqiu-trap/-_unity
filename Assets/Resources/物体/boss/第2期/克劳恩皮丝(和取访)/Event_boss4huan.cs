using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss4huan : boss_bullet_paret
{
    public Event_boss4 main;
    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        if(is_throw)
        {
            main.is_hit = true;
            Destroy(gameObject);
        }
    }
}

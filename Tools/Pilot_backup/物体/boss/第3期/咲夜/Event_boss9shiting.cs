using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss9shiting : MonoBehaviour
{
    public static int pause_num = 0;
    public Transform main1;
    public Transform main2;
    public int style = 0;
    private float time = 1;
    private bool is_ok = false;
    public float shiting_time = 5;

    private void Awake()
    {
        if(pause_num == 0)
            GameWorld.Instance.globalmusic_audiosource.Pause();
        pause_num += 1;
    }

    // Update is called once per frame
    private bool is_inited;

    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）
    public void Event_Init_Set()
    {
        if (is_inited)
            return;
        is_inited = true;

        if (style == 1)
        {
            shiting_time = 0.15f;
            main1.localScale = Vector3.one * 15;
            main2.gameObject.SetActive(false);
        }
    
    }

    void Start()
    {
        Event_Init_Set();
    }

    void Update()
    {
        switch (style)
        {
            case 0:
                if(main1.localScale.x < 28)
                    main1.localScale += Vector3.one * 28f * Time.deltaTime * 3;
                if (time <= 0)
                {
                    if (!is_ok)
                    {
                        global.is_shiting +=  1;
                        is_ok = true;
                    }
                    if(main2.localScale.x < 28 * 1.2f)
                        main2.localScale += new Vector3(1,0.5f,1) * 28f * Time.deltaTime * 3;
                }
                else
                {
                    time -= Time.deltaTime;
                }

                if (is_ok)
                {
                    shiting_time -=  Time.deltaTime;
                    if (shiting_time <= 0)
                    {
                        global.is_shiting -= 1;
                        Destroy(gameObject);
                    }
                }

                break;
            case 1:
                shiting_time -= Time.deltaTime;
                if (shiting_time <= 0)
                {
                    Func<plantparent, bool> funcp = _ => false;
                    Func<zombieparent, bool> funcz = c => (!c.is_plant && c.unhit_rank < 2);
                    collision_script.scr_collision_all_justify(funcp, funcz, -2, gameObject,
                        null, c =>
                        {
                            if(c is zombie_normal z)
                            {
                                z.self_transform.position -= new Vector3(global.grass_dx * z.main.localScale.x * 2,0);
                                z.change_pos(z.self_transform.position.y);
                            }
                        });
                    Destroy(gameObject);
                }
                break;
        }
        
    }

    private void OnDestroy()
    {
        if(pause_num == 1)
            GameWorld.Instance.globalmusic_audiosource.UnPause();
        pause_num -= 1;
    }
}

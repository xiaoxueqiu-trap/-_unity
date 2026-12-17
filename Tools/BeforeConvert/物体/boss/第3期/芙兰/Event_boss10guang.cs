using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss10guang : MonoBehaviour
{
    public Transform main1;
    public SpriteRenderer re;
    public GameObject dis_scene;
    private float time = 0.5f;
    private bool is_ok = false;
    void Update()
    {
        if(main1.localScale.x < 28)
            main1.localScale += Vector3.one * 28f * Time.deltaTime * 5;
        else
        {
            if (is_ok == false)
            {
                is_ok = true;
                if(dis_scene)
                    dis_scene.SetActive(true);
            }
            time -= Time.deltaTime;
            if (time <= 0)
            {
                re.color -= new Color(0, 0, 0, 1) * Time.deltaTime * 5;
                if(re.color.a<=0)
                    Destroy(gameObject);
            }
        }
    }
}

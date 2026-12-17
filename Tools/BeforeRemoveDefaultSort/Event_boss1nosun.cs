using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using UnityEngine;

public class Event_boss1nosun : boss_bullet_paret
{
    [Header("预制体引用")]
    public GameObject obj_boss1noyangguang;
    private SpriteRenderer re;
    private bool is_ok = false;
    private void Awake()
    {
        re = transform.GetChild(0).GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        if (is_throw)
        {
            if(!is_ok)
            {
                is_ok = true;
                int num = 3000/75;
                if (global.总阳光 > 3000)
                {
                    global.总阳光 -= 3000;
                }
                else
                {
                    num = global.总阳光 / 75;
                    global.总阳光 -= num * 75;
                }
                global.instance_create<Event_boss1noyangguang>(obj_boss1noyangguang, transform.position, Quaternion.identity, item =>
                {
                    item.num = num;
                }, o => { global.sorting_set(o, "layer_longcard2", 2); });
            }
            if (re.color.a > 0)
            {
                re.color -= new Color(0, 0, 0, 2) * Time.deltaTime;
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}

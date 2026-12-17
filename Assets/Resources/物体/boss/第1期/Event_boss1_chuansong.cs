using Spine;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using UnityEngine;

public class Event_boss1_chuansong : UnitScript
{
    private Animator animator;
    public Vector3 des_pos;
    public Event_boss1 boss1;
    public bool is_zhenchuan = true;
    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        animator = GetComponent<Animator>();
        animator.Play("appear");

        var child = transform.GetChild(0);
        child.GetComponent<Animator>().Play("appear2");
        var terrain = global.terrian_set(des_pos);
        child.transform.position = des_pos + terrain;
    
    }


    // Update is called once per frame
    void Update()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
        {
            Destroy(gameObject);
        }
    }

    public void event_set()
    {
        if (boss1 != null)
        {
            if (is_zhenchuan)
            {
                boss1.self_transform.position = des_pos;
                boss1.is_in_war = true;
                boss1.onplace_temp_time = boss1.outplace_time;
                boss1.is_chuansong = false;
                if (boss1.boxcollider != null)
                {
                    boss1.boxcollider.enabled = true;
                }
            }
            else
            {
                boss1.self_transform.position = transform.position;
                boss1.is_in_war = false;
                boss1.onplace_temp_time = boss1.onplace_time;
                boss1.is_chuansong = false;
                if (boss1.boxcollider != null)
                {
                    boss1.boxcollider.enabled = false;
                }
            }
        }
    }
}

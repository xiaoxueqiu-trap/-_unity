using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class Event_boss7_2 : bossparent
{
    [Header("特效预制体")]
    public GameObject obj_boss7changdi;

	protected override void Awake()
	{
		base.Awake();
		main = transform.GetChild(0);
	}
	// Start is called before the first frame update
	protected override void On_Start_Init()
    {
        base.On_Start_Init();
        animator.Play("登场");
        main_skill_pool = new List<int> { 0, 1 };//默认顺序
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        if (boss_now_rank != 1)
            return;

        if (!is_make_skill)
        {
            if (skill_time > 0)
                skill_time -= Time.deltaTime;
            else
            {
                is_make_skill = true;
                skill = 0;//UnityEngine.Random.Range(0,2);
                skill_rank = 0;
                switch (skill)
                {
                    case 0: skill_time = Random.Range(15f,20f); break;
                }
            }
        }
        else
        {
            switch (skill)
            {
                //换位加速 //变大
                case 0:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0,0.7f))
                                skill_rank = 1;
                            break;
                        case 1:
                            animator.Play("攻击");
                            skill_rank = 2;
                            break;
                        case 2:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
            }
        }
    }
    public override void anim_event()
    {
        switch (event_num)
        {
            case 0:
                if (global.background)
                {
                    var style = UnityEngine.Random.Range(0, 2);
                    global.instance_create<Event_boss7_2changdi>(obj_boss7changdi, global.background.transform.position + new Vector3(6.21f, -3.17f), Quaternion.identity,
                        item => { item.style = style; },
                        o =>
                        {
                            o.transform.SetParent(global.background);
                            global.sorting_set(o, "layer_background", 2);
                            var ani = o.GetComponent<Animator>();
                            if (style == 0)
                                ani.Play("特效1");
                            else
                                ani.Play("特效2");
                        });
                }
                break;
        }
    }

    protected override bool is_appear()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
        {
            animator.Play("idle");
            return true;
        }

        return false;
    }
}
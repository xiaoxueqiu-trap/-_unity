using System.Collections.Generic;
using UnityEngine;

/// <summary>蕾拉：5 乐典终章、6 锁链封卡、7 音符</summary>
public class Event_boss7_4 : bossparent
{
    [Header("特效预制体")]
    public GameObject obj_boss7_changdi;
    private Event_boss7_4changdi changdi;
    protected override void Awake()
    {
        base.Awake();
		main = transform.GetChild(0);
	    changdi = global.instance_create<Event_boss7_4changdi>(obj_boss7_changdi, Camera.main.transform.position + new Vector3(3.87f, 0f,10f), Quaternion.identity, null, o => { global.sorting_set(o, "layer_boss", 0); }).return_t;
    }
    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        base.On_Start_Init();
        animator.Play("登场");
        boxcollider.enabled = false;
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
                if (global.longcard)
                    skill = 0;//UnityEngine.Random.Range(0,2);
                else
                    skill = 0;
                skill_rank = 0;
                switch (skill)
                {
                    case 0: skill_time = 3; break;
                }
            }
        }
        else
        {
            switch (skill)
            {
                //吹
                case 0:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0,0.7f,false))
                                skill_rank = 1;
                            break;
                        case 1:
                            animator.Play("攻击");
                            skill_rank = 2;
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
                changdi.rank = 0;
                break;
            case 1:
                changdi.rank = 2;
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
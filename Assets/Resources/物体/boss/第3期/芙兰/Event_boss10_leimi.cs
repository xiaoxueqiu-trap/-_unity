using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_boss10_leimi : bossparent
{
    [Header("预制体引用")]
    public GameObject obj_boss10_leimi_qiang;

    public int kaida = 0;
    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        if (boss_now_rank == 2)
        {
            switch (kaida)
            {
                case 1:
                    kaida = 2;
                    animator.Play("开大");
                    break;
            }
        }
        if (boss_now_rank != 1)
            return;

        if (!is_make_skill)
        {
            if (skill_time > 0)
                skill_time -= Time.deltaTime;
            else
            {
                is_make_skill=true;
                skill = 0;
                skill_rank = 0;
                switch (skill)
                {
                    case 0:skill_time = 3; break;
                    default: skill_time = 3; break;
                }
            }
        }
        else
        {
            switch(skill)
            {
                //扔枪
                case 0:
                    switch(skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                            {
                                skill_rank = 1;
                                temp_pos = new Vector3(transform.position.x, boss_script.boss_grassrow_get(new int[] { 1, 2, 3, 4, 5 },new Vector2Int(1,9), 1)[0], 0);
                            }
                            break;
                        case 1:
                            if(base.scr_change_pos(1.2f,temp_pos))
                            {
                                animator.Play("扔枪");
                                skill_rank = 2;
                            }  
                            break;
                        case 2:
                            if(animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                skill_rank = 3;
                            }      
                            break;
                        case 3:
                            if (base.scr_change_pos(1.2f, main_pos))
                                is_make_skill = false;
                            break;
                    }
                    break;
            }
        }
    }
    public void anim_event(int _event)
    {
        switch (_event)
        {
            case 0:
                var str = global.scr_layer_change_update(transform.position, "boss");
                var a = global.instance_create(obj_boss10_leimi_qiang, transform.position, Quaternion.identity, str, 0);
                a.transform.localScale = new Vector3(Mathf.Sign(transform.localScale.x), 1, 1);
                break;
            case 1:
                animator.Play("开大", 0, animation_script.scr_frame_to_time(3, animator.GetCurrentAnimatorClipInfo(0)[0].clip));
                break;
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss6 : bossparent
{
    public GameObject[] change_plant;
    public Card_data[] change_card;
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
            if (spriteRenderer.color.a > 0)
                spriteRenderer.color -= new Color(0, 0, 0, 2 * Time.deltaTime);
            else
                Destroy(gameObject);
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
                skill = 1;//UnityEngine.Random.Range(0,2);
                skill_rank = 0;
                switch (skill)
                {
                    case 0: skill_time = 3; break;
                    case 1: skill_time = 3; break;
                }
            }
        }
        else
        {
            switch(skill)
            {
                //换卡
                case 0:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                                skill_rank = 1;
                            break;
                        case 1:
                            animator.Play("1");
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
                //换植物
                case 1:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                                skill_rank = 1;
                            break;
                        case 1:
                            animator.Play("2");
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
    public void anim_event(int _event)
    {
        switch (_event)
        {
            case 0:
                List<cardfightparent> list = boss_script.boss_cards_get(UnityEngine.Random.Range(1, 3));
                for (int i = 0;i<list.Count;i++)
                {
                    if (list[i] != null)
                        list[i].default_carddata(change_card[UnityEngine.Random.Range(0, change_card.Length)],null);
                }
                break;
            case 1:
                List<Vector3> list2 = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.本关行数), UnityEngine.Random.Range(1, 5), 0,new string[]{ "向日葵","金盏花"});
                for (int i = 0; i < list2.Count; i++)
                {
                    Func<plantparent, bool> funcp = c => (c.is_plant && !c.is_delete_this && !is_delete_this && !c.tuopan_xuwu);
                    Func<zombieparent, bool> funcz = _ => false;
                    var plant = collision_script.scr_collision_point_justify(list2[i], _buffer, LayerMask.GetMask("plant", "plant2"), funcp, funcz, -2, gameObject);
                    if (plant != null)
                    {
                        global.instance_create(change_plant[UnityEngine.Random.Range(0, change_plant.Length)], list2[i], Quaternion.identity, plant.layer_id, 0);
                        Destroy(plant.gameObject);
                    }
                }
                break;
        }
    }
}

using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

public class Event_boss8 : bossparent
{
    [Header("预制体引用")]
    public GameObject obj_boss8butterfly;
    public GameObject obj_boss8yixing;
    public GameObject obj_boss8genman;
    public GameObject obj_boss8qiehoupai;
    public GameObject obj_boss8dangkacao;
    public GameObject obj_boss8huabao;


    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        base.On_Start_Init();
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
                skill = 3;//UnityEngine.Random.Range(0,2);
                skill_rank = 0;
                switch (skill)
                {
                    case 0: skill_time = 3; break;
                    case 1: skill_time = 3; break;
                    case 2: skill_time = 3; break;
                    case 3: skill_time = 3; break;
                    case 4: skill_time = 3; break;
                    case 5: skill_time = 3; break;
                    case 6: skill_time = 100; break;
                    case 7: skill_time = 100; break;
                }
            }
        }
        else
        {
            switch(skill)
            {
                //召唤蝴蝶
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
                //隐形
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
                //根蔓
                case 2:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                                skill_rank = 1;
                            break;
                        case 1:
                            animator.Play("3");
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
                //看星星
                case 3:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                                skill_rank = 1;
                            break;
                        case 1:
                            animator.Play("4");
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
                //切后排
                case 4:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                                skill_rank = 1;
                            break;
                        case 1:
                            animator.Play("5");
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
                //删卡
                case 5:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                                skill_rank = 1;
                            break;
                        case 1:
                            animator.Play("6");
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
                //挡卡槽
                case 6:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                                skill_rank = 1;
                            break;
                        case 1:
                            animator.Play("7");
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
                //花苞
                case 7:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                                skill_rank = 1;
                            break;
                        case 1:
                            animator.Play("8");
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
        var camera_min_pos = Camera.main.transform.position + new Vector3(-4, 3);
        var camera_max_pos = Camera.main.transform.position + new Vector3(4, -3);
        switch (_event)
        {
           case 0:
                List<Vector3> pos = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.fight_data.行数), UnityEngine.Random.Range(1,4));

                for (int i = 0; i < pos.Count; i++)
                {
                    global.instance_create<Event_boss8butterfly>(obj_boss8butterfly, transform.position + new Vector3(-0.3f, 0.3f), Quaternion.identity, item =>
                    {
                        item.goal_pos = pos[i];
                        item.change_pos_speed = 10f;
                        item.style = 0;
                    }, o => { global.sorting_set(o, "layer_boss", 0); });
                }
                break;
            case 1:
                
                List<float> pos2 = boss_script.boss_grassrow_get(new int[] { 1, 2, 3, 4, 5 },new Vector2Int(1,9), 3);
                for (int i = 0; i < pos2.Count; i++)
                {
                    global.instance_create<UnitScript>(obj_boss8yixing, new Vector3(camera_max_pos.x, pos2[i]), Quaternion.identity, null, o => { global.sorting_set(o, "layer_boss", 0); });
                }
                break;
            case 2:
                List<Vector3> pos3 = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.fight_data.行数), 5);

                for (int i = 0; i < pos3.Count; i++)
                {
                    var a = global.instance_create<Event_boss8genman>(obj_boss8genman, pos3[i], Quaternion.identity, null, o => { global.sorting_set(o, global.scr_layer_change_update(pos3[i], "bossskill"), 0); }).return_t;
                    Func<plantparent, bool> funcp = c => (c.is_plant && !c.tuopan_xuwu);
                    Func<zombieparent, bool> funcz = _ => false;
                    collision_script.scr_collision_point_justify(pos3[i], _buffer, LayerMask.GetMask("plant", "plant2"), funcp, funcz, -2, gameObject,
                        c =>
                        {
                            a.heterotactic_data = c.hete;
                            c.scr_die(c.is_fuhuo, c.is_toumin);
                        });
                }
                break;
            case 3:
                List<Vector3> pos4 = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.fight_data.行数), 5);

                for (int i = 0; i < pos4.Count; i++)
                {
                    Func<plantparent, bool> funcp = c => (c.is_plant && !c.tuopan_xuwu);
                    Func<zombieparent, bool> funcz = _ => false;
                    collision_script.scr_collision_point_justify(pos4[i], _buffer, LayerMask.GetMask("plant", "plant2"), funcp, funcz, -2, gameObject,
                        c =>
                        {
                            c.scr_die(true, true);
                        });
                }
                break;
            case 4:
                for (int i = 0; i < global.fight_data.行数; i++)
                {
                    var pos5 = grass_script.scr_grass(0, i + 1).y;
                    global.instance_create<Event_boss8qiehoupai>(obj_boss8qiehoupai, new Vector3(camera_min_pos.x, pos5), Quaternion.identity, item =>
                    {
                        item.angle = 0;
                    }, o => { global.sorting_set(o, "layer_boss", 0); });
                }
                break;
            case 5:
                cardfightparent[] cards = FindObjectsOfType<cardfightparent>();
                List<Card_data> card_data = new List<Card_data>();
                plantparent[] plants = FindObjectsOfType<plantparent>();
                foreach (var card in cards)
                {
                    if(card.card_data != null)
                        card_data.Add(card.card_data);
                }
                Card_data choose = card_data[UnityEngine.Random.Range(0,card_data.Count)];
                foreach (var card in cards)
                {
                    if (card.card_data == choose)
                        Destroy(card.gameObject);
                }
                foreach(var plant in plants)
                {
                    if (plant.carddata.植物名字 == choose.植物名字)
                        plant.scr_die(true, false);
                }
                break;
            case 6:
                Event_conveyorbelt longcard = FindObjectOfType<Event_conveyorbelt>();
                if (longcard != null)
                    global.instance_create<UnitScript>(obj_boss8dangkacao, longcard.transform.position + new Vector3(5.16f, 0), Quaternion.identity, null, o => { global.sorting_set(o, "layer_longcard2", 1); });
                break;
            case 7:
                Vector3[] pos6s = new Vector3[] { grass_script.scr_grass(3, 2), grass_script.scr_grass(3, 4 + global.fight_data.行数) , grass_script.scr_grass(7, 2) , grass_script.scr_grass(7, 4 + global.fight_data.行数) };
                foreach(Vector3 pos6 in pos6s)
                {
                    global.instance_create<UnitScript>(obj_boss8huabao, pos6, Quaternion.identity, null, o => { global.sorting_set(o, global.scr_layer_change_update(pos6, "bossskill"), 0); });
                    boss_script.plant_kill(pos6, pos6);
                }
                    
                break;
        }
    }
}
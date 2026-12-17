using Spine;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using UnityEngine;

public class Event_boss10_fenshen : UnitScript
{
    [Header("Ô¤ÖÆÌåÒýÓÃ")]
    public GameObject obj_boss10_heidong;
    public GameObject obj_boss10_laiwanting;
    public GameObject obj_boss10_qiang;
    public GameObject obj_boss10_relang;
    
    public AnimationClip clip_»ð±¬Õ¨;

    public Animator animator;
    private float anim_time;

    //ÒÆ¶¯
    private Vector3 main_pos;
    public Vector3 end_pos;
    private Vector3 start_pos;
    private bool is_change_pos;
    private float change_pos_time;
    private float change_pos_alltime;
    [Header("ÒÆ¶¯ËÙ¶È")]
    public float change_pos_speed = 2f;

    public int is_move_over = 0;
    public bool is_heidong_over = false;

    // Update is called once per frame
    void Update()
    {
        if (end_pos != transform.position)
        {
            if (!is_change_pos)
            {
                is_change_pos = true;
                start_pos = transform.position;
                change_pos_time = 0;
                change_pos_alltime = Vector3.Distance(end_pos, transform.position) / change_pos_speed;
            }
            else
            {
                float t = Mathf.Clamp01(change_pos_time / change_pos_alltime);
                change_pos_time += Time.deltaTime;
                transform.position = Vector3.Lerp(start_pos, end_pos, t);
            }
        }
        else
        {
            if(is_change_pos)
            {
                is_change_pos = false;
                is_move_over += 1;
            }
        }
    }

    public void anim_event(int _event)
    {
        switch (_event)
        {
            case 0:
                animator.Play("»Óµ¶", 0, animation_script.scr_frame_to_time(8, animator.GetCurrentAnimatorClipInfo(0)[0].clip));
                break;
            case 1:
                Vector3 pos;
                for (int i = 0; i < 5; i++)
                {
                    switch (i)
                    {
                        case 3:
                            for (int j = 1; j < 4 + global.fight_data.ÐÐÊý; j++)
                            {
                                pos = grass_script.scr_grass(9 - i, 1 + j);
                                global.instance_create<Event_partical>(global.obj_partical, pos+ global.terrian_set(pos), Quaternion.identity, item =>
                                {
                                    item.Play("»ð±¬Õ¨", 11, clip_»ð±¬Õ¨);
                                    item.transform.localScale = Vector3.one * 0.5f;
                                }, o => { global.sorting_set(o, global.scr_layer_change_update(pos, "boss"), 0); });
                                boss_script.plant_kill(pos, pos);
                            }
                            break;
                        case 4:
                            for (int j = 2; j < 3 + global.fight_data.ÐÐÊý; j++)
                            {
                                pos = grass_script.scr_grass(9 - i, 1 + j);
                                global.instance_create<Event_partical>(global.obj_partical, pos+ global.terrian_set(pos), Quaternion.identity, item =>
                                {
                                    item.Play("»ð±¬Õ¨", 11, clip_»ð±¬Õ¨);
                                    item.transform.localScale = Vector3.one * 0.5f;
                                }, o => { global.sorting_set(o, global.scr_layer_change_update(pos, "boss"), 0); });
                                boss_script.plant_kill(pos,pos);
                            }
                            break;
                        default:
                            for (int j = 0; j < global.fight_data.ÐÐÊý; j++)
                            {
                                pos = grass_script.scr_grass(9 - i, 1 + j);
                                global.instance_create<Event_partical>(global.obj_partical, pos+ global.terrian_set(pos), Quaternion.identity, item =>
                                {
                                    item.Play("»ð±¬Õ¨", 11, clip_»ð±¬Õ¨);
                                    item.transform.localScale = Vector3.one * 0.5f;
                                }, o => { global.sorting_set(o, global.scr_layer_change_update(pos, "boss"), 0); });
                                boss_script.plant_kill(pos, pos);
                            }
                            break;
                    }

                }
                break;
            case 2:
                var pos2 = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.fight_data.ÐÐÊý), 1);
                global.instance_create<UnitScript>(obj_boss10_laiwanting, pos2[0], Quaternion.identity, null, o => { global.sorting_set(o, global.scr_layer_change_update(pos2[0], "boss"), 0); });
                break;
            case 3:
                Vector3 pos3;
                pos3 = grass_script.scr_grass_setup(transform.position.x, transform.position.y);
                boss_script.plant_kill(pos3 - new Vector3(global.grass_dx * 4, 0),pos3);
                global.instance_create<UnitScript>(obj_boss10_relang, pos3, Quaternion.identity, null, o => { global.sorting_set(o, global.scr_layer_change_update(pos3, "boss"), 0); });
                global.instance_create<Event_partical>(global.obj_partical, pos3, Quaternion.identity, item =>
                {
                    item.Play("ÁÑºÛ");
                }, o => { global.sorting_set(o, "layer_shadow", 0); });
                break;
            case 4:
                var pos4 = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.fight_data.ÐÐÊý), 5);
                foreach (var temp_pos in pos4)
                {
                    global.instance_create<Event_partical>(global.obj_partical, temp_pos+ global.terrian_set(temp_pos), Quaternion.identity, item =>
                    {
                        item.Play("»ð±¬Õ¨", 11, clip_»ð±¬Õ¨);
                        item.transform.localScale = Vector3.one * 0.5f;
                    }, o => { global.sorting_set(o, global.scr_layer_change_update(temp_pos, "boss"), 0); });
                    boss_script.plant_kill(temp_pos, temp_pos);
                }
                break;
            case 5:
                Vector3 pos5;
                pos5 = grass_script.scr_grass_setup(transform.position.x, transform.position.y);
                global.instance_create<UnitScript>(obj_boss10_qiang, pos5, Quaternion.identity, null, o => { global.sorting_set(o, global.scr_layer_change_update(pos5, "boss"), 0); });
                break;
            case 6:
                var pos6 = boss_script.boss_grass_get(new Vector2Int(2, 2), new Vector2Int(8, 4 + global.fight_data.ÐÐÊý), 1);
                global.instance_create<Event_boss10_heidong_obs>(obj_boss10_heidong, pos6[0], Quaternion.identity, null, o => { global.sorting_set(o, "layer_shadow", 0); });
                break;
            case 7:
                if (!is_heidong_over)
                    animator.Play("ÕÙ»½ºÚ¶´", 0, animation_script.scr_frame_to_time(9, animator.GetCurrentAnimatorClipInfo(0)[0].clip));
                break;
        }
    }
}

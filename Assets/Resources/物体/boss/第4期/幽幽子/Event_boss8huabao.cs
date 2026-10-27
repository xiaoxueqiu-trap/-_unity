using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static Event_fog_tilemap;

public class Event_boss8huabao : MonoBehaviour
{
    [Header("多少植物放大招")]
    public int plant_num_to_make_skill = 6;
    private bool is_skill = false;
    [Header("大招时间")]
    public float skill_alltime = 3f;
    private float skill_time;
    [Header("回血间隔")]
    public float cure_alltime = 3f;
    private float cure_time;
    private bool is_unbeatable = false;

    protected Collider[] _buffer = new Collider[1000]; // 预分配缓冲区

    void Update()
    {
        var now_num = 0;
        int count = Physics.OverlapBoxNonAlloc(transform.position, new Vector3(global.grass_dx, global.grass_dy) * 1.5f, _buffer, Quaternion.identity, LayerMask.GetMask("plant", "plant2", "zombie"));
        for (int i = 0; i < count; i++)
        {
            if (collision_script.collision_all.TryGetValue(_buffer[i], out var component))
            {
                if (component is plantparent p)
                {
                    if (p.is_plant && !p.is_delete_this)
                    {
                        if (!is_skill)
                        {
                            now_num += 1;
                            if (now_num >= plant_num_to_make_skill)
                            {
                                is_skill = true;
                                skill_time = skill_alltime;
                                break;
                            }
                        }
                        else
                        {
                            component.hp -= component.allhp / 3f * Time.deltaTime;
                        }
                    }
                }
            }
        }
        if (is_skill)
        {
            if (!is_unbeatable)
            {
                is_unbeatable = true;
                global.boss_unbeatable += 1;
            }

            if (skill_time <= 0)
            {
                is_skill = false;
                is_unbeatable = false;
                global.boss_unbeatable = Mathf.Max(global.boss_unbeatable - 1, 0);;
            }
            else
            {
                skill_time -= Time.deltaTime;
            }
        }
        else
        {
            if (now_num > 0)
            {
                if (cure_time > 0)
                    cure_time -= Time.deltaTime;
                else
                {
                    Func<plantparent, bool> funcp = c => (!c.is_plant && !c.is_delete_this && !c.tuopan_xuwu);
                    Func<zombieparent, bool> funcz = c => (!c.is_plant);
                    collision_script.scr_collision_all_justify(funcp, funcz, -2, gameObject,
                        c => p_and_z_script.scr_hurt_calculate(now_num * -5f, c, null, 0, 0, 0, false, false), c =>p_and_z_script.scr_hurt_calculate(now_num * -5f, c,null, 0, 0, 0, false, false));
                    cure_time = cure_alltime;
                }
            }
        }
    }
    private void OnDestroy()
    {
        if(is_unbeatable)
            global.boss_unbeatable = Mathf.Max(global.boss_unbeatable - 1, 0);
    }
}

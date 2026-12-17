using JetBrains.Annotations;
using Spine;
using Spine.Unity;
using Spine.Unity.AttachmentTools;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net;
using System.Reflection;
using Unity.Burst.CompilerServices;
using Unity.Entities.UniversalDelegates;
using Unity.Mathematics;
using Unity.VisualScripting;

using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class p_and_z_script : MonoBehaviour
{
    //die_style :0默认，1灰烬，2秒杀
    //is_ignore_defence:0默认，1攻击本体，2同时攻击盾和本体
    //is_sound_play 0无声音，1只有盾声，2盾帽子本体都有
    public static (bool is_def, bool is_no_sound) scr_hurt_calculate(float _atk, gongyuan_parent _hurt_obj,gongyuan_parent self_obj, int is_sound_play = 2, int die_style = 0, int is_ignore_defence = 0, bool is_ignore_hat = false, bool is_hit = true, Action<gongyuan_parent> buff_function = null)
    {
        bool is_def = false;
        bool is_no_sound = false;
        var no_buff = false;
        float real_atk = 0;
        if (_atk > 0)
        {
            if (_hurt_obj is bossparent && die_style != 0)
            {
                _atk *= 0.3f;
            }

            if (self_obj is plantparent)
                real_atk = _atk * (1 - _hurt_obj.plant_damage_reduction);
            else if (self_obj is zombieparent)
                real_atk = _atk * (1 - _hurt_obj.zombie_damage_reduction);
            else
                real_atk = _atk;
        }
        else
        {
            real_atk = _atk;
        }

        if (_hurt_obj is zombie_normal _zombie_normal_obj)
        {
            var zombie_normal_obj = _zombie_normal_obj;
            if (zombie_normal_obj.is_die)
                return (false,false);

            /*
        //雷蘑菇buff
        if (zombie_normal_obj.is_leimogu_buff)
            if (zombie_normal_obj.leimogu_buff)
            {
                zombie_normal_obj.leimogu_buff_time = zombie_normal_obj.leimogu_buff_alltime;
                if (zombie_normal_obj.leimogu_buff_hp >= real_atk)
                    zombie_normal_obj.leimogu_buff_hp -= real_atk;
                else
                    zombie_normal_obj.leimogu_buff_hp = 0;
            }

        //冰块减伤
        if (zombie_normal_obj.object_index == obj_bingkuai and real_atk > 20)
        if (!zombie_normal_obj.hat_rank == 3)
            real_atk = 20;

        //小僵尸
        if (object_get_parent(zombie_normal_obj.object_index) == obj_zombie_property or object_get_parent(zombie_normal_obj.object_index) == obj_zombie_car_property)
    {
        */
            //气球
            if (zombie_normal_obj.fly_hp > 0)
            {
                if(!zombie_normal_obj.temp_unbeatable)
                    zombie_normal_obj.fly_hp -= real_atk;
                if (real_atk <= 0)
                {
                    if (zombie_normal_obj.fly_hp > zombie_normal_obj.fly_allhp)
                        zombie_normal_obj.fly_hp = zombie_normal_obj.fly_allhp;
                }
                else
                {
                    if (zombie_normal_obj.fly_hp < 0 && !zombie_normal_obj.temp_unbeatable)
                        zombie_normal_obj.fly_hp = 0;

                    if (is_hit)
                        zombie_normal_obj.hit = true;
                }
                return (false, false);
            }
            //盾
            if (zombie_normal_obj.defence_hp > 0 && is_ignore_defence != 1 && zombie_normal_obj.defence_rank != 3)
            {
                is_def = true;
                if (real_atk < zombie_normal_obj.defence_hp)
                {
                    if (!zombie_normal_obj.temp_unbeatable)
                        zombie_normal_obj.defence_hp -= real_atk;
                    if (real_atk <= 0)
                    {
                        if (zombie_normal_obj.defence_hp > zombie_normal_obj.defence_allhp)
                            zombie_normal_obj.defence_hp = zombie_normal_obj.defence_allhp;
                    }
                    else
                    {
                        if (is_sound_play > 0 && !is_no_sound)
                            is_no_sound = zombie_normal_obj.hit_sound_play("defence");
                        if (is_hit)
                            zombie_normal_obj.defence_hit = true;
                    }

                    if(is_ignore_defence != 2)
                        return (true, is_no_sound);
                }
                else
                {
                    no_buff = true;

                    if (is_ignore_defence != 2)
                        real_atk -= zombie_normal_obj.defence_hp;
                    if (!zombie_normal_obj.temp_unbeatable)
                        zombie_normal_obj.defence_hp = 0;

                    if (is_sound_play > 0 && !is_no_sound)
                        is_no_sound = zombie_normal_obj.hit_sound_play("defence");
                    if (is_hit)
                        zombie_normal_obj.defence_hit = true;
                }
            }

            if (is_sound_play == 1)
                is_no_sound = true;
            //帽子
            if (zombie_normal_obj.hat_hp > 0 && !is_ignore_hat && zombie_normal_obj.hat_rank != 3)
            {
                if (buff_function != null && !no_buff)
                    buff_function?.Invoke(_hurt_obj);
                if (real_atk < zombie_normal_obj.hat_hp)
                {
                    if (!zombie_normal_obj.temp_unbeatable)
                        zombie_normal_obj.hat_hp -= real_atk;
                    if (real_atk <= 0)
                    {
                        if (zombie_normal_obj.hat_hp > zombie_normal_obj.hat_allhp)
                            zombie_normal_obj.hat_hp = zombie_normal_obj.hat_allhp;
                    }
                    else
                    {
                        if (is_sound_play == 2 && !is_no_sound)
                            is_no_sound = zombie_normal_obj.hit_sound_play("hat");
                        if (is_hit)
                            zombie_normal_obj.hit = true;
                    }
                    return (is_def, is_no_sound);
                }
                else
                {
                    real_atk -= zombie_normal_obj.hat_hp;
                    if (!zombie_normal_obj.temp_unbeatable)
                        zombie_normal_obj.hat_hp = 0;
                }
            }
            //本体
            //共生本体血量互通
            if (_hurt_obj.other_gongyuan is zombie_normal _zombie_normal_obj2)
                zombie_normal_obj = _zombie_normal_obj2;

            if (real_atk < zombie_normal_obj.phy_hp)
            {
                if (real_atk > 0 || !zombie_normal_obj.head_is_throw)
                    if (!_zombie_normal_obj.temp_unbeatable)
                        zombie_normal_obj.phy_hp -= real_atk;
                if (real_atk <= 0)
                {
                    if (zombie_normal_obj.phy_hp > zombie_normal_obj.phy_allhp)
                        zombie_normal_obj.phy_hp = zombie_normal_obj.phy_allhp;
                }
            }
            else
            {
                if (!_zombie_normal_obj.temp_unbeatable)
                {
                    zombie_normal_obj.phy_hp = 0;
                    switch (die_style)
                    {
                        case 1:
                            zombie_normal_obj.byboom = true;
                            _zombie_normal_obj.byboom = true;
                            break;
                        case 2:
                            zombie_normal_obj.kill = 2;
                            _zombie_normal_obj.kill = 2;
                            break;
                    }
                }
            }

            if (buff_function != null && !no_buff)
                buff_function?.Invoke(_hurt_obj);
            if (is_hit)
                _zombie_normal_obj.hit = true;
            if (is_sound_play == 2 && !is_no_sound)
                is_no_sound = _zombie_normal_obj.hit_sound_play("none");

            return (is_def,true);
        }
        else if (_hurt_obj is zombieparent || _hurt_obj is plantparent)
        {
            var hurt_obj = _hurt_obj;
            if (_hurt_obj.other_gongyuan)
                hurt_obj = _hurt_obj.other_gongyuan;

            if (buff_function != null)
                buff_function?.Invoke(_hurt_obj);

            if (!_hurt_obj.temp_unbeatable)
            {
                if (hurt_obj.hp <= real_atk)
                {
                    hurt_obj.hp = 0;
                }
                else
                {
                    hurt_obj.hp -= real_atk;
                }
            }

            if (real_atk <= 0)
            {
                if (hurt_obj.hp > hurt_obj.allhp)
                    hurt_obj.hp = hurt_obj.allhp;
            }
            else
            {
                if (is_hit)
                    _hurt_obj.hit = true;
            }
        }
        return (false, true);
    }
    public static void scr_hurt_calculate_zombie_atk(float _atk, gongyuan_parent _hurt_obj, zombie_normal self_obj, int is_ignore_defence = 0, bool is_ignore_hat = false)
    {
        if (self_obj.change_line)
            return;

        var real_atk = _atk * (1 - _hurt_obj.zombie_damage_reduction);
        if (_hurt_obj is plantparent)
        {
            if (_hurt_obj.is_meihuo_buff2 == 1)
                return;

            var hurt_obj = _hurt_obj;
            if (_hurt_obj.other_gongyuan)
                hurt_obj = _hurt_obj.other_gongyuan;

            if (hurt_obj.hp <= real_atk)
            {
                if (!_hurt_obj.temp_unbeatable)
                {
                    _hurt_obj.zombie_eat_sound(true);
                    hurt_obj.hp = 0;
                }
            }
            else
            {
                if (!_hurt_obj.temp_unbeatable)
                    hurt_obj.hp -= real_atk;
            }

            if (real_atk <= 0)
            {
                if (hurt_obj.hp > hurt_obj.allhp)
                    hurt_obj.hp = hurt_obj.allhp;
            }
        }
        else if (_hurt_obj is zombie_normal zombie_normal_obj)
        {
            if (zombie_normal_obj.is_die)
                return;

            /*
        //雷蘑菇buff
        if (zombie_normal_obj.is_leimogu_buff)
            if (zombie_normal_obj.leimogu_buff)
            {
                zombie_normal_obj.leimogu_buff_time = zombie_normal_obj.leimogu_buff_alltime;
                if (zombie_normal_obj.leimogu_buff_hp >= real_atk)
                    zombie_normal_obj.leimogu_buff_hp -= real_atk;
                else
                    zombie_normal_obj.leimogu_buff_hp = 0;
            }

        //冰块减伤
        if (zombie_normal_obj.object_index == obj_bingkuai and real_atk > 20)
        if (!zombie_normal_obj.hat_rank == 3)
            real_atk = 20;

        //小僵尸
        if (object_get_parent(zombie_normal_obj.object_index) == obj_zombie_property or object_get_parent(zombie_normal_obj.object_index) == obj_zombie_car_property)
    {
        */

            if (zombie_normal_obj.fly_hp > 0)
            {
                if (!_hurt_obj.temp_unbeatable)
                    zombie_normal_obj.fly_hp -= real_atk;
                if (real_atk <= 0)
                {
                    if (zombie_normal_obj.fly_hp > zombie_normal_obj.fly_allhp)
                        zombie_normal_obj.fly_hp = zombie_normal_obj.fly_allhp;
                }
                return;
            }

            if (zombie_normal_obj.defence_hp > 0 && is_ignore_defence != 1 && zombie_normal_obj.defence_rank != 3)
            {
                if (real_atk < zombie_normal_obj.defence_hp)
                {
                    if (!_hurt_obj.temp_unbeatable)
                        zombie_normal_obj.defence_hp -= real_atk;
                    if (real_atk <= 0)
                    {
                        if (zombie_normal_obj.defence_hp > zombie_normal_obj.defence_allhp)
                            zombie_normal_obj.defence_hp = zombie_normal_obj.defence_allhp;
                    }
                    if (is_ignore_defence != 2)
                        return;
                }
                else
                {
                    if (is_ignore_defence != 2)
                        real_atk -= zombie_normal_obj.defence_hp;
                    if (!_hurt_obj.temp_unbeatable)
                        zombie_normal_obj.defence_hp = 0;
                }

            }

            if (zombie_normal_obj.hat_hp > 0 && !is_ignore_hat && zombie_normal_obj.hat_rank != 3)
            {
                if (real_atk < zombie_normal_obj.hat_hp)
                {
                    if (!_hurt_obj.temp_unbeatable)
                        zombie_normal_obj.hat_hp -= real_atk;
                    if (real_atk <= 0)
                    {
                        if (zombie_normal_obj.hat_hp > zombie_normal_obj.hat_allhp)
                            zombie_normal_obj.hat_hp = zombie_normal_obj.hat_allhp;
                    }
                    return;
                }
                else
                {
                    real_atk -= zombie_normal_obj.hat_hp;
                    if (!_hurt_obj.temp_unbeatable)
                        zombie_normal_obj.hat_hp = 0;
                }
            }

            //本体
            //共生本体血量互通
            if (_hurt_obj.other_gongyuan is zombie_normal _zombie_normal_obj2)
                zombie_normal_obj = _zombie_normal_obj2;

            if (real_atk < zombie_normal_obj.phy_hp)
            {
                if (real_atk > 0 || !zombie_normal_obj.head_is_throw)
                    if (!_hurt_obj.temp_unbeatable)
                        zombie_normal_obj.phy_hp -= real_atk;
                if (real_atk <= 0)
                {
                    if (zombie_normal_obj.phy_hp > zombie_normal_obj.phy_allhp)
                        zombie_normal_obj.phy_hp = zombie_normal_obj.phy_allhp;
                }
            }
            else
            {
                if (!_hurt_obj.temp_unbeatable)
                {
                    zombie_normal_obj.phy_hp = 0;
                    _hurt_obj.zombie_eat_sound(true);
                }
            }
        }
        else if (_hurt_obj is zombieparent zombieparent_obj)
        {
            if (zombieparent_obj.hp <= real_atk)
            {
                if (!_hurt_obj.temp_unbeatable)
                {
                    zombieparent_obj.hp = 0;
                    _hurt_obj.zombie_eat_sound(true);
                }
            }
            else
            {
                if (!_hurt_obj.temp_unbeatable)
                    zombieparent_obj.hp -= real_atk;
            }

            if (real_atk <= 0)
            {
                if (zombieparent_obj.hp > zombieparent_obj.allhp)
                    zombieparent_obj.hp = zombieparent_obj.allhp;
            }
        }
    }

    public static void scr_hurt_calculate_zombie_hit(float _atk, gongyuan_parent _hurt_obj, zombie_normal _self_obj, int is_ignore_defence = 0, bool is_ignore_hat = false)
    {
        var real_atk = _atk * (1 - _hurt_obj.zombie_damage_reduction);
        _hurt_obj.zombie_eat_sound(false);
        if (_hurt_obj is zombie_normal zombie_normal_obj)
        {
            if (zombie_normal_obj.is_die)
                return;

            /*
        //雷蘑菇buff
        if (zombie_normal_obj.is_leimogu_buff)
            if (zombie_normal_obj.leimogu_buff)
            {
                zombie_normal_obj.leimogu_buff_time = zombie_normal_obj.leimogu_buff_alltime;
                if (zombie_normal_obj.leimogu_buff_hp >= real_atk)
                    zombie_normal_obj.leimogu_buff_hp -= real_atk;
                else
                    zombie_normal_obj.leimogu_buff_hp = 0;
            }

        //冰块减伤
        if (zombie_normal_obj.object_index == obj_bingkuai and real_atk > 20)
        if (!zombie_normal_obj.hat_rank == 3)
            real_atk = 20;

        //小僵尸
        if (object_get_parent(zombie_normal_obj.object_index) == obj_zombie_property or object_get_parent(zombie_normal_obj.object_index) == obj_zombie_car_property)
    {
        */

            if (zombie_normal_obj.fly_hp > 0)
            {
                if (real_atk > 0)
                {
                    zombie_normal_obj.hit = true;
                }
                return;
            }

            if (zombie_normal_obj.defence_hp > 0 && is_ignore_defence != 1 && zombie_normal_obj.defence_rank != 3)
            {
                if (real_atk < zombie_normal_obj.defence_hp)
                {
                    if (real_atk > 0)
                    {
                        zombie_normal_obj.defence_hit = true;
                    }
                    if (is_ignore_defence != 2)
                        return;
                }
                else
                {
                    if (is_ignore_defence != 2)
                        real_atk -= zombie_normal_obj.defence_hp;

                    zombie_normal_obj.defence_hit = true;
                }

            }

            if (zombie_normal_obj.hat_hp > 0 && !is_ignore_hat && zombie_normal_obj.hat_rank != 3)
            {
                if (real_atk < zombie_normal_obj.hat_hp)
                {
                    if (real_atk > 0)
                    {
                        zombie_normal_obj.hit = true;
                    }
                    return;
                }
            }

            zombie_normal_obj.hit = true;
        }
        else if(_hurt_obj is plantparent p)
        {
            //吃到魅惑菇
            if (p.is_meihuo_buff2 == 1)
            {
                p.is_meihuo_buff2 = -1;
                p.scr_die(p.is_fuhuo, p.is_toumin);
                if (_self_obj.can_meihuo)
                    _self_obj.meihuo_set();

                return;
            }

            if (real_atk > 0)
                _hurt_obj.hit = true;
        }
        else if (_hurt_obj is zombieparent)
        {
            if (real_atk > 0)
                _hurt_obj.hit = true;
        }
    }
    public static zombie_normal scr_zombie_create(Zombie_data zombiedata, Heterotactic_data hete_data, float posx, int layer_num, bool is_meihuo = false,bool is_imitate = false,Vector2 color_multipal = default, int[] zhanwei_set = null)
    {
        var num = grass_script.scr_grass(0,layer_num).y;
        var zombie1 = global.instance_create<zombie_normal>(zombiedata.僵尸实例, new Vector3(posx,num), UnityEngine.Quaternion.identity, item =>
        {
            item.zombiedata = zombiedata;

            if (hete_data != null)
            {
                item.hete_data = hete_data;
                var h = global.instance_create<heterotacticparent>(hete_data.异变实例, new Vector3(posx, num), Quaternion.identity,
                    item2 => { item2.main = item; },
                    o => o.transform.SetParent(item.transform)).return_t;
                item.hete_parent = h;

                var addhp = h.addhp;
                item.allhp += addhp;
                item.phy_hp += addhp;
            }
            if (is_meihuo)
                item.will_meihuo = true;
            if(is_imitate)
            {
                item.imitate = true;
                item.模仿灰色倍率 = color_multipal;
            }
            if(zhanwei_set != null)
            {
                item.no_set_zhanwei = true;
                item.zhanwei_select = zhanwei_set[0];
                item.zhanwei_id = zhanwei_set[1];
            }
        }).return_t;
        return zombie1;
    }

    public static void scr_plant_create(Card_data card_data,Vector3 pos,bool is_imitate)
    {
        if (is_imitate)
        {
            var b = global.instance_create<Event_mofangzhe>(global.imitate_plant, pos, Quaternion.identity,
                item => { item.carddata = card_data; }).return_t;
        }
        else
        {
            plantparent a = null;
            a = global.instance_create<plantparent>(card_data.对应实例, pos, Quaternion.identity, item =>
            {
                item.plant_self_card = card_data.图案;
                item.plant_self_obj = card_data.对应实例;
                item.carddata = card_data;
            }).return_t;
        }
    }
}



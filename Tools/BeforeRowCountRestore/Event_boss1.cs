using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using UnityEngine;
using System.Linq;
using NUnit.Framework;

public class Event_boss1 : bossparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject boss1;
    [SerializeField] private GameObject obj_boss1chuansong;
    [SerializeField] private GameObject obj_boss1jinzhitongxing;
    [SerializeField] private GameObject obj_boss1huanwei;
    [SerializeField] private GameObject obj_boss1zhaohuan;
    [SerializeField] private GameObject obj_boss1changecard;
    [SerializeField] private GameObject obj_boss1nosun;
    [SerializeField] private GameObject obj_boss1lieche;
    [SerializeField] private GameObject obj_boss1zhenxie;
    [SerializeField] private Zombie_data obj_lian;
    [SerializeField] private GameObject obj_boss1fenshouji;
    [SerializeField] private GameObject obj_boss1bayunlan;
    [SerializeField] private GameObject obj_youyouzi;
    [SerializeField] private GameObject obj_yaomen;
    [SerializeField] private AudioClip mirror;
    [SerializeField] private AudioClip ren;
    [SerializeField] private AudioClip wupu;

    public int now_rank = 0; //当前形态

    [Header("另一个召唤时间")]
    public float alltime = 3;
    [Header("进场地间隔")]
    public float onplace_time = 20;
    [Header("在场持续时间")]
    public float outplace_time = 10;
    private float death_time = 3;
    [HideInInspector] public float onplace_temp_time;
    [HideInInspector] public bool is_chuansong = false;
    [HideInInspector] public Event_boss1 other_boss1;
    private int death_rank = 0;
    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        base.On_Start_Init();
        animator.Play("appear");
        if (!infinity_hp)
        {
            now_rank = 2;
            death_time = 10;
            onplace_temp_time = onplace_time;
        }
        else
        {
            now_rank = 0;
            death_time = 3;
        }
        boxcollider.enabled = false;
        main_skill_pool = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 };//默认顺序
    }

    protected override void LateUpdate()
    {
        base.LateUpdate();
        //召唤出来的另一个boss始终排在本体后面一格
        if (no_zhanwei_set)
            return;

        if (other_boss1 != null && other_boss1 != this)
        {
            other_boss1.no_zhanwei_set = true;
            other_boss1.set_sorting(sorting_group.sortingLayerName, sorting_group.sortingOrder - 1);
        }
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        
        if (boss_now_rank != 1)
            return;

        if (now_rank == 2)
        {
            if (other_boss1 == null)
            {
                alltime -= Time.deltaTime;
                if (alltime <= 0)
                {
                    other_boss1 = global.instance_create<Event_boss1>(boss1, new Vector3(transform.position.x, grass_script.scr_grass(0, 2).y), Quaternion.identity, item =>
                    {
                        item.flag_persistent = -1;
                        item.time_persistent = -1;
                        item.hp = -1;
                        item.allhp = -1;
                        item.flag = -1;
                        item.now_rank = 3;
                        item.other_boss1 = this;
                        item.no_zhanwei_set = true;
                        item.temp_sortingOrder = 0;
                    }, o => { global.sorting_set(o, "layer_boss", 0); }).return_t;
                }
            }
        
            onplace_temp_time -= Time.deltaTime;
            //进场
            if (is_in_war)
            {
                if (onplace_temp_time <= 0)
                {
                    if (!is_chuansong)
                    {
                        is_chuansong = true;
                        global.instance_create<Event_boss1_chuansong>(obj_boss1chuansong, main_pos, Quaternion.identity, item =>
                        {
                            item.boss1 = this;
                            item.des_pos = self_transform.position;
                            item.is_zhenchuan = false;
                        }, o => { global.sorting_set(o, "layer_boss", 10); });
                        GameWorld.Instance.sound_play(mirror);
                    }
                }
            }
            else
            {
                if (onplace_temp_time <= 0)
                {
                    if(!is_chuansong)
                    {
                        is_chuansong = true;
                        var pos_list = boss_script.boss_grass_get(new Vector2Int(3, 1), new Vector2Int(7, global.fight_data.行数), 1);
                        global.instance_create<Event_boss1_chuansong>(obj_boss1chuansong, main_pos, Quaternion.identity, item =>
                        {
                            item.boss1 = this;
                            item.des_pos = pos_list[0];
                            item.is_zhenchuan = true;
                        }, o => { global.sorting_set(o, "layer_boss", 10); });
                        GameWorld.Instance.sound_play(mirror);
                    }
                }
            }
        }

        if (!is_make_skill)
        {
            if (skill_time > 0)
                skill_time -= Time.deltaTime;
            else
            {
                if (global.flag >= flag + 10 && now_rank == 0)
                    now_rank = 1;
                is_set_skill = 1;
            }
        }
        else
        {
            switch(skill)
            {
                //禁止通行
                case 0:
                    switch(skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            event_num = 0;
                            animator.Play("fight");
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //换位
                case 1:
                    switch (skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            event_num = 1;
                            animator.Play("fight");
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //召唤铁桶
                case 2:
                    switch (skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            event_num = 2;
                            animator.Play("fight");
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //换卡
                case 3:
                    switch (skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            event_num = 3;
                            animator.Play("fight");
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //抢阳光
                case 4:
                    switch (skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            event_num = 4;
                            animator.Play("fight");
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //列车
                case 5:
                    switch (skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            event_num = 5;
                            animator.Play("fight");
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //正邪
                case 6:
                    switch (skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            event_num = 6;
                            animator.Play("fight");
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //恋
                case 7:
                    switch (skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            event_num = 7;
                            animator.Play("fight");
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //封兽鵺
                case 8:
                    switch (skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            event_num = 8;
                            animator.Play("fight");
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //八云蓝
                case 9:
                    switch (skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            event_num = 9;
                            animator.Play("fight");
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //幽幽子
                case 10:
                    switch (skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            event_num = 10;
                            animator.Play("fight");
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //妖梦
                case 11:
                    switch (skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            event_num = 11;
                            animator.Play("fight");
                            break;
                        case 1:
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
        List<Vector3> pos_list = new List<Vector3>();
        switch (event_num)
        {
            case 0:
                pos_list = boss_script.boss_grass_get(new Vector2Int(2, 1), new Vector2Int(8, global.fight_data.行数), 1);

                for (int i = 0; i < pos_list.Count; i++)
                {
                    var _layer_num = grass_script.scr_grass_reversal(0, pos_list[i].y).y;
                    var _layer_id = "layer_fight_line_boss_" + _layer_num.ToString();
                    global.instance_create<UnitScript>(obj_boss1jinzhitongxing, pos_list[i], Quaternion.identity, null, o => { global.sorting_set(o, _layer_id, -zhanwei_nowid); });
                }
                GameWorld.Instance.sound_play(wupu);
                break;
            case 1:
                pos_list = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.fight_data.行数), 6);
                var all = pos_list.Count;
                var half_all = all / 2;
                for (int i = 0; i < half_all; i++)
                {
                    var _layer_num = grass_script.scr_grass_reversal(0, pos_list[i].y).y;
                    var _layer_id = "layer_fight_line_boss_" + _layer_num.ToString();
                    global.instance_create<Event_boss1_huanwei>(obj_boss1huanwei, pos_list[i], Quaternion.identity, item =>
                    {
                        item.des_pos = pos_list[i + half_all];
                        item.layer_num = -zhanwei_nowid;
                    }, o => { global.sorting_set(o, _layer_id, -zhanwei_nowid); });
                }
                GameWorld.Instance.sound_play(mirror);
                break;
            case 2:
                pos_list = boss_script.boss_grass_get(new Vector2Int(5, 1), new Vector2Int(8, global.fight_data.行数), 3, 2);

                for (int i = 0; i < pos_list.Count; i++)
                {
                    var _layer_num = grass_script.scr_grass_reversal(0, pos_list[i].y).y;
                    var _layer_id = "layer_fight_line_boss_" + _layer_num.ToString();
                    global.instance_create<UnitScript>(obj_boss1zhaohuan, pos_list[i], Quaternion.identity, null, o => { global.sorting_set(o, _layer_id, -zhanwei_nowid); });
                }
                GameWorld.Instance.sound_play(wupu);
                break;
            case 3:
                var card_list = boss_script.boss_cards_get(3);

                for (int i = 0; i < card_list.Count; i++)
                {
                    var card = card_list[i];
                    var tra = card.transform;
                    global.instance_create<Event_boss1cardchange>(obj_boss1changecard, tra.position, Quaternion.identity, item =>
                    {
                        item.card = card;
                    }, o => { o.transform.SetParent(tra); global.sorting_set(o, "layer_background", 0); });
                }
                GameWorld.Instance.sound_play(mirror);
                break;
            case 4:
                GameWorld.Instance.sound_play(ren);
                global.instance_create<Event_boss1nosun>(obj_boss1nosun, transform.position + new Vector3(-0.3f, 0.3f), Quaternion.identity, item =>
                {
                    item.goal_pos = global.main_camera_pos + new Vector3(-4 + 0.39f, 3 - 0.34f, 10);
                    item.change_pos_speed = 20f;
                    item.style = 0;
                }, o => { global.sorting_set(o, "layer_startcard", 1); });
                break;
            case 5:
                pos_list = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(4, global.fight_data.行数), 1);

                for (int i = 0; i < pos_list.Count; i++)
                {
                    var _layer_num = grass_script.scr_grass_reversal(pos_list[i].x, pos_list[i].y);
                    var _layer_id = "layer_fight_line_boss_" + _layer_num.y.ToString();
                    global.instance_create<Event_boss1_lieche>(obj_boss1lieche, pos_list[i], Quaternion.identity, item =>
                    {
                        item.des = 1 + Random.Range(5, Mathf.Min(7, 9 - _layer_num.x) + 1);
                    }, o => { global.sorting_set(o, _layer_id, -zhanwei_nowid); });
                }
                GameWorld.Instance.sound_play(wupu);
                break;
            case 6:
                pos_list = boss_script.boss_grass_get(new Vector2Int(1, 2), new Vector2Int(7, global.fight_data.行数), 1);

                for (int i = 0; i < pos_list.Count; i++)
                {
                    var pos10 = pos_list[i] + new Vector3(global.grass_dx, 0);
                    var _layer_num = grass_script.scr_grass_reversal(0, pos10.y);
                    var _layer_id = "layer_fight_line_boss_" + _layer_num.y.ToString();
                    global.instance_create<UnitScript>(obj_boss1zhenxie, pos10, Quaternion.identity, null, o => { global.sorting_set(o, _layer_id, -zhanwei_nowid); });
                }
                break;
            case 7:
                var _grass_x = UnityEngine.Random.Range(8f, 9f);
                var grass_pos = grass_script.scr_grass(_grass_x, 0, false);
                var zombie1 = p_and_z_script.scr_zombie_create(obj_lian, null, grass_pos.x, UnityEngine.Random.Range(2, global.fight_data.行数)).GetComponent<Event_lianzou>();
                break;
            case 8:
                var pos2 = global.main_camera_pos + new Vector3(-4.1f, 1f, 10);
                global.instance_create<UnitScript>(obj_boss1fenshouji, pos2, Quaternion.identity, null, o => { global.sorting_set(o, "layer_boss", 0); });
                break;
            case 9:
                var pos3 = global.main_camera_pos + new Vector3(-4.1f, -0.55f, 10);
                global.instance_create<UnitScript>(obj_boss1bayunlan, pos3, Quaternion.identity, null, o => { global.sorting_set(o, "layer_boss", 0); });
                break;
            case 10:
                var pos4 = global.main_camera_pos + new Vector3(-4.1f, -0.55f, 10);
                global.instance_create<UnitScript>(obj_youyouzi, pos4, Quaternion.identity, null, o => { global.sorting_set(o, "layer_boss", 0); });
                break;
            case 11:
                pos_list = boss_script.boss_grass_get(new Vector2Int(3, 2), new Vector2Int(7, global.fight_data.行数 - 1), 1);
                var pos = pos_list[0];
                global.instance_create<UnitScript>(obj_yaomen, pos, Quaternion.identity, null, o => { global.sorting_set(o, "layer_boss", -1); });
                break;
        }
    }
    //释放技能或死亡
    public override void idle_anim_set()
    {
        if (is_set_skill == 0)
            return;

        switch (is_set_skill)
        {
            case 1:
                //技能选取
                is_make_skill = true;
                switch (now_rank)
                {
                    case 0:
                        if (skill_pool_num <= 0)
                        {
                            skill_pool_num = 1;
                            var _skill_pool = new List<int> { 0, 1, 2, 9 };//初始顺序
                            skill_pool = _skill_pool
                            .OrderBy(x => UnityEngine.Random.value)
                            .ToList();

                            currentIndex = 0;
                            main_skill_pool = new List<int> { 0, 1, 2, 9 };//默认顺序
                        }
                        if (currentIndex >= skill_pool.Count)
                        {
                            skill = skill_set();
                            last_skill = skill;
                        }
                        else
                        {
                            Debug.Log("dd");
                            skill = skill_pool[currentIndex++];
                            last_skill = skill;
                        }
                        break;
                    case 1:
                        if (skill_pool_num <= 1)
                        {
                            skill_pool_num = 2;
                            var _skill_pool = new List<int> { 3, 4, 5, 6, 7, 8, 10, 11 };//初始顺序
                            skill_pool = _skill_pool
                            .OrderBy(x => UnityEngine.Random.value)
                            .ToList();

                            currentIndex = 0;
                            temp_currentIndex = 0;
                            main_skill_pool = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 };//默认顺序
                        }
                        var is_add = temp_currentIndex == 3 || temp_currentIndex == 6;
                        if (currentIndex >= skill_pool.Count || is_add)
                        {
                            skill = skill_set();
                            last_skill = skill;
                            if (is_add)
                                temp_currentIndex++;
                        }
                        else
                        {
                            skill = skill_pool[currentIndex++];
                            temp_currentIndex++;
                            last_skill = skill;
                        }
                        break;
                    case 2:
                    case 3:
                        if (skill_pool_num <= 0)
                        {
                            skill_pool_num = 1;
                            main_skill_pool = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 };//默认顺序
                        }
                        if (currentIndex >= skill_pool.Count)
                        {
                            skill = skill_set();
                            last_skill = skill;
                        }
                        break;
                }

                skill_rank = 0;
                switch (skill)
                {
                    case 0: skill_time = 15; break;
                    case 1: skill_time = 15; break;
                    case 2: skill_time = 15; break;
                    case 3: skill_time = 15; break;
                    case 4: skill_time = 15; break;
                    case 5: skill_time = 15; break;
                    case 6: skill_time = 15; break;
                    case 7: skill_time = 15; break;
                    case 8: skill_time = 20; break;
                    case 9: skill_time = 15; break;
                    case 10: skill_time = 15; break;
                    case 11: skill_time = 15; break;
                    default: skill_time = 15; break;
                }
                break;
            case 2:
                animator.Play("die",0,0);
                death_rank = 3;
                break;
            case 3:
                animator.Play("die",0,0);
                death_rank = 1;
                break;
        }
        is_set_skill = 0;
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
    protected override void is_disaappear()
    {
        if (now_rank == 2)
        {
            if (is_in_war)
            {
                if (!is_chuansong)
                {
                    is_chuansong = true;
                    global.instance_create<Event_boss1_chuansong>(obj_boss1chuansong, main_pos, Quaternion.identity, item =>
                    {
                        item.boss1 = this;
                        item.des_pos = self_transform.position;
                        item.is_zhenchuan = false;
                    }, o => { global.sorting_set(o, "layer_boss", 1); });
                }
            }
            else
            {
                switch (death_rank)
                {
                    case 0:
                        if (other_boss1)
                        {
                            other_boss1.kill = 1;
                            other_boss1.death_time = 0;
                        }
                        death_rank = 1;
                        break;
                    case 1:
                        var pos = global.main_camera_pos + new Vector3(5 - 0.7f, 0f, 10);
                        if (base.scr_change_pos(0.5f, pos))
                        {
                            death_rank = 2;
                        }
                        break;
                    case 2:
                        death_time -= Time.deltaTime;
                        if (death_time <= 0)
                        {
                            is_set_skill = 2;
                        }
                        break;
                    case 3:
                        death_rank = 4;
                        break;
                    case 4:
                        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                        {
                            global.allflag = 1;
                            var black = true;
                            foreach(var boss in boss_all)
                                if(boss.gameObject != gameObject)
                                {
                                    black = false;
                                    break;
                                }
                            if(black)
                            {
                                if (obj_scene_bac.Length>0)
                                    obj_scene_bac[0].SetActive(true);
                                if (obj_scene_windowbla.Length>0)
                                    obj_scene_windowbla[0].SetActive(true);
                            }
                            if(obj_blood)
                                Destroy(obj_blood);
                            global.infinity_flag = 0;
                            global.no_win -= 1;
                            global.ui.fightcontrol.is_last_wave_active = true;
                            Destroy(gameObject);
                        }
                        break;
                }

            }
        }
        else
        {
            switch (death_rank)
            {
                case 0:
                    death_time -= Time.deltaTime;
                    if (death_time <= 0)
                        is_set_skill = 3;
                    break ;
                case 1:
                    death_rank = 2;
                    break;
                case 2:
                    if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                    {
                        Destroy(gameObject);
                    }
                    break;
            }
        }
    }
    protected override int skill_set()
    {
        if (other_boss1 != null)
        {
            return main_skill_pool
            .Where(item => item != last_skill && item != other_boss1.last_skill &&
            !(global.boss1_bayunlan && (item == 9 || item == 8 || item == 10)) &&
            !(global.boss1_zhenxie && item == 6) &&
            !(global.boss1_lian && item == 7) &&
            !(global.boss1_yaomeng && item == 11))
            .OrderBy(x => Random.value)  // 随机排序
            .First();
        }
        else
        {
            return main_skill_pool
            .Where(item => item != last_skill &&
            !(global.boss1_bayunlan && (item == 9 || item == 8 || item == 10)) &&
            !(global.boss1_zhenxie && item == 6) &&
            !(global.boss1_lian && item == 7) &&
            !(global.boss1_yaomeng && item == 11))
            .OrderBy(x => Random.value)  // 随机排序
            .First();
        }
    }
}

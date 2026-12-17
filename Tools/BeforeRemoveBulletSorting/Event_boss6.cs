using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss6 : bossparent
{
    [Header("预制体引用")]
    public GameObject[] change_plant;   // 变植物：替换成的植物（金盏花/向日葵）
    public Card_data[] change_card;     // 变卡：替换成的卡牌（金盏花/向日葵）
    public GameObject obj_boss6fx_flower;   // 变花特效

    [Header("动画状态名")]
    public string anim_appear = "登场";
    public string anim_idle = "idle";
    public string anim_change_card = "变卡";
    public string anim_change_plant = "变植物";

    [Header("登场")]
    public float appear_timeout = 6f;      // 登场动画兜底时间，防止状态名不对卡死
    public float first_skill_delay = 2f;   // 登场结束后第一次放技能的间隔

    [Header("技能节奏")]
    public float skill_cd = 3f;            // 两次技能之间的间隔

    [Header("技能数量(左闭右开)")]
    public Vector2Int change_card_num = new Vector2Int(1, 3);   // 1~2 张卡
    public Vector2Int change_plant_num = new Vector2Int(1, 4);  // 1~3 棵植物

    //登场是否播完
    private bool is_appear_done = false;
    private float appear_timer = 0f;

    //本次技能效果是否已经生效（动画事件没配上的时候兜底）
    private bool is_effect_done = false;

    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        base.On_Start_Init();
        is_appear_done = false;
        appear_timer = 0f;
        spriteRenderer.color = Color.white;
        play_anim(anim_appear);
    }

    //登场：播完登场动画再进入战斗
    protected override bool is_appear()
    {
        if (is_appear_done)
            return true;

        appear_timer += Time.deltaTime;
        if (!anim_finished(anim_appear) && appear_timer < appear_timeout)
            return false;

        is_appear_done = true;
        play_anim(anim_idle);
        skill_time = first_skill_delay;
        return true;
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        //消失由基类 bossparent 的 is_disaappear 处理
        if (boss_now_rank != 1 || !is_appear_done)
            return;

        if (!is_make_skill)
        {
            if (skill_time > 0f)
            {
                skill_time -= Time.deltaTime;
                return;
            }
            skill_start();
        }
        else
        {
            skill_update();
        }
    }

    //选技能：0 变卡，1 变植物，尽量不连着放同一个
    private void skill_start()
    {
        skill = UnityEngine.Random.Range(0, 2);
        if (skill == last_skill)
            skill = skill == 0 ? 1 : 0;

        last_skill = skill;
        skill_rank = 0;
        is_make_skill = true;
        is_effect_done = false;
    }

    private void skill_update()
    {
        switch (skill)
        {
            //换卡：把场上几张卡变成金盏花/向日葵
            case 0:
                if (wait_intro(anim_change_card))
                {
                    apply_skill_effect();
                    play_anim(anim_idle);
                    skill_end();
                }
                break;
            //换植物：把场上几棵植物变成金盏花/向日葵
            case 1:
                if (wait_intro(anim_change_plant))
                {
                    apply_skill_effect();
                    play_anim(anim_idle);
                    skill_end();
                }
                break;
            default:
                skill_end();
                break;
        }
    }

    /// <summary>
    /// 出招前先放立绘，立绘消失后播技能动画，动画播完才触发效果
    /// 返回 true 表示可以触发效果了
    /// </summary>
    private bool wait_intro(string attack_anim)
    {
        if (skill_rank == 0)
        {
            if (picture_ready())
            {
                play_anim(attack_anim);
                skill_rank = 1;
            }
            return false;
        }

        if (skill_rank == 1)
        {
            if (anim_finished(attack_anim))
            {
                skill_rank = 2;
                return true;
            }
            return false;
        }

        return true;
    }

    private bool picture_ready()
    {
        if (boss_picture_spr == null || boss_picture_spr.Length == 0)
            return true;
        return scr_boss_picture_create(0);
    }

    private void skill_end()
    {
        is_make_skill = false;
        skill_rank = 0;
        skill_time = skill_cd;
    }

    private void play_anim(string state_name)
    {
        if (animator == null || string.IsNullOrEmpty(state_name))
            return;
        animator.Play(state_name, 0, 0f);
    }

    //当前动画是否放完（只认指定状态，避免切状态那一帧误判）
    private bool anim_finished(string state_name)
    {
        if (animator == null)
            return true;
        if (string.IsNullOrEmpty(state_name))
            return true;

        var info = animator.GetCurrentAnimatorStateInfo(0);
        if (!info.IsName(state_name))
            return false;
        return info.normalizedTime >= 1f;
    }

    //动画事件：变卡动画里触发 0，变植物动画里触发 1
    public override void anim_event()
    {
        if (boss_now_rank != 1 || !is_appear_done)
            return;

        switch (event_num)
        {
            case 0:
                is_effect_done = true;
                change_cards();
                break;
            case 1:
                is_effect_done = true;
                change_plants();
                break;
        }
    }

    //兜底：动画事件没触发的话，动画放完再补一次
    private void apply_skill_effect()
    {
        if (is_effect_done)
            return;
        is_effect_done = true;

        if (skill == 0)
            change_cards();
        else
            change_plants();
    }

    //把场上随机几张卡改成金盏花/向日葵
    private void change_cards()
    {
        if (change_card == null || change_card.Length == 0)
            return;

        int num = UnityEngine.Random.Range(change_card_num.x, change_card_num.y);
        if (num <= 0)
            return;

        List<cardfightparent> list = boss_script.boss_cards_get(num);
        for (int i = 0; i < list.Count; i++)
        {
            var card = list[i];
            if (card == null)
                continue;

            var data = change_card[UnityEngine.Random.Range(0, change_card.Length)];
            //一次性卡换卡：把旧卡占的补位名额还回去，再按新卡扣（咖啡豆 / 墓碑吞噬者）
            card.card_data_change_count(card.card_data, data);
            card.default_carddata(data, null);
            //同步费用/冷却，否则还按原卡的数值来
            card.setting(card.is_no_count, card.is_no_cd);
            spawn_flower(card.transform.position);
        }
    }

    //把场上随机几棵植物换成金盏花/向日葵
    private void change_plants()
    {
        if (change_plant == null || change_plant.Length == 0)
            return;

        int num = UnityEngine.Random.Range(change_plant_num.x, change_plant_num.y);
        if (num <= 0)
            return;

        //优先挑有植物的格子，跳过本来就已经是向日葵/金盏花的
        List<Vector3> list = boss_script.boss_grass_get(
            new Vector2Int(1, 1),
            new Vector2Int(9, global.本关行数),
            num, 0, new string[] { "向日葵", "金盏花" });

        Func<plantparent, bool> funcp = c => c.is_plant && !c.is_delete_this && !c.tuopan_xuwu;
        Func<zombieparent, bool> funcz = _ => false;
        int mask = LayerMask.GetMask("plant", "plant2");

        for (int i = 0; i < list.Count; i++)
        {
            var plant = collision_script.scr_collision_point_justify(
                list[i], _buffer, mask, funcp, funcz, -2, gameObject);
            if (plant == null)
                continue;

            var layer = plant.layer_id;
            // 先用调好的 plant_kill 销毁原植物，再放新的
            boss_script.plant_kill(list[i], list[i]);
            global.instance_create<plantparent>(change_plant[UnityEngine.Random.Range(0, change_plant.Length)], list[i], Quaternion.identity, null, o => { global.sorting_set(o, layer, 0); });
            spawn_flower(list[i]);
        }
    }

    //在指定位置播一次「变花」特效
    private void spawn_flower(Vector3 pos)
    {
        if (obj_boss6fx_flower == null)
            return;

        global.instance_create<UnitScript>(obj_boss6fx_flower, pos, Quaternion.identity, null, o => { global.sorting_set(o, "layer_partical", 1); });
        //var fx = go.GetComponent<Event_boss7fx>();
        //if (fx != null)
            //fx.setup("变花", 0f, false, 0f, true);
    }
}

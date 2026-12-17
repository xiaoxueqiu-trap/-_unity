using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Event_boss5 : bossparent
{
    [Header("预制体引用")]
    public GameObject obj_boss5paopao;
    public GameObject obj_boss5feiche;
    [Header("泡泡出现间隔")]
    public float paopao_time = 0.1f;
    private float temp_time = 0;
    private int paopao_num = 1;
    private List<Vector3> pos = new List<Vector3>();
    private int pop_num = 0;
    [SerializeField] private AudioClip bui;
    [SerializeField] private AudioClip mofa;
    [SerializeField] private AudioClip zizi;
    [SerializeField] private AudioClip fashe;
    private int currentIndex2 = 0;
    protected override void Awake()
    {
        base.Awake();
        skill_rank = 0;
        boxcollider.enabled = false;
        spriteRenderer.color = new Color(1, 1, 1, 0);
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
                is_set_skill = 1;
                idle_anim_set();
            }
        }
        else
        {
            switch(skill)
            {
                //泡泡
                case 0:
                    switch (skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            animator.Play("fight");
                            paopao_num = 3;
                            spark_create("梦符「粉红元素」", 1, 1);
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
                //睡眠
                case 1:
                    switch (skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            animator.Play("fight2");
                            paopao_num = 5;
                            spark_create("梦符「渐入佳境」", 1, 1);//"「」"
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
                //飞车
                case 2:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                            {
                                spark_create("超特急「梦幻快车」", 1, 1);
                                skill_rank = 1;
                                event_num = 2;
                            }
                            break;
                        case 1:
                            skill_rank = 2;
                            animator.Play("fight3");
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

        if (pos.Count > 0)
        {
            temp_time -= Time.deltaTime;
            if (temp_time <= 0)
            {
                var _layer_num = grass_script.scr_grass_reversal(0, pos[pop_num].y).y;
                var _layer_id = "layer_fight_line_boss_" + _layer_num.ToString();
                var a = global.instance_create_t<UnitScript>(obj_boss5paopao, pos[pop_num], Quaternion.identity, _layer_id, 0)
                    .GetComponent<Event_boss5paopao>();
                switch (event_num)
                {
                    case 0:
                        a.style = 0;
                        break;
                    case 1:
                        a.style = 1;
                        break;
                }
                temp_time = paopao_time;
                pop_num++;
                if (pop_num >= pos.Count)
                {
                    pos.Clear();
                    pop_num = 0;
                }
            }
        }
    }
    public override void anim_event()
    {
        switch (event_num)
        {
            case 0:
            case 1:
                GameWorld.Instance.sound_play(mofa);
                pos = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.本关行数), paopao_num);
                break;
            case 2:
                GameWorld.Instance.sound_play(bui);
                GameWorld.Instance.sound_play(zizi);
                var camera_min_pos = global.main_camera_pos + new Vector3(-4, 3);
                var pos2 = boss_script.boss_grasscolumn_get(new int[] { 1, 2, 3, 4, 5, 6, 7, 8},new Vector2Int(1,9),1)[0];
                Vector3 posarray = new Vector3(pos2, camera_min_pos.y);
                global.instance_create_t<UnitScript>(obj_boss5feiche, posarray, Quaternion.identity, "layer_boss", 0);
                break;
            case 3:
                GameWorld.Instance.sound_play(fashe);
                break;
        }
    }
    public override void idle_anim_set()
    {
        if (is_set_skill == 0)
            return;

        //技能选取
        is_make_skill = true;
        
        if (skill_pool_num <= 0)
        {
            skill_pool_num = 1;
            var _skill_pool = new List<int> { 0, 1 };//初始顺序
            skill_pool = _skill_pool
                .OrderBy(x => UnityEngine.Random.value)
                .ToList();

            currentIndex = 0;
            main_skill_pool = new List<int> { 0, 1 };//默认顺序
        }
        
        if (currentIndex2 < 3)
        {
            if (currentIndex >= skill_pool.Count)
            {
                skill = skill_set();
            }
            else
            {
                skill = skill_pool[currentIndex++];
            }
            currentIndex2++;
        }
        else
        {
            skill = 2;
            currentIndex2 = 0;
        }
        skill_rank = 0;
        switch (skill)
        {
            case 0: skill_time = Random.Range(7,8); break;
            case 1: skill_time = Random.Range(7,8); break;
            case 2: skill_time = Random.Range(7,8); break;
        }
        is_set_skill = 0;
    }
    protected override int skill_set()
    {
        return main_skill_pool
            .OrderBy(x => UnityEngine.Random.value)  // 随机排序
            .First();
    }
}

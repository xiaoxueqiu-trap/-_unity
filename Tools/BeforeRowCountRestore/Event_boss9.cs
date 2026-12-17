using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Event_boss9 : bossparent
{
    [Header("预制体引用")]
    public GameObject obj_boss9feidao;
    public GameObject obj_shiting;
    [SerializeField] private AudioClip fashe;
    [SerializeField] private AudioClip shiting;
    [SerializeField] private AudioClip biao_zoudong;
    [SerializeField] private AudioClip xiangzhi;
    
    private int death_rank = 0;
    private int feidao_num = 3;
    private int feidao_time = 3;
    private int feidao_alltime = 3;
    protected override void Awake()
    {
        base.Awake();
        skill_rank = 0;
        boxcollider.enabled = false;
        feidao_time = feidao_alltime;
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
                //飞刀
                case 0:
                    switch (skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            animator.Play("扔刀");
                            event_num = 0;
                            spark_create("银符「完美女仆」", 1, 1);//"「」"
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
                //时间剔除
                case 1:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                            {
                                spark_create("幻在「钟表的残骸」", 1, 1);//"「」"
                                skill_rank = 1;
                                event_num = 1;
                            }
                            break;
                        case 1:
                            skill_rank = 2;
                            animator.Play("响指");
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
                //时停
                case 2:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                            {
                                spark_create("幻世「幻在」", 1, 1);//"「」"
                                skill_rank = 1;
                                event_num = 2;
                            }
                            break;
                        case 1:
                            skill_rank = 2;
                            animator.Play("时停");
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
    public override void anim_event()
    {
        switch (event_num)
        {
            case 0:
                GameWorld.Instance.sound_play(fashe);
                List<Vector3> pos = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.fight_data.行数), feidao_num);
                GameWorld.Instance.sound_play(fashe);
                for (int i = 0; i < pos.Count; i++)
                { 
                    global.instance_create<Event_boss9feidao>(obj_boss9feidao, transform.position + new Vector3(-0.3f, 0.3f), Quaternion.identity, item =>
                    {
                        item.goal_pos = pos[i] + global.terrian_set(pos[i]);
                        item.real_pos = pos[i];
                        item.change_pos_speed = 10f;
                        item.style = 0;
                    }, o => { global.sorting_set(o, "layer_boss", 0); });
                }
                break;
            case 1:
                GameWorld.Instance.sound_play(xiangzhi);
                global.instance_create<Event_boss9shiting>(obj_shiting, global.main_camera_pos + new Vector3(0,0,10), Quaternion.identity, item =>
                {
                    item.style = 1;
                }, o => { global.sorting_set(o, "layer_boss", 10); });
                break;
            case 2:
                GameWorld.Instance.sound_play(biao_zoudong);
                GameWorld.Instance.sound_play(shiting);
                global.instance_create<Event_boss9shiting>(obj_shiting, global.main_camera_pos + new Vector3(5.5f,0,10), Quaternion.identity, null, o => { global.sorting_set(o, "layer_boss", 10); });
                break;
            case 3:
                GameWorld.Instance.sound_play(xiangzhi);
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
            var _skill_pool = new List<int> { 1,2};//初始顺序
            skill_pool = _skill_pool
                .OrderBy(x => UnityEngine.Random.value)
                .ToList();

            skill_pool_num = 1;
            currentIndex = 0;
            temp_currentIndex = 0;
            main_skill_pool = new List<int> { 0, 1 ,2};//默认顺序
        }
        
        if (currentIndex == 0)
        {
            skill = 0;
            currentIndex++;
            feidao_time -= 1;
            if (feidao_time <= 0)
            {
                feidao_time = feidao_alltime;
                if(feidao_num < 13)
                    feidao_num++;
            }
        }
        else
        {
            if (temp_currentIndex >= skill_pool.Count)
            {
                skill = skill_set();
            }
            else
            {
                skill = skill_pool[temp_currentIndex++];
            }
            
            if(skill != 0)
                currentIndex = 0;
            else
            {
                feidao_time -= 1;
                if (feidao_time <= 0)
                {
                    feidao_time = feidao_alltime;
                    if(feidao_num < 13)
                        feidao_num++;
                }
            }
        }
        skill_rank = 0;
        switch (skill)
        {
            case 0: skill_time = Random.Range(5,6); break;
            case 1: skill_time = Random.Range(8,9); break;
            case 2: skill_time = Random.Range(8,10); break;
        }
        is_set_skill = 0;
    }
    protected override int skill_set()
    {
        return main_skill_pool
            .OrderBy(x => UnityEngine.Random.value)  // 随机排序
            .First();
    }

    protected override void is_disaappear()
    {
        switch (death_rank)
        {
            case 0:
                animator.Play("响指");
                death_rank = 1;
                event_num = 3;
                break;
            case 1:
                if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                {
                    Destroy(gameObject);
                }
                break;      
        }
    }
}

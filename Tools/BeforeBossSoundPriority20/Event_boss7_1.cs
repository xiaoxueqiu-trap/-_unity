using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class Event_boss7_1 : bossparent
{
    [Header("特效预制体")]
    public GameObject obj_boss7ball;
    public GameObject obj_boss7bullet;
    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
		main = transform.GetChild(0);
	}
    protected override void On_Start_Init()
    {
        base.On_Start_Init();
        animator.Play("登场");
        boxcollider.enabled = true;
        main_skill_pool = new List<int> { 0, 1 };//默认顺序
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
            switch (skill)
            {
                //移动球
                case 0:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0,0.7f))
                                skill_rank = 1;
                            break;
                        case 1:
                            animator.Play("攻击");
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
                //跳球
                case 1:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0,0.7f))
                                skill_rank = 1;
                            break;
                        case 1:
                            animator.Play("攻击2");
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
    public override void anim_event()
    {
        switch (event_num)
        {
            case 0:
                var list = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.本关行数), 1, 2)[0];
                boss_script.plant_kill(list, list);
                global.instance_create<UnitScript>(obj_boss7ball, list, Quaternion.identity);
                break;
            case 1:
                var _temp_pos = new Vector3(transform.position.x, boss_script.boss_grassrow_get(System.Linq.Enumerable.Range(1, global.本关行数).ToArray(), new Vector2Int(1, 9), 1)[0], 0);

                Func<plantparent, bool> funcp = c => (c.is_plant && !c.is_delete_this && !c.tuopan_xuwu);
                Func<zombieparent, bool> funcz = _ => false;
                var temp_object = collision_script.scr_collision_line_justify(_temp_pos, new Vector3(0, _temp_pos.y), false, _buffer, global.plant_layer_mask_use, funcp, funcz, 1, gameObject);
                if (temp_object[0] != null)
                {
                    global.instance_create<Event_boss7_1zidan>(obj_boss7bullet, temp_object[0].transform.position, Quaternion.identity);
                }
                else
                {
					global.instance_create<Event_boss7_1zidan>(obj_boss7bullet,new Vector3(grass_script.scr_grass(UnityEngine.Random.Range(5,10),0).x, _temp_pos.y), Quaternion.identity);
				}
                break;

        }
    }
	//释放技能或死亡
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
		if (currentIndex >= skill_pool.Count)
		{
			skill = skill_set();
			last_skill = skill;
		}
		else
		{
			skill = skill_pool[currentIndex++];
			last_skill = skill;
		}

		skill_rank = 0;
		switch (skill)
		{
			case 0: skill_time = 15; break;
			case 1: skill_time = 15; break;
		}
		is_set_skill = 0;
	}
	protected override int skill_set()
	{
		return main_skill_pool
		//.Where(item => item != last_skill)
		.OrderBy(x => UnityEngine.Random.value)  // 随机排序
		.First();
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
}
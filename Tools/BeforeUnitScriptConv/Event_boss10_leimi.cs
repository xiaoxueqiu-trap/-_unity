using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_boss10_leimi : bossparent
{
    [Header("预制体引用")]
    public GameObject obj_boss10_leimi_qiang;

    public int kaida = 0;
    [SerializeField] private AudioClip bui;
    [SerializeField] private AudioClip chuxian;
    [SerializeField] private AudioClip qiang;
    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        GameWorld.Instance.sound_play(chuxian);
        spriteRenderer.color = new Color(1, 1, 1, 0);

        if (boxcollider != null)
            boxcollider.enabled = true;
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        if (boss_now_rank == 2)
        {
            switch (kaida)
            {
                case 1:
                    kaida = 2;
                    animator.Play("开大");
                    break;
            }
        }
        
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
                //扔枪
                case 0:
                    switch(skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0,1,false))
                            {
                                spark_create("神枪「冈格尼尔之枪」", 1, -1);//"「」"
                                skill_rank = 1;
                                temp_pos = new Vector3(transform.position.x, boss_script.boss_grassrow_get(new int[] { 1, 2, 3, 4, 5 },new Vector2Int(1,9), 1)[0]);
                            }
                            break;
                        case 1:
                            if(base.scr_change_pos(1.2f,temp_pos))
                            {
                                main_pos = temp_pos;
                                GameWorld.Instance.sound_play(qiang);
                                animator.Play("扔枪");
                                skill_rank = 2;
                            }  
                            break;
                        case 2:
                            if(animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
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
                GameWorld.Instance.sound_play(bui);
                var str = global.scr_layer_change_update(transform.position, "boss");
                var a = global.instance_create_t<UnitScript>(obj_boss10_leimi_qiang, transform.position, Quaternion.identity, str, 0, null, item =>
                {
                    item.transform.localScale = new Vector3(Mathf.Sign(main.localScale.x), 1, 1);
                });
                break;
            case 1:
                animator.Play("开大", 0, animation_script.scr_frame_to_time(5, animator.GetCurrentAnimatorClipInfo(0)[0].clip));
                break;
        }
    }
    public override void idle_anim_set()
    {
        if (is_set_skill == 0)
            return;

        //技能选取
        is_make_skill = true;
        skill = 0;
        skill_rank = 0;
        switch (skill)
        {
            case 0:skill_time = Random.Range(30f,40f); break;
            default: skill_time = Random.Range(30f,40f); break;
        }
        is_set_skill = 0;
    }

    protected override void is_disaappear()
    {
    }
}

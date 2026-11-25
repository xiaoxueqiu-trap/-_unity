using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Event_boss2 : bossparent
{
    [Header("预制体引用")]
    public GameObject obj_boss2jiuziqie;
    public GameObject obj_boss2star;
    public GameObject obj_bean;
    public Sprite spr_米弹;
    public AnimationClip clip_发弹幕;
    public GameObject obj_bean_part;
    [SerializeField] private AudioClip fashe;
    [SerializeField] private AudioClip qie;
    [SerializeField] private AudioClip bui;

    [Header("二技能释放时间")]
    public float skill2alltime = 6;
    private float skill2time = 0;
    private float[] dir = new float[5];
    private float dir_zhuan = 0;
    private float dir_zhuan_liang = 90f;
    private int dazhao_skill = 2;
    private int dir_num;
    
    //二技能子弹释放间隔
    private float skill2bullealltime = 1f/60f;
    private float skill2bulletime = 0;

    protected override void Awake()
    {
        base.Awake();
        //发射方向
        dir[0] = 30;
        dir[1] = 90;
        dir[2] = 180;
        dir[3] = -90;
        dir[4] = -30;
        spriteRenderer.color = new Color(1, 1, 1, 0);
        //立刻把初始透明写进属性块，避免第一帧用材质默认的 _Color（不透明）渲染
        spriteRenderer.GetPropertyBlock(_propBlock);
        _propBlock.SetColor("_Color", spriteRenderer.color);
        spriteRenderer.SetPropertyBlock(_propBlock);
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
                //画星星
                case 0:
                    switch(skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            temp_pos = new Vector3(transform.position.x, boss_script.boss_grassrow_get(new int[] { 1, 2, 3, 4, 5 }, new Vector2Int(1,9),1)[0],0);
                            break;
                        case 1:
                            if(base.scr_change_pos(1.2f,temp_pos))
                            {
                                animator.Play("画星星");
                                skill_rank = 2;
                            }  
                            break;
                        case 2:
                            if(animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                skill_rank = 3;
                            }      
                            break;
                        case 3:
                            if (base.scr_change_pos(1.2f, main_pos))
                                is_make_skill = false;
                            break;
                    }
                    break;
                //五谷丰登
                case 1:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                            {
                                skill_rank = 1;
                                spark_create(0, 1, 1);
                            }
                            break;
                        case 1:
                            if (base.scr_change_pos(9f, grass_script.scr_grass(5,3),true))
                            {
                                animator.Play("发弹幕2");
                                skill_rank = 2;
                                dir_num = 0;
                            }
                            else
                                scr_afterimage_create(1f / 90f);
                            break;
                        case 3:
                            if(skill2time <= 0)
                            {
                                int targetFrame = 17;
                                // 计算回退后的标准化时间
                                AnimationClip clip = clip_发弹幕;
                                //AnimationClip clip = animator.GetCurrentAnimatorClipInfo(0)[0].clip;
                                float frameRate = clip.frameRate;
                                float targetTime = targetFrame / frameRate;
                                float normalizedRewindTime = targetTime/ clip.length;
                                animator.Play("发弹幕2",0, normalizedRewindTime);
                                skill_rank = 4;
                            }
                            else
                            {
                                skill2time -= Time.deltaTime;
                                if(skill2bulletime <= 0)
                                {
                                    skill2bulletime = skill2bullealltime;
                                    dir_zhuan += dir_zhuan_liang * Time.deltaTime;

                                    var angle = (dir[dir_num % 5] + dir_zhuan) * Mathf.Deg2Rad;
                                    var bullet = global.instance_create(obj_bean, transform.position + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle))*0.08f, Quaternion.identity, "layer_shadow", 0);
                                    var bulletmask = bullet.transform.GetComponent<Event_boss_bean>();
                                    bulletmask.dy = bullet_dy + main.localPosition.y;
                                    bulletmask.moveSpeed = UnityEngine.Random.Range(3f, 8f);
                                    bulletmask.moveRotation = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle));
                                    bulletmask.atk = 50;
                                    bulletmask.obj_self = this;
                                    bulletmask.bean_sprre.sprite = spr_米弹;
                                    bulletmask.obj_bean_part = obj_bean_part;
                                    bulletmask.is_plant = false;
                                    dir_num++;
                                }
                                else
                                    skill2bulletime -= Time.deltaTime;
                                boss_script.plant_kill(transform.position, transform.position);
                            }
                            break;
                        case 4:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                skill_rank = 5;
                                dir_zhuan = 0;
                            }
                            break;
                        case 5:
                            if (base.scr_change_pos(1.2f, main_pos))
                                is_make_skill = false;
                            break;
                    }
                    break;
                //十字斩
                case 2:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                            {
                                spark_create(1, 1, 1);
                                skill_rank = 1;
                            }
                            break;
                        case 1:
                            animator.Play("十字斩");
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
                Instantiate(obj_boss2star, transform.position - new Vector3(0.35f,0), Quaternion.identity);
                GameWorld.Instance.sound_play(fashe);
                break;
            case 1:
                animator.Play("发弹幕");
                skill2time = skill2alltime;
                skill_rank = 3;
                GameWorld.Instance.sound_play(bui);
                break;
            case 2:
                var camera_min_pos = global.main_camera_pos + new Vector3(-4,3);
                var camera_max_pos = global.main_camera_pos + new Vector3(4, -3);
                var pos = grass_script.scr_grass(0, 2);
                var a = global.instance_create(obj_boss2jiuziqie, new Vector3(camera_min_pos.x,pos.y), Quaternion.identity, "layer_boss", 0);
                a.GetComponent<Event_boss2_shizizhan>().speed = new Vector3(20, 0);
                pos = grass_script.scr_grass(0, global.本关行数 - 1);
                a = global.instance_create(obj_boss2jiuziqie, new Vector3(camera_max_pos.x, pos.y), Quaternion.identity, "layer_boss", 0);
                a.GetComponent<Event_boss2_shizizhan>().speed = new Vector3(-20, 0);
                pos = grass_script.scr_grass(3, 0);
                a = global.instance_create(obj_boss2jiuziqie, new Vector3(pos.x, camera_min_pos.y), Quaternion.identity, "layer_boss", 0);
                a.GetComponent<Event_boss2_shizizhan>().speed = new Vector3(0, -20);
                pos = grass_script.scr_grass(7, 0);
                a = global.instance_create(obj_boss2jiuziqie, new Vector3(pos.x, camera_max_pos.y), Quaternion.identity, "layer_boss", 0);
                a.GetComponent<Event_boss2_shizizhan>().speed = new Vector3(0, 20);
                GameWorld.Instance.sound_play(qie);
                GameWorld.Instance.sound_play(bui);
                break;
        }
    }
    public override void idle_anim_set()
    {
        if (is_set_skill == 0)
            return;

        //技能选取
        is_make_skill = true;
        if (skill_pool_num == 0)
        {
            skill_pool_num = 1;
            currentIndex = 0;
        }
        if (currentIndex < 3)
        {
            skill = 0;
            last_skill = skill;
            currentIndex++;
        }
        else
        {
            skill = dazhao_skill;
            dazhao_skill = dazhao_skill == 1 ? 2 : 1;
            currentIndex = 0;
            last_skill = skill;
        }

        skill_rank = 0;
        switch (skill)
        {
            case 0: skill_time = Random.Range(5,6); break;
            case 1: skill_time = Random.Range(5,6); break;
            case 2: skill_time = Random.Range(5,6); break;
        }
        is_set_skill = 0;
    }
}

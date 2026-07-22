using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss2 : bossparent
{
    [Header("预制体引用")]
    public GameObject obj_boss2jiuziqie;
    public GameObject obj_boss2star;
    public GameObject obj_bean;
    public Sprite spr_米弹;
    public AnimationClip clip_十字斩;

    [Header("二技能释放时间")]
    public float skill2alltime = 6;
    private float skill2time = 0;
    
    //二技能子弹释放间隔
    private float skill2bullealltime = 1f / 120f;
    private float skill2bulletime = 0;
    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        spriteRenderer.color = new Color(1, 1, 1, 0);
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        if (boss_now_rank == 2)
        {
            if (spriteRenderer.color.a > 0)
                spriteRenderer.color -= new Color(0, 0, 0, 2 * Time.deltaTime);
            else
                Destroy(gameObject);
        }
        if (boss_now_rank != 1)
            return;

        if (!is_make_skill)
        {
            if (skill_time > 0)
                skill_time -= Time.deltaTime;
            else
            {
                is_make_skill=true;
                skill = UnityEngine.Random.Range(2, 3);
                skill_rank = 0;
                switch (skill)
                {
                    case 2:skill_time = 3; break;
                    default: skill_time = 3; break;
                }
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
                            if(scr_boss_picture_create(0))
                                skill_rank = 1;
                            break;
                        case 1:
                            if (base.scr_change_pos(9f, grass_script.scr_grass(5,3),true))
                            {
                                animator.Play("十字斩");
                                skill_rank = 2;
                            }
                            else
                                scr_afterimage_create(1f / 90f);
                            break;
                        case 3:
                            if(skill2time <= 0)
                            {
                                int targetFrame = 17;
                                // 计算回退后的标准化时间
                                AnimationClip clip = clip_十字斩;
                                //AnimationClip clip = animator.GetCurrentAnimatorClipInfo(0)[0].clip;
                                float frameRate = clip.frameRate;
                                float targetTime = targetFrame / frameRate;
                                float normalizedRewindTime = targetTime/ clip.length;
                                animator.Play("十字斩",0, normalizedRewindTime);
                                skill_rank = 4;
                            }
                            else
                            {
                                skill2time -= Time.deltaTime;
                                
                                if(skill2bulletime <= 0)
                                {
                                    var bullet = global.instance_create(obj_bean, transform.position + new Vector3(0.3f, 0, 0), Quaternion.identity, "layer_shadow", 0);
                                    var bulletmask = bullet.transform.GetComponent<Event_bean>();
                                    var rigid = bullet.GetComponent<Rigidbody>();
                                    //rigid.velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 3.6f;
                                    var angle = UnityEngine.Random.Range(0f, 360f) * Mathf.Deg2Rad;
                                    //rigid.velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 3.6f;
                                    rigid.velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * UnityEngine.Random.Range(3f, 8f);
                                    bulletmask.atk = 20;
                                    bulletmask.dy = bullet_dy + main.localPosition.y;
                                    //bulletmask.rotation_rank = 1;
                                    bullet.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = spr_米弹;
                                    skill2bulletime = skill2bullealltime;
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
                                skill_rank = 1;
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
    public void anim_event(int _event)
    {
        switch (_event)
        {
            case 0:
                var str = global.scr_layer_change_update(transform.position, "boss");
                global.instance_create(obj_boss2star, transform.position, Quaternion.identity, str, 0);
                break;
            case 1:
                animator.Play("发弹幕");
                skill2time = skill2alltime;
                skill_rank = 3;
                break;
            case 2:
                var camera_min_pos = global.main_camera_pos + new Vector3(-4,3);
                var camera_max_pos = global.main_camera_pos + new Vector3(4, -3);
                var pos = grass_script.scr_grass(0, 2);
                var a = global.instance_create(obj_boss2jiuziqie, new Vector3(camera_min_pos.x,pos.y), Quaternion.identity, "layer_boss", 0);
                a.GetComponent<Rigidbody>().velocity = new Vector3(20, 0);
                pos = grass_script.scr_grass(0, 4 + global.本关行数);
                a = global.instance_create(obj_boss2jiuziqie, new Vector3(camera_max_pos.x, pos.y), Quaternion.identity, "layer_boss", 0);
                a.GetComponent<Rigidbody>().velocity = new Vector3(-20, 0);
                pos = grass_script.scr_grass(3, 0);
                a = global.instance_create(obj_boss2jiuziqie, new Vector3(pos.x, camera_min_pos.y), Quaternion.identity, "layer_boss", 0);
                a.GetComponent<Rigidbody>().velocity = new Vector3(0, -20);
                pos = grass_script.scr_grass(7, 0);
                a = global.instance_create(obj_boss2jiuziqie, new Vector3(pos.x, camera_max_pos.y), Quaternion.identity, "layer_boss", 0);
                a.GetComponent<Rigidbody>().velocity = new Vector3(0, 20);
                break;
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss4 : bossparent
{
    [Header("预制体引用")]
    public GameObject obj_boss_font;
    public GameObject obj_boss4chahuo;
    public GameObject obj_boss4huodan;
    public GameObject obj_boss4huomiao;
    public GameObject obj_boss4movemoon;
    public GameObject obj_boss4pressmoon;
    public GameObject obj_boss4throwmoon;
    public GameObject obj_boss5;
    
    public Sprite spr_坊子应战;
    public AnimationClip clip_举火把;
    public AnimationClip clip_击晕;

    private float moon_wait_alltime = 1.5f;
    private float moon_wait_sou_alltime = 0.5f;
    private float moon_wait_time;
    private float moon_wait_sou_time;

    //三月球压
    [Header("三月球压个数")]
    public int moon_pressure_num = 3;
    [Header("三月球压次数")]
    public int moon_pressure_alltimes = 3;
    private bool moon_new_pos = false;
    private bool no_moon = false;
    private Event_boss4pressmoon[] pressmoons;

    //召唤取访
    [Header("多少波后召唤取访")]
    public int create_qufang_flag = 20;
    private Event_boss5 qufang_obj;
    public bool is_hit = false;
    [Header("眩晕时长")]
    public float dizzy_alltime = 3;

    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        pressmoons = new Event_boss4pressmoon[moon_pressure_num];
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

        //召唤取访
        if (qufang_obj == null)
            if (global.flag >= flag + create_qufang_flag)
            {
                qufang_obj = global.instance_create(obj_boss5, new Vector3(global.main_camera_pos.x - 5 + 0.7f, grass_script.scr_grass(0, 3).y), Quaternion.identity, "layer_boss", 0).GetComponent<Event_boss5>();
                qufang_obj.main = GetComponent<Event_boss4>();
                global.instance_create(obj_boss_font, global.main_camera_pos + new Vector3(0, 0, 10), Quaternion.identity, "layer_ui", 0).GetComponent<Event_boss_font>().sprite = spr_坊子应战;
            }

        if (!is_make_skill)
        {
            if (skill_time > 0)
                skill_time -= Time.deltaTime;
            else
            {
                is_make_skill=true;
                skill = 0;//UnityEngine.Random.Range(1, 2);
                skill_rank = 0;
                switch (skill)
                {
                    case 0: skill_time = 3; break;
                    case 1:skill_time = 3; break;
                    case 2: skill_time = 3; break;
                    case 3: skill_time = 3; break;
                    case 4: skill_time = 3; break;
                    case 5: skill_time = 3; break;
                    case 6: skill_time = 3; break;
                    default: skill_time = 3; break;
                }
            }
        }
        else
        {
            switch (skill)
            {
                //扔三火
                case 0:
                    switch (skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            animator.Play("发射火弹");
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                                if (qufang_obj != null)
                                    qufang_obj.wash_the_fire = true;
                            }
                            break;
                    }
                    break;
                //扔叉火
                case 1:
                    switch (skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            animator.Play("发射叉火");
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                                if (qufang_obj != null)
                                    qufang_obj.wash_the_fire = true;
                            }
                            break;
                    }
                    break;
                //烧
                case 2:
                    switch (skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            temp_pos = boss_script.boss_grass_get(new Vector2Int(4, 1), new Vector2Int(9, global.本关行数), 1)[0];
                            break;
                        case 1:
                            if (base.scr_change_pos(2.5f, temp_pos + new Vector3(global.grass_dx * 2, 0)))
                            {
                                animator.Play("烧地");
                                skill_rank = 2;
                            }
                            break;
                        case 2:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                skill_rank = 3;
                            }
                            break;
                        case 3:
                            if (base.scr_change_pos(2.5f, main_pos))
                            {
                                is_make_skill = false;
                                if (qufang_obj != null)
                                    qufang_obj.wash_the_fire = true;
                            }
                            break;

                    }
                    break;
                //掉月球
                case 3:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                                skill_rank = 1;
                            break;
                        case 1:
                            if (base.scr_change_pos(9f, new Vector3(transform.position.x, 1)))
                            {
                                moon_wait_time = moon_wait_alltime;
                                skill_rank = 2;
                            }
                            else
                                scr_afterimage_create(1f / 90f);
                            break;
                        case 2:
                            if (moon_wait_sou_time <= 0)
                            {
                                moon_wait_sou_time = moon_wait_sou_alltime;
                                skill_rank = 3;
                            }
                            else
                                moon_wait_sou_time -= Time.deltaTime;
                            break;
                        case 3:
                            if (moon_wait_time <= 0)
                            {
                                var pos = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(5, global.本关行数), 1)[0];
                                temp_pos = new Vector3(grass_script.scr_grass(5, 0).x, pos.y);
                                var a = global.instance_create(obj_boss4throwmoon, transform.position + new Vector3(-0.3f, 0.3f), Quaternion.identity, global.scr_layer_change_update(temp_pos, "boss"), 0).GetComponent<Event_boss4throwmoon>();
                                a.goal_pos = temp_pos;
                                a.change_pos_speed = 0.98f * 2f;
                                a.top = 0;
                                a.style = 1;
                                skill_rank = 4;
                            }
                            else
                                moon_wait_time -= Time.deltaTime;
                            break;
                        case 4:
                            if (base.scr_change_pos(2.5f, main_pos))
                                is_make_skill = false;
                            break;
                    }
                    break;
                //三月球压
                case 4:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(1))
                            {
                                skill_rank = 1;
                                animator.Play("举火把");
                            }

                            break;
                        case 2:
                            no_moon = true;
                            for (int i = 0; i < pressmoons.Length; i++)
                            {
                                if (pressmoons[i] != null)
                                {
                                    no_moon = false;
                                    if (pressmoons[i].rank == 4)
                                    {
                                        moon_new_pos = true;
                                    }
                                    else
                                    {
                                        moon_new_pos = false;
                                        break;
                                    }
                                }
                            }
                            if (moon_new_pos)
                            {
                                moon_new_pos = false;
                                List<Vector3> pos = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.本关行数), pressmoons.Length);
                                for (int i = 0; i < pressmoons.Length; i++)
                                {
                                    if (pressmoons[i] != null)
                                    {
                                        pressmoons[i].goal_pos = pos[i];
                                        pressmoons[i].change_pos_time_ = 1f;
                                        pressmoons[i].style = 0;
                                        pressmoons[i].is_throw = false;
                                        pressmoons[i].rank = 0;
                                    }
                                }
                                break;
                            }
                            if (no_moon)
                            {
                                int targetFrame = 18;
                                // 计算回退后的标准化时间
                                AnimationClip clip = clip_举火把;
                                //AnimationClip clip = animator.GetCurrentAnimatorClipInfo(0)[0].clip;
                                float frameRate = clip.frameRate;
                                float targetTime = targetFrame / frameRate;
                                float normalizedRewindTime = targetTime / clip.length;
                                animator.Play("举火把", 0, normalizedRewindTime);

                                skill_rank = 3;
                                no_moon = false;
                                moon_new_pos = false;
                            }
                            break;
                        case 3:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //召唤环绕三月亮
                case 5:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(1))
                            {
                                skill_rank = 1;
                                animator.Play("召唤环绕三月亮");
                            }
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
                //被取访打
                case 6:
                    switch (skill_rank)
                    {
                        case 0:
                            if (qufang_obj != null)
                            {
                                qufang_obj.fight = true;
                                skill_rank += 1;
                            }  
                            else
                                is_make_skill = false;
                            break;
                        case 1:
                            if (is_hit)
                            {
                                moon_wait_time = dizzy_alltime;
                                skill_rank += 1;
                                animator.Play("击晕");
                            }
                            break;
                        case 2:
                            if (moon_wait_time <= 0)
                            {
                                skill_rank = 3;
                            }
                            else
                                moon_wait_time -= Time.deltaTime;
                            break;
                        case 3:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                is_hit = false;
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
                List<Vector3> pos = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.本关行数), 3);

                for (int i = 0; i < pos.Count; i++)
                { 
                    var a = global.instance_create(obj_boss4huodan, transform.position + new Vector3(-0.3f, 0.3f), Quaternion.identity, "layer_boss", 0).GetComponent<Event_boss4huodan>();
                    a.goal_pos = pos[i];
                    a.change_pos_speed = 0.98f * 4f;
                    a.style = 1;
                }
                break;
            case 1:
                List<Vector3> pos1 = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.本关行数), 1);
                var a1 = global.instance_create(obj_boss4chahuo, transform.position + new Vector3(-0.3f, 0.3f), Quaternion.identity, "layer_boss", 0).GetComponent<Event_boss4chahuo>();
                a1.goal_pos = pos1[0];
                a1.change_pos_speed = 0.98f * 4f;
                a1.style = 1;

                break;
            case 2:
                var a2 = global.instance_create(global.obj_partical, transform.position - new Vector3(global.grass_dx,0), Quaternion.identity, "layer_partical", 0).GetComponent<Event_partical>();
                a2.anim_name = "放火";
                for(int i = 0; i < 4; i++)
                    global.instance_create(obj_boss4huomiao, transform.position - new Vector3(global.grass_dx, 0) * (i+2), Quaternion.identity, global.scr_layer_change_update(transform.position, "boss"), 0);
                break;
            case 3:
                var camera_pos = global.main_camera_pos + new Vector3(6, 0);
                animator.Play("一直举");
                List<Vector3> pos2 = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.本关行数), pressmoons.Length);
                for (int i = 0; i < pressmoons.Length; i++)
                {
                    pressmoons[i] = global.instance_create(obj_boss4pressmoon, camera_pos, Quaternion.identity, global.scr_layer_change_update(transform.position, "boss"), 0).GetComponent<Event_boss4pressmoon>();
                    pressmoons[i].goal_pos = pos2[i];
                    pressmoons[i].change_pos_time_ = 1f;
                    pressmoons[i].style = 0;
                    pressmoons[i].moon_alltimes = moon_pressure_alltimes;
                }
                moon_new_pos = false;
                skill_rank = 2;
                break;
            case 4:
                var camera_min_pos = global.main_camera_pos + new Vector3(-5, 4);
                var camera_max_pos = global.main_camera_pos + new Vector3(5, -4);
                var pos3 = grass_script.scr_grass(1, global.本关行数);
                var a3 = global.instance_create(obj_boss4movemoon, new Vector3(camera_max_pos.x,pos3.y), Quaternion.identity, global.scr_layer_change_update(transform.position, "boss"), 0).GetComponent<Event_boss4movemoon>();
                a3.goal_pos = pos3;
                a3.change_pos_time_ = 1f;
                a3.style = 0;
                a3.rank = 0;
                a3 = global.instance_create(obj_boss4movemoon, new Vector3(pos3.x, camera_max_pos.y), Quaternion.identity, global.scr_layer_change_update(transform.position, "boss"), 0).GetComponent<Event_boss4movemoon>();
                a3.goal_pos = grass_script.scr_grass(1, 1);
                a3.change_pos_time_ = 1f;
                a3.style = 0;
                a3.rank = 1;
                pos3 = grass_script.scr_grass(9, 1);
                a3 = global.instance_create(obj_boss4movemoon, new Vector3(camera_min_pos.x, pos3.y), Quaternion.identity, global.scr_layer_change_update(transform.position, "boss"), 0).GetComponent<Event_boss4movemoon>();
                a3.goal_pos = pos3;
                a3.change_pos_time_ = 1f;
                a3.style = 0;
                a3.rank = 2;
                break;
            case 5:
                if(moon_wait_time > 0)
                {
                    int targetFrame = 5;
                    // 计算回退后的标准化时间
                    AnimationClip clip = clip_击晕;
                    //AnimationClip clip = animator.GetCurrentAnimatorClipInfo(0)[0].clip;
                    float frameRate = clip.frameRate;
                    float targetTime = targetFrame / frameRate;
                    float normalizedRewindTime = targetTime / clip.length;
                    animator.Play("击晕", 0, normalizedRewindTime);
                }
                break;
        }
    }
}

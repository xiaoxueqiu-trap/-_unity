using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Event_boss4 : bossparent
{
    [Header("预制体引用")]
    
    public GameObject obj_boss4chahuo;
    public GameObject obj_boss4huodan;
    public GameObject obj_boss4huomiao;
    public GameObject obj_boss4movemoon;
    public GameObject obj_boss4pressmoon;
    public GameObject obj_boss4throwmoon;
    public GameObject obj_boss4bigfire;
    public GameObject obj_boss5;
    [SerializeField] private AudioClip bui;
    [SerializeField] private AudioClip fashe;
    [SerializeField] private AudioClip shao;
    [SerializeField] private AudioClip chuxian;
    [SerializeField] private AudioClip zizi;
    [SerializeField] private AudioClip break_boli;
    [SerializeField] private AudioClip down_sou;
    [SerializeField] private AudioClip buy;
    
    public AnimationClip clip_举火把;
    public AnimationClip clip_击晕;
    
    public int now_rank = 0; //当前形态
    private float moon_wait_alltime = 1.5f;
    private float moon_wait_sou_alltime = 0.5f;
    private float moon_wait_time;
    private float moon_wait_sou_time;
    private int qufang_fight = 0;

    //三月球压
    [Header("三月球压个数")]
    public int moon_pressure_num = 3;
    [Header("三月球压次数")]
    public int moon_pressure_alltimes = 3;
    private bool moon_new_pos = false;
    private bool no_moon = false;
    private Event_boss4pressmoon[] pressmoons;
    
    private Event_boss4qufang qufang_obj;
    [Header("眩晕时长")]
    public float dizzy_alltime = 3;
    public bool is_make_skill_qufang = false;
    
    [Header("取访子结束动画时间")]
    public float _end_time;
    private float temp_time;
    private float gravity = 10f;
    private bool is_ok = false;
    private bool is_ok2 = false;
    private Event_boss4throwmoon _throwmoon;
    [Header("水柱高度")] 
    public float water_height;
    protected override void Awake()
    {
        base.Awake();
        GameWorld.Instance.sound_play(chuxian);
        spriteRenderer.color = new Color(1, 1, 1, 0);
    }
    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        base.On_Start_Init();
        pressmoons = new Event_boss4pressmoon[moon_pressure_num];
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        if (boss_now_rank != 1)
            return;

        //召唤取访
        if (now_rank == 1)
            if (global.flag >= flag + 20)
            {
                qufang_obj = global.instance_create<Event_boss4qufang>(obj_boss5, new Vector3(global.main_camera_pos.x - 5 + 0.7f, grass_script.scr_grass(0, 3).y), Quaternion.identity, item =>
                {
                    item.main = this;
                }, o => { global.sorting_set(o, "layer_boss", 0); }).return_t;
                is_make_skill_qufang = true;
                now_rank = 2;
            }

        if (!is_make_skill)
        {
            if (skill_time > 0)
            {
                if(!is_make_skill_qufang)
                    skill_time -= Time.deltaTime;
            }
            else
            {
                if (global.flag >= flag + 10 && now_rank == 0)
                    now_rank = 1;
                is_set_skill = 1;
                idle_anim_set();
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
                            spark_create("狱炎「烈焰弹」", 1, 1);
                            skill_rank = 1;
                            event_num = 0;
                            animator.Play("发射火弹");
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                if (qufang_obj != null)
                                {
                                    if (qufang_obj.boss_now_rank == 1)
                                    {
                                        skill_rank++;
                                        qufang_obj.wash_the_fire = true;
                                        is_make_skill_qufang = true;
                                    }
                                    else
                                    {
                                        is_make_skill = false;
                                    }
                                }
                                else
                                {
                                    is_make_skill = false;
                                }
                            }
                            break;
                        case 2:
                            if (!is_make_skill_qufang)
                                is_make_skill = false;
                            break;
                    }
                    break;
                //扔叉火
                case 1:
                    switch (skill_rank)
                    {
                        case 0:
                            spark_create("狱炎「地狱星火」", 1, 1);
                            skill_rank = 1;
                            event_num = 1;
                            animator.Play("发射火弹");
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                if (qufang_obj != null)
                                {
                                    if (qufang_obj.boss_now_rank == 1)
                                    {
                                        skill_rank++;
                                        qufang_obj.wash_the_fire = true;
                                        is_make_skill_qufang = true;
                                    }
                                    else
                                        is_make_skill = false;
                                }
                                else
                                {
                                    is_make_skill = false;
                                }
                            }
                            break;
                        case 2:
                            if (!is_make_skill_qufang)
                                is_make_skill = false;
                            break;
                    }
                    break;
                //烧
                case 2:
                    switch (skill_rank)
                    {
                        case 0:
                            spark_create("狱炎「地涌熔岩」", 1, 1);
                            skill_rank = 1;
                            event_num = 2;
                            temp_pos = boss_script.boss_grass_get(new Vector2Int(4, 1), new Vector2Int(9, global.fight_data.行数), 1)[0];
                            break;
                        case 1:
                            if (base.scr_change_pos(5f, temp_pos + new Vector3(global.grass_dx * 2, 0)))
                            {
                                animator.Play("发射火弹");
                                skill_rank = 2;
                            }
                            break;
                        case 2:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                skill_rank = 3;
                                if (qufang_obj != null)
                                {
                                    if (qufang_obj.boss_now_rank == 1)
                                    {
                                        qufang_obj.wash_the_fire = true;
                                        is_make_skill_qufang = true;
                                    }
                                }
                            }
                            break;
                        case 3:
                            if (base.scr_change_pos(2.5f, main_pos))
                            {
                                if (qufang_obj != null)
                                {
                                    if (qufang_obj.boss_now_rank == 1)
                                    {
                                        skill_rank++;
                                    }
                                    else
                                    {
                                        is_make_skill = false;
                                    }
                                }
                                else
                                {
                                    is_make_skill = false;
                                }
                            }
                            break;
                        case 4:
                            if (!is_make_skill_qufang)
                                is_make_skill = false;
                            break;

                    }
                    break;
                //掉月球
                case 3:
                    if (is_ok2)
                    {
                        temp_time -= Time.deltaTime;
                        if (temp_time < _end_time && is_ok == false)
                        {
                            is_ok = true;
                            qufang_obj.wash_the_fire = true;
                            qufang_obj.event_num = 1;
                            qufang_obj.throw_moon_pos = temp_pos + new Vector3(-global.grass_dx * 2, 0);
                        }
                        if (temp_time <= 0)
                        {
                            if(_throwmoon != null)
                            {
                                _throwmoon.jump = 5;
                                _throwmoon.is_throw = false;
                                _throwmoon.change_pos_time = 0;
                                _throwmoon.goal_pos += new Vector3(global.grass_dx * 2, 0);
                                _throwmoon.change_pos_speed = 15f;
                                _throwmoon.top = 0.75f;
                                _throwmoon.zhuan_fangxiang = -1;
                                _throwmoon.phy_calculate();
                            }
                            is_ok2 = false;
                            is_ok = false;
                        }
                    }
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                            {
                                spark_create("狱炎「地狱月食」", 1, 1);
                                GameWorld.Instance.sound_play(buy);
                                skill_rank = 1;
                            }

                            break;
                        case 1:
                            if (scr_change_pos(9f, new Vector3(transform.position.x, 1)))
                            {
                                moon_wait_time = moon_wait_alltime;
                                moon_wait_sou_time = moon_wait_sou_alltime;
                                skill_rank = 2;
                                //计算月球2次落地所需时间
                                temp_time = 0;
                                var pos = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(5, global.fight_data.行数), 1)[0];
                                temp_pos = new Vector3(grass_script.scr_grass(5, 0).x, pos.y);
                                if(qufang_obj != null)
                                {
                                    if (qufang_obj.boss_now_rank == 1)
                                    {
                                        is_make_skill_qufang = true;
                                        temp_time = Mathf.Sqrt(2 * (1.3f - temp_pos.y) / gravity) +
                                                    Mathf.Sqrt(2 / gravity) +
                                                    Mathf.Sqrt(2 * (1 - water_height) / gravity) + moon_wait_time +
                                                    moon_wait_sou_time;
                                        is_ok2 = true;
                                    }
                                }
                            }
                            else
                                scr_afterimage_create(1f / 90f);
                            break;
                        case 2:
                            if (moon_wait_sou_time <= 0)
                            {
                                GameWorld.Instance.sound_play(break_boli);
                                global.main_camera.shake_camera(0.1f, new Vector4(0.04f, 0.07f, 0f, 0.02f));
                                skill_rank = 3;
                            }
                            else
                                moon_wait_sou_time -= Time.deltaTime;
                            break;
                        case 3:
                            if (moon_wait_time <= 0)
                            {
                                GameWorld.Instance.sound_play(down_sou);
                                _throwmoon = global.instance_create<Event_boss4throwmoon>(obj_boss4throwmoon, transform.position + new Vector3(-0.3f, 0.3f), Quaternion.identity, item =>
                                {
                                    item.goal_pos = temp_pos;
                                    item.change_pos_speed = gravity;
                                    item.top = 0;
                                    item.style = 1;
                                }, o => { global.sorting_set(o, global.scr_layer_change_update(temp_pos, "boss"), 0); }).return_t;
                                skill_rank = 4;
                            }
                            else
                                moon_wait_time -= Time.deltaTime;
                            break;
                        case 4:
                            if (base.scr_change_pos(2.5f, main_pos))
                            {
                                if (qufang_obj != null)
                                {
                                    if (qufang_obj.boss_now_rank == 1)
                                    {
                                        skill_rank++;
                                    }
                                    else
                                    {
                                        is_make_skill = false;
                                    }
                                }
                                else
                                {
                                    is_make_skill = false;
                                }
                            }
                            break;
                        case 5:
                            if (!is_make_skill_qufang)
                                is_make_skill = false;
                            break;
                    }
                    break;
                //三月球压
                case 4:
                    if (is_ok2)
                    {
                        temp_time -= Time.deltaTime;
                        if (temp_time <= 0)
                        {
                            is_ok2 = false;
                            qufang_obj.fight = true;
                        }
                    }
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(1))
                            {
                                spark_create("月梦「月食深渊」", 1, 1);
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
                                GameWorld.Instance.sound_play(chuxian);
                                moon_new_pos = false;
                                List<Vector3> pos = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.fight_data.行数), pressmoons.Length);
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
                                spark_create("「阿波罗捏造说」", 1, 1);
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
                                is_make_skill_qufang = false;
                                temp_pos = transform.position - new Vector3(0, 2);
                            }  
                            else
                                is_make_skill = false;
                            break;
                        case 2:
                            for (int i = 0; i < pressmoons.Length; i++)
                            {
                                if (pressmoons[i] != null)
                                {
                                    pressmoons[i].is_dizzy = true;
                                }
                            }
                            moon_wait_time = dizzy_alltime;
                            skill_rank += 1;
                            animator.Play("击晕");
                            break;
                        case 3:
                            if (moon_wait_time <= 0)
                            {
                                skill_rank++;
                            }
                            else
                                moon_wait_time -= Time.deltaTime;
                            break;
                        case 4:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                if (is_make_skill_qufang)
                                    skill_rank = 7;
                                else
                                    is_make_skill = false;
                            }
                            break;
                        //闪
                        case 5:
                            if (scr_change_pos(7.5f, temp_pos))
                            {
                                if (is_make_skill_qufang)
                                    temp_time = 3f;
                                else
                                    temp_time = 0.5f;
                                skill_rank += 1;
                            }
                            break;
                        case 6:
                            temp_time -= Time.deltaTime;
                            if (temp_time <= 0)
                            {
                                skill_rank++;
                            }
                            break;
                        case 7:
                            if (scr_change_pos(2.5f, main_pos))
                            {
                                is_make_skill_qufang = false;
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //打取访
                case 7:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(1))
                            {
                                skill_rank = 1;
                                event_num = 6;
                                animator.Play("发射火弹");
                            }
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                if (qufang_obj != null)
                                {
                                    skill_rank++;
                                    temp_time = 2f;
                                }
                                else
                                {
                                    is_make_skill = false;
                                }
                            }
                            break;
                        case 2:
                            temp_time -= Time.deltaTime;
                            if (temp_time <= 0)
                            {
                                skill_rank ++;
                                event_num = Random.Range(0,2);
                                animator.Play("发射火弹");
                            }
                            break;
                        case 3:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                skill_rank++;
                            }
                            break;
                        case 4:
                            if (!is_make_skill_qufang)
                                is_make_skill = false;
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
                List<Vector3> pos = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.fight_data.行数), 3);
                GameWorld.Instance.sound_play(bui);
                for (int i = 0; i < pos.Count; i++)
                { 
                    global.instance_create<Event_boss4huodan>(obj_boss4huodan, transform.position + new Vector3(-0.3f, 0.3f), Quaternion.identity, item =>
                    {
                        item.change_pos_speed = 10f;
                        item.goal_pos = pos[i] + global.terrian_set(pos[i]);
                        item.real_pos = pos[i];
                        item.style = 1;
                    }, o => { global.sorting_set(o, "layer_boss", 0); });
                }
                break;
            case 1:
                GameWorld.Instance.sound_play(fashe);
                List<Vector3> pos1 = boss_script.boss_grass_get(new Vector2Int(2, 2), new Vector2Int(8, global.fight_data.行数-1), 1);
                global.instance_create<Event_boss4chahuo>(obj_boss4chahuo, transform.position + new Vector3(-0.3f, 0.3f), Quaternion.identity, item =>
                {
                    item.goal_pos = pos1[0] + global.terrian_set(pos1[0]);
                    item.real_pos = pos1[0];
                    item.change_pos_speed = 10f;
                    item.style = 1;
                }, o => { global.sorting_set(o, "layer_boss", 0); });

                break;
            case 2:
                global.instance_create<Event_partical>(global.obj_partical, transform.position - new Vector3(global.grass_dx,0), Quaternion.identity, item =>
                {
                    item.Play("放火");
                }, o => { global.sorting_set(o, "layer_partical", 0); });
                GameWorld.Instance.sound_play(bui);
                GameWorld.Instance.sound_play(shao);
                for(int i = 0; i < 4; i++)
                    global.instance_create<Event_boss4huomiao>(obj_boss4huomiao, transform.position - new Vector3(global.grass_dx, 0) * (i+2), Quaternion.identity, null, o => { global.sorting_set(o, global.scr_layer_change_update(transform.position, "boss"), 0); });
                if (qufang_obj != null)
                    if (qufang_obj.boss_now_rank == 1)
                    {
                        qufang_obj.wash_the_fire = true;
                    }
                break;
            case 3:
                GameWorld.Instance.sound_play(zizi);
                var camera_pos = global.main_camera_pos + new Vector3(7, 0);
                animator.Play("一直举");
                List<Vector3> pos2 = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.fight_data.行数), pressmoons.Length);
                for (int i = 0; i < pressmoons.Length; i++)
                {
                    pressmoons[i] = global.instance_create<Event_boss4pressmoon>(obj_boss4pressmoon, camera_pos, Quaternion.identity, item =>
                    {
                        item.goal_pos = pos2[i];
                        item.change_pos_time_ = 1.5f;
                        item.style = 0;
                        item.moon_alltimes = moon_pressure_alltimes;
                        if (i == 0)
                            item.is_shenying = true;
                    }, o => { global.sorting_set(o, global.scr_layer_change_update(transform.position, "boss"), 0); }).return_t;
                }
                moon_new_pos = false;
                if (qufang_obj)
                {
                    if (qufang_obj.boss_now_rank == 1)
                    {
                        qufang_obj.is_sanyueliang = true;
                        temp_time = 1.5f;
                        is_ok2 = true;
                    }
                }
                skill_rank = 2;
                break;
            case 4:
                GameWorld.Instance.sound_play(chuxian);
                var camera_min_pos = global.main_camera_pos + new Vector3(-5, 4);
                var camera_max_pos = global.main_camera_pos + new Vector3(5, -4);
                var pos3 = grass_script.scr_grass(1, global.fight_data.行数);
                var (a3, _) = global.instance_create<Event_boss4movemoon>(obj_boss4movemoon, new Vector3(camera_max_pos.x,pos3.y), Quaternion.identity, item =>
                {
                    item.goal_pos = pos3;
                    item.change_pos_time_ = 1f;
                    item.style = 0;
                    item.rank = 0;
                    item.flag_persistent = flag_persistent - 1;
                }, o => { global.sorting_set(o, global.scr_layer_change_update(transform.position, "boss"), 0); });
                a3 = global.instance_create<Event_boss4movemoon>(obj_boss4movemoon, new Vector3(pos3.x, camera_max_pos.y), Quaternion.identity, item =>
                {
                    item.goal_pos = grass_script.scr_grass(1, 1);
                    item.change_pos_time_ = 1f;
                    item.style = 0;
                    item.rank = 1;
                    item.flag_persistent = flag_persistent - 1;
                }, o => { global.sorting_set(o, global.scr_layer_change_update(transform.position, "boss"), 0); }).return_t;
                pos3 = grass_script.scr_grass(9, 1);
                a3 = global.instance_create<Event_boss4movemoon>(obj_boss4movemoon, new Vector3(camera_min_pos.x, pos3.y), Quaternion.identity, item =>
                {
                    item.goal_pos = pos3;
                    item.change_pos_time_ = 1f;
                    item.style = 0;
                    item.rank = 2;
                    item.flag_persistent = flag_persistent - 1;
                }, o => { global.sorting_set(o, global.scr_layer_change_update(transform.position, "boss"), 0); }).return_t;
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
            case 6:
                if (qufang_obj)
                {
                    if (qufang_obj.boss_now_rank == 1)
                    {
                        global.instance_create<UnitScript>(obj_boss4bigfire, transform.position + new Vector3(-1f, 0.3f), Quaternion.identity, null, o => { o.GetComponent<Event_boss4bigfire>().qufang = qufang_obj;; global.sorting_set(o, "layer_boss", 10); });
                        is_make_skill_qufang = true;
                    }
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
        switch (now_rank)
        {
            case 0:
                if (skill_pool_num <= 0)
                {
                    skill_pool_num = 1;
                    var _skill_pool = new List<int> { 0, 1,2 }; //初始顺序
                    skill_pool = _skill_pool
                        .OrderBy(x => UnityEngine.Random.value)
                        .ToList();

                    currentIndex = 0;
                    main_skill_pool = new List<int> { 0, 1,2 }; //默认顺序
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

                break;
            case 1:
                if (skill_pool_num <= 1)
                {
                    skill_pool_num = 2;
                    var _skill_pool = new List<int> { 3,4 };//初始顺序
                    skill_pool = _skill_pool
                        .OrderBy(x => UnityEngine.Random.value)
                        .ToList();

                    currentIndex = 0;
                    temp_currentIndex = 0;
                    main_skill_pool = new List<int> { 0, 1, 2, 3, 4 };//默认顺序
                }

                if (temp_currentIndex == 0)
                {
                    skill = 5;
                    temp_currentIndex++;
                }
                else
                {
                    var is_add = temp_currentIndex == 1 || temp_currentIndex == 2 || temp_currentIndex == 4 || temp_currentIndex == 5;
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
                }
                break;
            case 2:
                if (skill_pool_num <= 2)
                {
                    skill_pool_num = 3;
                    currentIndex = 0;
                    temp_currentIndex = 0;
                    main_skill_pool = new List<int> { 0, 1, 2, 3, 4 };//默认顺序
                }

                if (qufang_fight <= 0)
                {
                    qufang_fight = UnityEngine.Random.Range(2, 4);
                    skill = 6;
                    break;
                }

                qufang_fight -= 1;
                if (temp_currentIndex == 0)
                {
                    skill = 7;
                    temp_currentIndex++;
                }
                else
                {
                    skill = skill_set();
                    last_skill = skill;
                }
                break;
        }

        skill_rank = 0;
        if (qufang_fight == 0 && skill_pool_num == 3)
        {
            qufang_fight -= 1;
            skill_time = UnityEngine.Random.Range(2f, 3f);
        }
        else
        {
            switch (skill)
            {
                case 0: skill_time = Random.Range(8f,11f); break;
                case 1: skill_time = Random.Range(8f,11f); break;
                case 2: skill_time = Random.Range(8f,11f); break;
                case 3: skill_time = Random.Range(8f,11f); break;
                case 4: skill_time = Random.Range(8f,11f); break;
                case 5: skill_time = Random.Range(8f,11f); break;
                case 6: skill_time = Random.Range(8f,11f); break;
                case 7: skill_time = Random.Range(2f,3f); break;
                default: skill_time = 3; break;
            }
        }

        is_set_skill = 0;
    }
    protected override int skill_set()
    {
        return main_skill_pool
             .Where(item => item != last_skill)
            .OrderBy(x => UnityEngine.Random.value)  // 随机排序
            .First();
    }
}

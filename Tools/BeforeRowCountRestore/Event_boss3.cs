using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Event_boss3 : bossparent
{
    [Header("预制体引用")]
    public GameObject obj_boss3bottle;
    public GameObject obj_boss3star;
    public GameObject obj_mopao;
    public GameObject obj_font;
    public Sprite font_spr;
    [SerializeField] private AudioClip fashe;
    [SerializeField] private AudioClip shache;
    [SerializeField] private AudioClip sou;
    [SerializeField] private AudioClip fly_sound;

    [Header("飞的参数")]
    public float fly_speed = 10;
    private float _now_speed;
    public float wait_alltime = 2;
    public int fly_cishu = 2;
    private float wait_time;
    private int fly_now_cishu = 0;
    private bool fly_rot = false;
    private Vector2 fly_pos;
    private Vector3 part_pos;

    public Transform[] star = new Transform[3];
    public Transform[] star_child = new Transform[3];
    public SpriteRenderer[] star_re = new SpriteRenderer[3];
    public Vector3[] move_star;
    public bool[] is_appear_star = Enumerable.Repeat(false, 3).ToArray();
    private float rotation_speed = 180f;
    private float now_rotation_speed;
    private int death_rank = 0;
    private int dazhao_skill = 2;
    private int currentIndex2 = 0;
    
    protected override void Awake()
    {
        base.Awake();
        skill_rank = 0;
        now_rotation_speed = rotation_speed;
    }
    // Start is called before the first frame update
    protected override void On_Start_Init()
    {
        base.On_Start_Init();
        fly_pos = new Vector2(global.main_camera_pos.x - 5, global.main_camera_pos.x + 5);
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
                //发射星星
                case 0:
                    switch (skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            animator.Play("发射星星");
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
                //扔瓶子
                case 1:
                    switch(skill_rank)
                    {
                        case 0:
                            skill_rank = 1;
                            animator.Play("发射瓶子");
                            break;
                        case 1:
                            if(animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                is_make_skill = false;
                            }      
                            break;
                    }
                    break;
                //魔炮
                case 2:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                            {
                                spark_create("仪符「二重衡星火花」", 1, 1);
                                skill_rank = 1;
                            }
                            break;
                        case 1:
                            skill_rank = 2;
                            animator.Play("发射魔炮");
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
                //飞起来
                case 3:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(0))
                            {
                                spark_create("魔符「星屑幻想」", 1, 1);
                                skill_rank = 1;
                            }
                            break;
                        case 1:
                            skill_rank = 2;
                            temp_pos = new Vector3(transform.position.x, boss_script.boss_grassrow_get(System.Linq.Enumerable.Range(1, global.fight_data.行数).ToArray(), new Vector2Int(1, 9), 1)[0], 0);
                            break;
                        case 2:
                            if (base.scr_change_pos(1.2f, temp_pos))
                            {
                                animator.Play("冲1");
                                skill_rank = 3;
                            }
                            break;
                        case 3:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("冲2");
                                skill_rank = 4;
                                _now_speed = fly_speed;
                            }
                            break;
                        case 4:
                            transform.position += new Vector3(_now_speed, 0) * Time.deltaTime;
                            var pos = grass_script.scr_grass_setup(transform.position.x, transform.position.y);
                            if(part_pos != pos)
                            {
                                part_pos = pos;
                                boss_script.plant_kill(pos,pos);
                                global.instance_create<Event_partical>(global.obj_partical, pos + terrain, Quaternion.Euler(new Vector3(0, 0, 90)), item =>
                                {
                                    item.Play("魔理沙星星");
                                }, o => { global.sorting_set(o, "layer_partical", 0); });
                            }
                            if(wait_time < 0)
                            {
                                if(fly_now_cishu < fly_cishu)
                                {
                                    if (fly_rot)
                                    {
                                        fly_rot = false;
                                        _now_speed = fly_speed;
                                        if (fly_now_cishu != 0)
                                            transform.position = new Vector3(fly_pos.x, boss_script.boss_grassrow_get(System.Linq.Enumerable.Range(1, global.fight_data.行数).ToArray(), new Vector2Int(1, 9), 1)[0]);
                                        transform.localScale = new Vector3(-1, 1, 1);
                                        wait_time = wait_alltime;
                                        GameWorld.Instance.sound_play(fly_sound);
                                        GameWorld.Instance.sound_play(sou);
                                    }
                                    else
                                    {
                                        fly_rot = true;
                                        _now_speed = -fly_speed;
                                        if (fly_now_cishu != 0)
                                            transform.position = new Vector3(fly_pos.y, boss_script.boss_grassrow_get(System.Linq.Enumerable.Range(1, global.fight_data.行数).ToArray(), new Vector2Int(1, 9), 1)[0]);
                                        transform.localScale = new Vector3(1, 1, 1);
                                        wait_time = wait_alltime;
                                        GameWorld.Instance.sound_play(fly_sound);
                                        GameWorld.Instance.sound_play(sou);
                                    }
                                    fly_now_cishu += 1;
                                }
                                else
                                {
                                    fly_now_cishu = 0;
                                    _now_speed = -fly_speed;
                                    transform.position = new Vector3(fly_pos.y, main_pos.y);
                                    transform.localScale = new Vector3(1, 1, 1);
                                    skill_rank = 5;
                                }
                                    
                            }
                            else
                                wait_time -= Time.deltaTime;
                            break;
                        case 5:
                            transform.position += new Vector3(_now_speed, 0)* Time.deltaTime;
                            if(transform.position.x < main_pos.x)
                            {
                                animator.Play("冲3");
                                skill_rank = 6;
                                GameWorld.Instance.sound_play(shache);
                            }
                            break;
                        case 6:
                            transform.position += new Vector3(_now_speed, 0)* Time.deltaTime;
                            if (_now_speed <= 0)
                            {
                                _now_speed += fly_speed * Time.deltaTime * 4;
                            }
                            else
                            {
                                _now_speed = 0;
                                skill_rank = 7;
                            }
                            break;
                        case 7:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle");
                                skill_rank = 8;
                            }
                            break;
                        case 8:
                            if (base.scr_change_pos(1.2f, main_pos))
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
                List<Vector3> pos = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.fight_data.行数), 2);
                GameWorld.Instance.sound_play(fashe);
                for (int i = 0; i < pos.Count; i++)
                { 
                    global.instance_create<Event_boss3star>(obj_boss3star, transform.position + new Vector3(-0.3f, 0.3f), Quaternion.identity, item =>
                    {
                        item.goal_pos = pos[i] + global.terrian_set(pos[i]);
                        item.real_pos = pos[i];
                        item.change_pos_speed = 10f;
                        item.style = 0;
                    }, o => { global.sorting_set(o, "layer_boss", 0); });
                }
                break;
            case 1:
                GameWorld.Instance.sound_play(fashe);
                var pos1 = boss_script.boss_grass_get(new Vector2Int(2, 2), new Vector2Int(8, global.fight_data.行数-1), 1)[0];
                global.instance_create<Event_boss3bottle>(obj_boss3bottle, transform.position + new Vector3(-0.3f,0.3f), Quaternion.identity, item =>
                {
                    item.goal_pos = pos1 + global.terrian_set(pos1);
                    item.real_pos = pos1;
                    item.change_pos_speed = 10f;
                    item.style = 1;
                }, o => { global.sorting_set(o, "layer_boss", 0); });
                break;
            case 2:
                var camera_min_pos = global.main_camera_pos + new Vector3(-4, 3);
                var camera_max_pos = global.main_camera_pos + new Vector3(4, -3);
                List<float> pos2 = boss_script.boss_grasscolumn_get(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 },new Vector2Int(1,9),2);
                Vector3[]posarray = new Vector3[]{ new Vector3(pos2[0], camera_min_pos.y), new Vector3(pos2[1], camera_max_pos.y)};
                for (int i = 0; i < pos2.Count; i++)
                {
                    global.instance_create<UnitScript>(obj_mopao, posarray[i], Quaternion.Euler(new Vector3(0, 0,90 - 180 * i)), null, o => { global.sorting_set(o, "layer_boss", 0); });
                }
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
            skill = dazhao_skill;
            dazhao_skill = dazhao_skill == 2 ? 3 : 2;
            currentIndex2 = 0;
        }
        skill_rank = 0;
        switch (skill)
        {
            case 0: skill_time = Random.Range(5,6); break;
            case 1: skill_time = Random.Range(5,6); break;
            case 2: skill_time = Random.Range(5,6); break;
            case 3: skill_time = Random.Range(5,6); break;
        }
        is_set_skill = 0;
    }
    protected override int skill_set()
    {
        return main_skill_pool
            .OrderBy(x => UnityEngine.Random.value)  // 随机排序
            .First();
    }
    protected override bool is_appear()
    {
        for (var i = 0; i < is_appear_star.Length; i++)
        {
            Vector3 e = transform.eulerAngles;
            e.z += now_rotation_speed * Time.deltaTime;
            star_child[i].eulerAngles += e;
            if (is_appear_star[i])
            {
                star_re[i].color += new Color(0, 0, 0, 1) * Time.deltaTime;
                if (star_re[i].color.a >= 1)
                {
                    star_re[i].color =  Color.white;
                    is_appear_star[i] = false;
                }
            }

            if (fly_rot)
            {
                star[i].position += move_star[i] * Time.deltaTime;
            }
        }
        if (fly_now_cishu == 0)
        {
            if (star[2].position.x > main_pos.x + 1)
            {
                fly_now_cishu = 1;
                spriteRenderer.maskInteraction = SpriteMaskInteraction.None;
                global.instance_create<Event_boss_font>(obj_font, global.main_camera_pos + new Vector3(0, 0, 10), Quaternion.identity, item =>
                {
                    item.spriteRenderer.sprite = font_spr;
                }, o => { global.sorting_set(o, "layer_ui", 0); });
            }
        }

        if (star[2].position.x > 13)
        {
            fly_rot = false;
            fly_now_cishu = 0;
            wait_time = 0;
            skill_rank = 0;
            for (var ii = 0; ii < is_appear_star.Length; ii++)
            {
                Destroy(star[ii].gameObject);
            }
            return true;
        }
        wait_time -= Time.deltaTime;
        if(wait_time <= 0)
            switch (skill_rank)
            {
                case 0:
                case 1:
                case 2:
                    is_appear_star[skill_rank] = true;
                    wait_time = 2.8f;
                    skill_rank++;
                    break;
                case 3:
                    now_rotation_speed = 0;
                    wait_time = 0.4f;
                    skill_rank++;
                    break;
                case 4:
                    now_rotation_speed = -rotation_speed;
                    wait_time = 0.6f;
                    skill_rank++;
                    break;
                case 5:
                    fly_rot = true;
                    skill_rank++;
                    break;
            }

        return false;
    }

    protected override void is_disaappear()
    {
        switch (death_rank)
        {
            case 0:
                animator.Play("冲1");
                death_rank = 1;
                break;
            case 1:
                if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                {
                    animator.Play("冲2");
                    death_rank = 2;
                    _now_speed = fly_speed * 1f;
                    now_rotation_speed = 0;
                }

                break;
            case 2:
                var velocity = new Vector3(-_now_speed, now_rotation_speed);
                float angle = Mathf.Atan2(-velocity.y, -velocity.x) * Mathf.Rad2Deg;
                main.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
                transform.position += velocity * Time.deltaTime;
                now_rotation_speed += 15 * Time.deltaTime;
                if (transform.position.y > 2)
                    Destroy(gameObject);
                break;
        }
    }
}

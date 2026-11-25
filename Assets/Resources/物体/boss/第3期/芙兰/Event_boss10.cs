using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using UnityEngine;

public class Event_boss10 : bossparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_boss_font;
    [SerializeField] private GameObject obj_boss3star;
    [SerializeField] private GameObject obj_bos10paqiuli;
    [SerializeField] private GameObject obj_boss10_buyechen;
    [SerializeField] private GameObject obj_boss10_fenshen;
    [SerializeField] private GameObject obj_boss10_heidong;
    [SerializeField] private GameObject obj_boss10_laiwanting;
    [SerializeField] private GameObject obj_boss10_leimi;
    [SerializeField] private GameObject obj_boss10_qiang;
    [SerializeField] private GameObject obj_boss10_relang;
    [SerializeField] private GameObject obj_boss10_zhongbiao;
    [SerializeField] private GameObject obj_boss10hongmeiling;
    
    [SerializeField] private Sprite spr_坊子应战;
    [SerializeField] private AnimationClip clip_火爆炸;

    private float temp_time = 0;
    private int picture = 0;
    [Header("一阶段放技能持续时间")]
    public float _01stage_alltime = 2f;
    private bool is_extra_picture = true;

    [Header("阶段转接时间")]
    public float[] stage_change_time = new float[] { 5f, 3f };

    [Header("黑洞时间")]
    public float heidong_time = 5f;
    private bool is_heidong_over = false;

    [Header("分身移动速度")]
    public float fenshen_speed = 3f;
    [Header("分身收回时间")]
    public float fenshen_time = 0.5f;

    private Event_boss10_leimi leimi_obj;
    private bool is_leimi_appear = false;
    [Header("召唤蕾咪的时间")]
    public float leimi_time = 5f;

    [Header("死亡后多久进入最后阶段")]
    public float death_alltime = 3f;
    [Header("最后阶段持续时间")]
    public float endstage_alltime = 10f;
    [Header("白屏速度")]
    public float white_speed = 0.5f;
    private int death_rank = 0;

    private List<Event_boss10_fenshen> fenshen = new List<Event_boss10_fenshen>();
    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        
        if (boss_now_rank != 1)
            return;

        //召唤leimi
        if (is_leimi_appear && leimi_obj == null)
        {
            leimi_time -= Time.deltaTime;
            if (leimi_time <= 0)
            {
                leimi_obj = global.instance_create(obj_boss10_leimi, new Vector3(global.main_camera_pos.x - 5 + 0.7f, grass_script.scr_grass(0, 3).y), Quaternion.identity, "layer_boss", 0).GetComponent<Event_boss10_leimi>();
                global.instance_create(obj_boss_font, global.main_camera_pos + new Vector3(0, 0, 10), Quaternion.identity, "layer_ui", 0).GetComponent<Event_boss_font>().spriteRenderer.sprite = spr_坊子应战;
            }
        }

        if (!is_make_skill)
        {
            //转阶段
            if (temp_stage != now_stage && temp_stage >= 0)
            {
                if (boxcollider != null)
                {
                    if (boxcollider.enabled)
                    { 
                        boxcollider.enabled = false;
                        if (now_stage == 2)
                            is_leimi_appear = true;
                        temp_time = stage_change_time[temp_stage];
                    }
                }
                temp_time -= Time.deltaTime;
                if (temp_time <= 0)
                {
                    switch(now_stage)
                    {
                        case 1: skill = 3;break;
                        case 2: skill = 11; break;
                        default:skill = 3;break;
                    }
                    temp_stage = -1;
                    skill_time = 0;
                }
                return;
            }
                
            if (skill_time > 0)
                skill_time -= Time.deltaTime;
            else
            {
                is_make_skill=true;
                switch(temp_stage)
                {
                    case 0:
                        skill = 2;break;//UnityEngine.Random.Range(0,3); break;
                    case 1:
                    case 2:
                        skill = UnityEngine.Random.Range(3, 11); break;
                }
                skill_rank = 0;
                switch (skill)
                {
                    case 0: skill_time = 3; break;
                    case 1: skill_time = 4; break;
                    case 2:skill_time = 3; break;
                    case 3: skill_time = 3; break;
                    case 4: skill_time = 3; break;
                    case 5: skill_time = 4; break;
                    case 6: skill_time = 3; break;
                    case 7: skill_time = 3; break;
                    case 8: skill_time = 4; break;
                    case 9: skill_time = 3; break;
                    case 10: skill_time = 3; break;
                    case 11: skill_time = 3; break;
                    default: skill_time = 3; break;
                }
            }
        }
        else
        {
            switch (skill)
            {
                //掉星星
                case 0:
                    switch (skill_rank)
                    {
                        case 0:
                            animator.Play("召唤1");
                            skill_rank = 1;
                            temp_time = _01stage_alltime;
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("召唤2");
                                skill_rank = 2;

                                List<Vector3> pos = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.本关行数), 2);

                                for (int i = 0; i < pos.Count; i++)
                                {
                                    var a = global.instance_create(obj_boss3star, new Vector3(11f, 1.3f), Quaternion.identity, "layer_boss", 0).GetComponent<Event_boss3star>();
                                    a.goal_pos = pos[i];
                                    a.change_pos_speed = 10f;
                                    a.style = 0;
                                }
                            }
                            break;
                        case 2:
                            temp_time -= Time.deltaTime;
                            if (temp_time <= 0)
                            {
                                animator.Play("召唤3");
                                skill_rank = 3;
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
                //帕秋莉
                case 1:
                    switch (skill_rank)
                    {
                        case 0:
                            if (is_extra_picture)
                            {
                                is_extra_picture = false;
                                scr_boss_picture_create_no_bool(picture);
                            }
                            if (scr_boss_picture_create(3, 1,false))
                            {
                                global.instance_create(obj_bos10paqiuli, new Vector3(global.main_camera_pos.x - 5 + 0.7f, grass_script.scr_grass(0, 3).y), Quaternion.identity, "layer_boss", 0);
                                is_extra_picture = true;
                                animator.Play("召唤1");
                                skill_rank = 1;
                                temp_time = _01stage_alltime;
                            }
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("召唤2");
                                skill_rank = 2;
                            }
                            break;
                        case 2:
                            temp_time -= Time.deltaTime;
                            if (temp_time <= 0)
                            {
                                animator.Play("召唤3");
                                skill_rank = 3;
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
                //红美玲
                case 2:
                    switch (skill_rank)
                    {
                        case 0:
                            if (is_extra_picture)
                            {
                                is_extra_picture = false;
                                scr_boss_picture_create_no_bool(picture);
                            }
                            if (scr_boss_picture_create(4, 1,false))
                            {
                                var num = UnityEngine.Random.Range(0, 3);
                                List<Vector3> pos;
                                Event_boss10hongmeiling a;
                                switch (num)
                                {
                                    case 0:
                                        pos = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(8, global.本关行数), 1);
                                        a = global.instance_create(obj_boss10hongmeiling, pos[0], Quaternion.identity, "layer_boss", 0).GetComponent<Event_boss10hongmeiling>();
                                        a._animation = "普攻";
                                        break;
                                    case 1:
                                        pos = boss_script.boss_grass_get(new Vector2Int(2, 2), new Vector2Int(8, global.本关行数 - 1), 1);
                                        a = global.instance_create(obj_boss10hongmeiling, pos[0], Quaternion.identity, "layer_boss", 0).GetComponent<Event_boss10hongmeiling>();
                                        a._animation = "气功";
                                        break;
                                    case 2:
                                        pos = boss_script.boss_grass_get(new Vector2Int(2, 2), new Vector2Int(8, global.本关行数 - 1), 1);
                                        a = global.instance_create(obj_boss10hongmeiling, pos[0], Quaternion.identity, "layer_boss", 0).GetComponent<Event_boss10hongmeiling>();
                                        a._animation = "踩";
                                        break;
                                }
                                is_extra_picture = true;
                                animator.Play("召唤1");
                                skill_rank = 1;
                                temp_time = _01stage_alltime;
                            }
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("召唤2");
                                skill_rank = 2;
                            }
                            break;
                        case 2:
                            temp_time -= Time.deltaTime;
                            if (temp_time <= 0)
                            {
                                animator.Play("召唤3");
                                skill_rank = 3;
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
                //转阶段1
                case 3:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(1))
                            {
                                animator.Play("转阶段");
                                skill_rank = 1;
                            }
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle2");
                                temp_stage = now_stage;
                                boxcollider.enabled = true;
                                picture = 1;
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //挥刀
                case 4:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(picture))
                            {
                                animator.Play("挥刀");
                                skill_rank = 1;
                            }
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle2");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //插剑
                case 5:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(picture))
                            {
                                animator.Play("插剑");
                                skill_rank = 1;
                            }
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("拔剑");
                                skill_rank = 2;
                            }
                            break;
                        case 2:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle2");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //火波浪
                case 6:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(picture))
                            {
                                animator.Play("砍");
                                skill_rank = 1;
                            }
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle2");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //随机5个
                case 7:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(picture))
                            {
                                animator.Play("砍2");
                                skill_rank = 1;
                            }
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle2");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //开枪
                case 8:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(picture))
                            {
                                animator.Play("剑消失");
                                skill_rank = 1;
                            }
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("开枪");
                                skill_rank = 2;
                            }
                            break;
                        case 2:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle2");
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //黑洞
                case 9:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(picture))
                            {
                                animator.Play("剑消失");
                                skill_rank = 1;
                            }
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("召唤黑洞");
                                skill_rank = 2;
                                temp_time = heidong_time;
                            }
                            break;
                        case 2:
                            
                            temp_time -= Time.deltaTime;
                            if (temp_time <= 0)
                            {
                                is_heidong_over = true;
                            }
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle2");
                                is_make_skill = false;
                                is_heidong_over = false;
                            }
                            break;
                    }
                    break;
                //四重存在
                case 10:
                    bool is_ok = true;
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(picture))
                            {
                                var not_row = grass_script.scr_grass_reversal(0, transform.position.y).y;
                                int[] _row = new int[4];
                                int ii = 0;
                                for (int i = 1; i < 6+global.本关行数; i++)
                                {
                                    if (i != not_row)
                                    {
                                        _row[ii] = i;
                                        ii += 1;
                                    } 
                                }
                                List<float> choose_row = boss_script.boss_grassrow_get(_row,new Vector2Int(1,9), 3);
                                for(ii = 0; ii < choose_row.Count; ii++)
                                {
                                    int choose_row_now = grass_script.scr_grass_reversal(0, choose_row[ii]).y;
                                    Event_boss10_fenshen _fenshen = global.instance_create(obj_boss10_fenshen, transform.position, Quaternion.identity, "layer_boss", choose_row_now - not_row).GetComponent<Event_boss10_fenshen>();
                                    _fenshen.animator.Play("idle2", 0, animator.GetCurrentAnimatorStateInfo(0).normalizedTime);
                                    _fenshen.end_pos = new Vector3(transform.position.x, choose_row[ii]);
                                    _fenshen.change_pos_speed = fenshen_speed;
                                    fenshen.Add(_fenshen);
                                }
                                skill_rank = 1;
                            }
                            break;
                        case 1:
                            for (int i = 0; i < fenshen.Count; i++)
                            {
                                if(fenshen[i] != null )
                                    if (fenshen[i].is_move_over != 1)
                                        is_ok = false;
                            }
                            if(is_ok)
                            {
                                var num = new int[] { 2, 4 };
                                skill_rank = num[UnityEngine.Random.Range(0, num.Length)];
                            }
                            break;
                        //开枪
                        case 2:
                            for (int i = 0; i < fenshen.Count; i++)
                            {
                                if (fenshen[i] != null)
                                    fenshen[i].animator.Play("剑消失");
                            }
                            animator.Play("剑消失");
                            skill_rank = 3;
                            break;
                        case 3:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                for (int i = 0; i < fenshen.Count; i++)
                                {
                                    if (fenshen[i] != null)
                                        fenshen[i].animator.Play("开枪");
                                }
                                animator.Play("开枪");
                                skill_rank = 5;
                            }
                            break;
                        //火波浪
                        case 4:
                            for (int i = 0; i < fenshen.Count; i++)
                            {
                                if (fenshen[i] != null)
                                    fenshen[i].animator.Play("砍");
                            }
                            animator.Play("砍");
                            skill_rank = 5;
                            break;
                        //idle2
                        case 5:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                for (int i = 0; i < fenshen.Count; i++)
                                {
                                    if (fenshen[i] != null)
                                        fenshen[i].animator.Play("idle2");
                                }
                                animator.Play("idle2");
                                temp_time = fenshen_time;
                                skill_rank = 6;
                            }
                            break;
                        case 6:
                            temp_time -= Time.deltaTime;
                            if (temp_time <= 0)
                            {
                                for (int i = 0; i < fenshen.Count; i++)
                                {
                                    if (fenshen[i] != null)
                                        fenshen[i].end_pos = new Vector3(transform.position.x, transform.position.y);
                                }
                                skill_rank = 7;
                            }
                            break;
                        case 7:
                            for (int i = 0; i < fenshen.Count; i++)
                            {
                                if (fenshen[i] != null)
                                    if (fenshen[i].is_move_over != 2)
                                        is_ok = false;
                            }
                            if(is_ok)
                            {
                                foreach (var _fenshen in fenshen)
                                    if (_fenshen != null)
                                        Destroy(_fenshen.gameObject);
                                fenshen.Clear();
                                is_make_skill = false;
                            }
                            break;
                    }
                    break;
                //钟表法术(转阶段2)
                case 11:
                    switch (skill_rank)
                    {
                        case 0:
                            if (scr_boss_picture_create(2))
                            {
                                animator.Play("剑消失");
                                skill_rank = 1;
                            }
                            break;
                        case 1:
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("召唤钟表");
                                skill_rank = 2;
                                temp_time = heidong_time;
                            }
                            break;
                        case 2:

                            temp_time -= Time.deltaTime;
                            if (temp_time <= 0)
                            {
                                is_heidong_over = true;
                            }
                            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                            {
                                animator.Play("idle2");
                                is_make_skill = false;
                                is_heidong_over = false;
                                picture = 2;
                                temp_stage = now_stage;
                                boxcollider.enabled = true;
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
                animator.Play("挥刀", 0, animation_script.scr_frame_to_time(8, animator.GetCurrentAnimatorClipInfo(0)[0].clip));
                break;
            case 1:
                Vector3 pos;
                for (int i = 0; i < 5; i++)
                {
                    switch (i)
                    {
                        case 3:
                            for (int j = 1; j < 4 + global.本关行数; j++)
                            {
                                pos = grass_script.scr_grass(9 - i, 1 + j);
                                var part = global.instance_create(global.obj_partical, pos, Quaternion.identity, global.scr_layer_change_update(pos, "boss"), 0).GetComponent<Event_partical>();
                                part.anim_name = "火爆炸";
                                part.anim_frame = 11;
                                part.animationClip = clip_火爆炸;
                                boss_script.plant_kill(pos, pos);
                            }
                            break;
                        case 4:
                            for (int j = 2; j < 3 + global.本关行数; j++)
                            {
                                pos = grass_script.scr_grass(9 - i, 1 + j);
                                var part = global.instance_create(global.obj_partical, pos, Quaternion.identity, global.scr_layer_change_update(pos, "boss"), 0).GetComponent<Event_partical>();
                                part.anim_name = "火爆炸";
                                part.anim_frame = 11;
                                part.animationClip = clip_火爆炸;
                                boss_script.plant_kill(pos, pos);
                            }
                            break;
                        default:
                            for (int j = 0; j < global.本关行数; j++)
                            {
                                pos = grass_script.scr_grass(9 - i, 1 + j);
                                var part = global.instance_create(global.obj_partical, pos, Quaternion.identity, global.scr_layer_change_update(pos, "boss"), 0).GetComponent<Event_partical>();
                                part.anim_name = "火爆炸";
                                part.anim_frame = 11;
                                part.animationClip = clip_火爆炸;
                                boss_script.plant_kill(pos, pos);
                            }
                            break;
                    }

                }
                break;
            case 2:
                var pos2 = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.本关行数), 1);
                global.instance_create(obj_boss10_laiwanting, pos2[0], Quaternion.identity, global.scr_layer_change_update(pos2[0], "boss"), 0);
                break;
            case 3:
                Vector3 pos3;
                pos3 = grass_script.scr_grass_setup(transform.position.x, transform.position.y);
                boss_script.plant_kill(pos3 - new Vector3(global.grass_dx * 3, 0), pos3 );
                global.instance_create(obj_boss10_relang, pos3, Quaternion.identity, global.scr_layer_change_update(pos3, "boss"), 0);
                var a = global.instance_create(global.obj_partical, pos3, Quaternion.identity, "layer_shadow", 0).GetComponent<Event_partical>();
                a.anim_name = "裂痕";
                break;
            case 4:
                var pos4 = boss_script.boss_grass_get(new Vector2Int(1, 1), new Vector2Int(9, global.本关行数), 5);
                foreach (var temp_pos in pos4)
                {
                    var part2 = global.instance_create(global.obj_partical, temp_pos, Quaternion.identity, global.scr_layer_change_update(temp_pos, "boss"), 0).GetComponent<Event_partical>();
                    part2.anim_name = "火爆炸";
                    part2.anim_frame = 11;
                    part2.animationClip = clip_火爆炸;
                    boss_script.plant_kill(temp_pos, temp_pos);
                }
                break;
            case 5:
                Vector3 pos5;
                pos5 = grass_script.scr_grass_setup(transform.position.x, transform.position.y);
                global.instance_create(obj_boss10_qiang, pos5, Quaternion.identity, global.scr_layer_change_update(pos5, "boss"), 0);
                break;
            case 6:
                var pos6 = boss_script.boss_grass_get(new Vector2Int(2, 2), new Vector2Int(8, global.本关行数 - 1), 1);
                global.instance_create(obj_boss10_heidong, pos6[0], Quaternion.identity, "layer_shadow", 0);
                break;
            case 7:
                if (!is_heidong_over)
                    animator.Play("召唤黑洞", 0, animation_script.scr_frame_to_time(9, animator.GetCurrentAnimatorClipInfo(0)[0].clip));
                break;
            case 8:
                var pos7 = grass_script.scr_grass(5, (global.本关行数 + 1) / 2);
                global.instance_create(obj_boss10_zhongbiao, pos7, Quaternion.identity, "layer_shadow", 0);
                break;
            case 9:
                global.instance_create(obj_boss10_buyechen, global.main_camera_pos + new Vector3(0,0,10), Quaternion.identity, "layer_boss", -1);
                break;
        }
    }
    protected override void is_disaappear()
    {
        if (leimi_obj != null)
        {
            if (!leimi_obj.is_make_skill)
            {
                switch (death_rank)
                {
                    case 0:
                        if (boxcollider != null)
                        {
                            if (boxcollider.enabled)
                            {
                                boxcollider.enabled = false;
                                leimi_obj.boss_now_rank = 2;
                                temp_time = death_alltime;
                            }
                        }
                        death_rank = 1;
                        break;
                    case 1:
                        temp_time -= Time.deltaTime;
                        if (temp_time <= 0)
                        {
                            if (is_extra_picture)
                            {
                                is_extra_picture = false;
                                scr_boss_picture_create_no_bool(picture);
                            }
                            if (scr_boss_picture_create(5, 1,false))
                                death_rank = 2;
                        }
                        break;
                    case 2:
                        if (spriteRenderer.color.a > 0)
                        {
                            spriteRenderer.color -= new Color(0, 0, 0, 2 * Time.deltaTime);
                            leimi_obj.spriteRenderer.color -= new Color(0, 0, 0, 2 * Time.deltaTime);
                        }
                        else
                        {
                            var pos = global.main_camera_pos + new Vector3(0, 0, 10);
                            spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 0);
                            leimi_obj.spriteRenderer.color = new Color(leimi_obj.spriteRenderer.color.r, leimi_obj.spriteRenderer.color.g, leimi_obj.spriteRenderer.color.b, 0);
                            transform.position = pos + new Vector3(2.54f, -0.74f);
                            transform.localScale = Vector3.one * 1.2f;
                            main_pos = transform.position;
                            leimi_obj.transform.position = pos + new Vector3(0f, -0.74f); ;
                            leimi_obj.main_pos = leimi_obj.transform.position;
                            leimi_obj.transform.localScale = new Vector3(-1, 1, 1) * 1.2f;
                            death_rank = 3;
                        }
                        break;
                    case 3:
                        if (spriteRenderer.color.a < 1)
                        {
                            spriteRenderer.color += new Color(0, 0, 0, 2 * Time.deltaTime);
                            leimi_obj.spriteRenderer.color += new Color(0, 0, 0, 2 * Time.deltaTime);
                        }
                        else
                        {
                            var pos = global.main_camera_pos;
                            spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 1);
                            leimi_obj.spriteRenderer.color = new Color(leimi_obj.spriteRenderer.color.r, leimi_obj.spriteRenderer.color.g, leimi_obj.spriteRenderer.color.b, 1);
                            animator.Play("剑消失");
                            leimi_obj.kaida = 1;
                            death_rank = 4;
                        }
                        break;
                    case 4:
                        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                        {
                            animator.Play("召唤不夜城");
                            skill_rank = 5;
                        }
                        break;
                }
            }
        }
    }
}

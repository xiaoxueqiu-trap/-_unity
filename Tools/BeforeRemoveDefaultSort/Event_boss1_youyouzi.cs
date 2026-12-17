using Spine;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using Unity.Transforms;
using UnityEngine;

public class Event_boss1_youyouzi : MonoBehaviour
{
    [Header("预制体引用")]
    [SerializeField] private GameObject hudie;
    [SerializeField] private AudioClip wupu;
    [SerializeField] private AudioClip ren;

    private Transform parent;
    private Animator animator;
    private Animator animator2;
    private Animator main_animator;
    private Transform jianxi;
    private Transform other_jianxi;
    private SpriteRenderer re;
    private int rank = 0;
    private int is_over = 0;
    [Header("初始速度")]
    public float vsp = 0;
    [Header("重力")]
    public float gravity = 12f;
    [Header("发动时间")]
    public float alltime = 1f;
    [Header("结束时间")]
    public float endtime = 0.5f;
    private float temp_time;
    private void Awake()
    {
        global.boss1_bayunlan = true;

        parent = transform.parent;
        jianxi = parent.Find("obj_boss1_lieche");
        animator = jianxi.GetComponent<Animator>();
        animator.Play("出现");
        other_jianxi = parent.Find("obj_boss1_lieche2");
        animator2 = other_jianxi.GetComponent<Animator>();
        other_jianxi.gameObject.SetActive(false);
        main_animator = GetComponent<Animator>();
        main_animator.Play("idle");
        re = GetComponent<SpriteRenderer>();

        transform.localPosition = new Vector3(0,2.4f);
        GameWorld.Instance.sound_play(wupu);

    }
    // Update is called once per frame
    void Update()
    {
        switch (rank)
        {
            case 0:
                if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                {
                    animator.Play("进行");
                    rank = 1;
                }
                break;
            case 1:
                if (transform.localPosition.y <= 0)
                {
                    transform.localPosition = Vector3.zero;
                    re.maskInteraction = SpriteMaskInteraction.None;
                    animator.Play("列车结束");
                    rank = 2;
                }
                else
                {
                    transform.localPosition += new Vector3(0, vsp) * Time.deltaTime;
                    vsp -= gravity * Time.deltaTime;
                }
                break;
            case 2:
                alltime -= Time.deltaTime;
                if (alltime <= 0)
                {
                    rank = 3;
                    main_animator.Play("fight");
                }
                break;
            case 3:
                if(main_animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                {
                    main_animator.Play("idle");
                    rank = 4;
                }
                break;
            case 4:
                endtime -= Time.deltaTime;
                if (endtime <= 0)
                {
                    other_jianxi.gameObject.SetActive(true);
                    animator2.Play("出现");
                    rank = 5;
                }
                break;
            case 5:
                if (animator2.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                {
                    vsp = 2;
                    re.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                    animator2.Play("进行");
                    rank = 6;
                }
                break;
            case 6:
                if (transform.localPosition.y <= -3)
                {
                    animator2.Play("列车结束");
                    rank = 7;
                }
                else
                {
                    transform.localPosition += new Vector3(0, vsp) * Time.deltaTime;
                    vsp -= gravity * Time.deltaTime;
                }
                break;
            case 7:
                if (animator2.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                    Destroy(parent.gameObject);
                break;
        }

        if (is_over == 0 && rank > 1)
        {
            if(animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
            {
                is_over = 1;
                jianxi.gameObject.SetActive(false);
            }
        }
    }
    public void anim_event()
    {
        GameWorld.Instance.sound_play(ren);
        for (var i = 1; i <= global.本关行数; i++)
        {
            var pos_list = boss_script.boss_grass_get(new Vector2Int(1, i), new Vector2Int(3, i), 1);
            var terrain = global.terrian_set(pos_list[0]);
            var posy = grass_script.scr_grass(0,i).y;
            var pos = new Vector3(global.main_camera_pos.x- 5, posy) + terrain;
            var (a, _) = global.instance_create<Event_boss1hudie>(hudie, pos, Quaternion.identity, item =>
            {
                item.real_pos = pos_list[0];
                item.goal_pos = pos_list[0] + terrain;
                item.change_pos_time_ = 0.5f;
            }, o => { global.sorting_set(o, "layer_boss", -1); });
            if (i == 1)
                a.is_sound = true;
            else
                a.is_sound=false;
            a.style = 0;
            a.Start_Init();
        }
    }
    private void OnDestroy()
    {
        global.boss1_bayunlan = false;
    }
}

using Spine;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using Unity.Transforms;
using UnityEngine;

public class Event_boss1_yaomen : MonoBehaviour
{
    [Header("预制体引用")]
    [SerializeField] private AudioClip wupu;
    [SerializeField] private AudioClip kan;

    private Transform parent;
    private Animator animator;
    private Animator animator2;
    private Animator main_animator;
    private Transform jianxi;
    private Transform other_jianxi;
    private Transform mask;
    private Vector3 terrain;
    private SpriteRenderer re;
    private int rank = 0;
    private int is_over = 0;
    private Vector3 real_pos;

    [Header("初始时间")]
    public float start_time = 0.5f;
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
        global.boss1_yaomeng = true;
    }
    // Start is called before the first frame update
    void Start()
    {
        parent = transform.parent;
        jianxi = parent.Find("obj_boss1_lieche");
        animator = jianxi.GetComponent<Animator>();
        animator.Play("出现");
        other_jianxi = parent.Find("obj_boss1_lieche2");
        animator2 = other_jianxi.GetComponent<Animator>();
        other_jianxi.gameObject.SetActive(false);
        main_animator = GetComponent<Animator>();
        main_animator.speed = 0;
        mask = parent.Find("mask");

        re = GetComponent<SpriteRenderer>();
        re.enabled = false;

        real_pos = transform.position;
        terrain = global.terrian_set(transform.position);
        parent.localPosition = terrain + new Vector3(-global.grass_dx,0);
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
                    main_animator.Play("fight",0,0f);
                    main_animator.speed = 1;
                    re.enabled=true;
                    rank = 1;
                }
                break;
            case 1:
                if (transform.localPosition.x < 0)
                {
                    transform.localPosition += new Vector3(0.5f, 0);
                }
                else
                    transform.localPosition = Vector3.zero;
                if (main_animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                {
                    main_animator.Play("idle");
                    transform.localScale = Vector3.one * 0.95f;
                    rank = 2;
                }
                break;
            case 2:
                endtime -= Time.deltaTime;
                if (endtime <= 0)
                {
                    other_jianxi.gameObject.SetActive(true);
                    animator2.Play("出现");
                    rank = 3;
                }
                break;
            case 3:
                if (animator2.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                {
                    vsp = 0;
                    re.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                    mask.localPosition = new Vector3(-0.0781f, -0.5243f, 0);
                    mask.localScale = new Vector3(7.99846f, 10.76601f, 1);
                    animator2.Play("进行");
                    rank = 4;
                }
                break;
            case 4:
                if (transform.localPosition.y <= -3)
                {
                    animator2.Play("列车结束");
                    rank = 5;
                }
                else
                {
                    transform.localPosition += new Vector3(0, vsp) * Time.deltaTime;
                    vsp -= gravity * Time.deltaTime;
                }
                break;
            case 5:
                if (animator2.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                    Destroy(parent.parent.gameObject);
                break;
        }

        if (rank >= 1)
        {
            switch(is_over)
            {
                case 0:
                    start_time -= Time.deltaTime;
                    if (start_time <= 0)
                    {
                        animator.Play("列车结束");
                        is_over = 1;
                    }
                    break;
                case 1:
                    if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                    {
                        is_over = 2;
                        jianxi.gameObject.SetActive(false);
                    }
                    break;
            }
            
        }
    }
    public void anim_event(int event_num)
    {
        switch (event_num)
        {
            case 0:
                re.maskInteraction = SpriteMaskInteraction.None;
                break;
            case 1:
                GameWorld.Instance.sound_play(kan);
                boss_script.plant_kill(real_pos + new Vector3(0, global.grass_dy), real_pos + new Vector3(global.grass_dx, global.grass_dy));
                boss_script.plant_kill(real_pos + new Vector3(global.grass_dx, 0), real_pos + new Vector3(global.grass_dx, 0));
                break;
            case 2:
                GameWorld.Instance.sound_play(kan);
                boss_script.plant_kill(real_pos + new Vector3(0, -global.grass_dy), real_pos + new Vector3(global.grass_dx, -global.grass_dy));
                boss_script.plant_kill(real_pos, real_pos);
                break;
        }
    }
    private void OnDestroy()
    {
        global.boss1_yaomeng = false;
    }
}

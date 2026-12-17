using Spine;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using UnityEngine;

public class Event_boss1_fenshouji : MonoBehaviour
{
    [Header("预制体引用")]
    [SerializeField] private AudioClip wupu;
    [SerializeField] private AudioClip dala;

    private Animator animator;
    private Animator animator2;
    private Transform jianxi;
    private Transform other_jianxi;
    private Transform main;
    private Transform mask;
    private SpriteRenderer re;
    private List<plantparent> plants = new List<plantparent>();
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
    }
    // Start is called before the first frame update
    void Start()
    {
        jianxi = transform.Find("obj_boss1_lieche");
        animator = jianxi.GetComponent<Animator>();
        animator.Play("出现");
        other_jianxi = transform.Find("obj_boss1_lieche2");
        animator2 = other_jianxi.GetComponent<Animator>();
        other_jianxi.gameObject.SetActive(false);
        main = transform.Find("main");
        mask = transform.Find("mask");
        main.GetComponent<Animator>().Play("封兽鵺");
        re = main.GetComponent<SpriteRenderer>();

        main.localPosition = new Vector3(0,2.4f);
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
                if (main.localPosition.y <= 0)
                {
                    main.localPosition = Vector3.zero;
                    re.maskInteraction = SpriteMaskInteraction.None;
                    animator.Play("列车结束");
                    rank = 2;
                }
                else
                {
                    main.localPosition += new Vector3(0, vsp) * Time.deltaTime;
                    vsp -= gravity * Time.deltaTime;
                }
                break;
            case 2:
                alltime -= Time.deltaTime;
                if (alltime <= 0)
                {
                    rank = 3;
                    GameWorld.Instance.sound_play(dala);
                }
                break;
            case 3:
                endtime -= Time.deltaTime;
                if (endtime <= 0)
                {
                    for (var i = 0; i < cardfightparent.card_all.Count; i++)
                    {
                        cardfightparent.card_all[i].return_normal_card();
                    }
                    other_jianxi.gameObject.SetActive(true);
                    animator2.Play("出现");
                    rank = 4;
                    GameWorld.Instance.sound_play(dala);
                }
                else
                {
                    for (var i = 0; i < cardfightparent.card_all.Count; i++)
                    {
                        cardfightparent.card_all[i].random_card_set(false);
                    }
                }
                break;
            case 4:
                if (animator2.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                {
                    vsp = 2;
                    re.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                    animator2.Play("进行");
                    rank = 5;
                }
                break;
            case 5:
                if (main.localPosition.y <= -2)
                {
                    animator2.Play("列车结束");
                    rank = 6;
                }
                else
                {
                    main.localPosition += new Vector3(0, vsp) * Time.deltaTime;
                    vsp -= gravity * Time.deltaTime;
                }
                break;
            case 6:
                if (animator2.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
                    Destroy(gameObject);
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
    private void OnDestroy()
    {
        global.boss1_bayunlan = false;
    }
}

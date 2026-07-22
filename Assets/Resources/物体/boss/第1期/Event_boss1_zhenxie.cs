using Spine;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using UnityEngine;

public class Event_boss1_zhenxie : MonoBehaviour
{
    [Header("预制体引用")]
    [SerializeField] private AudioClip wupu;
    [SerializeField] private AudioClip ren;

    private Animator animator;
    private Animator animator2;
    private Vector3 terrain;
    private Transform jianxi;
    private Transform other_jianxi;
    private Transform main;
    private Transform mask;
    private SpriteRenderer re;
    private List<plantparent> plants = new List<plantparent>();

    private int rank = 0;
    private int is_over = 0;
    private int set_rank = 0;
    [Header("初始速度")]
    public float vsp = 0;
    [Header("重力")]
    public float gravity = 12f;
    [Header("发动时间")]
    public float alltime = 1f;
    [Header("结束时间")]
    public float endtime = 0.5f;
    [Header("释放间隔")]
    public float set_time = 0.1f;
    private float temp_time;
    // Start is called before the first frame update
    private void Awake()
    {
        global.boss1_zhenxie = true;
    }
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
        main.GetComponent<Animator>().Play("正邪");
        re = main.GetComponent<SpriteRenderer>();
        terrain = global.terrian_set(transform.position);
        transform.position += terrain;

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
                }
                break;
            case 3:
                if (set_rank < 6)
                {
                    if (temp_time < 0)
                    {
                        temp_time = set_time;
                        set_rank++;
                        var _plants = plantparent.plant_all;
                        foreach (var _plant in _plants)
                        {
                            if (_plant.名称 != "花盆" && _plant.名称 != "睡莲")
                                plants.Add(_plant);
                        }
                        if (plants.Count > 0)
                        {
                            GameWorld.Instance.sound_play(ren);
                            plants[Random.Range(0, plants.Count)].boss_zhenxie(15);
                        }
                        plants.Clear();
                    }
                    else
                        temp_time -= Time.deltaTime;
                }
                else
                {
                    endtime -= Time.deltaTime;
                    if (endtime <= 0)
                    {
                        other_jianxi.gameObject.SetActive(true);
                        animator2.Play("出现");
                        rank = 4;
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
        global.boss1_zhenxie = false;
    }
}
